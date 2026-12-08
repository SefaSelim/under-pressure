using System;
using Steamworks;
using UnderPressure.Multiplayer;
using UnderPressure.Settings;
using UnityEngine;

namespace UnderPressure.Voice
{
    /// <summary>
    /// Another player's voice, heard from their mouth (MAIN_GDD › Ses iletişimi — yakın ses): it fades with
    /// distance (custom rolloff, 🧪 full to 1.5 m, silent at 18 m) and echoes like a steel compartment (reverb).
    /// Decoded voice goes into a ring buffer with a small jitter buffer; the audio thread plays it out through a
    /// constant-1 looping clip, so Unity's 3D gain arrives in <see cref="OnAudioFilterRead"/> (same trick as
    /// <c>RadioAudio</c>). Component order on the voice object: AudioSource → this → high-pass → reverb.
    /// Local only; one per remote player, made on the first packet.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public sealed class VoicePlayback : MonoBehaviour
    {
        /// <summary>Unscaled time of the last packet (the speaking marker).</summary>
        public float LastHeard { get; private set; } = -100f;

        /// <summary>Diagnostics: voice samples played out and their peak since the last read (all speakers).</summary>
        public static int PlayedSamples;
        public static float PlayedPeak;
        public static int DecodedSamples;

        /// <summary>Takes and clears the diagnostics counters.</summary>
        public static string TakeStats()
        {
            string r = $"decoded {DecodedSamples}, played {PlayedSamples}, peak {PlayedPeak:0.000}";
            DecodedSamples = 0;
            PlayedSamples = 0;
            PlayedPeak = 0f;
            return r;
        }

        VoiceChatConfig cfg;
        AudioSource source;
        int outRate;
        bool rebuildPending;
        byte lastCodec = 255;
        float nextNoSteamLog;

        // Ring buffer (main thread writes, audio thread reads).
        readonly object gate = new object();
        float[] ring;
        int readAt, writeAt, count;
        bool primed;
        int primeSamples, maxSamples;
        volatile float volume = 1f;
        volatile float limiterKnee = 0.7f;

        // Decode state (main thread).
        bool haveSeq;
        ushort lastSeq;
        byte[] steamPcm = new byte[20 * 1024];
        float[] decoded = new float[16 * 1024];
        readonly float[] adpcmFrame = new float[VoiceCodec.AdpcmFrameSamples];
        double resamplePhase;
        float resampleLast;
        float[] resampled = new float[8 * 1024];

        /// <summary>Finds or makes the voice object of a player (at the head when there is one).</summary>
        public static VoicePlayback For(GameObject player)
        {
            var existing = player.GetComponentInChildren<VoicePlayback>(true);
            if (existing != null)
                return existing;
            return Make(player, true);
        }

        /// <summary>A flat voice (no distance, no echo) under <paramref name="parent"/>: the lobby, before anyone has a body.</summary>
        public static VoicePlayback Flat(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return Make(go, false);
        }

        static VoicePlayback Make(GameObject player, bool spatial)
        {
            VoiceChatConfig c = VoiceChatConfig.Get();
            if (!spatial)
            {
                AudioSource flatSrc = player.AddComponent<AudioSource>();
                VoicePlayback flat = player.AddComponent<VoicePlayback>();
                if (c.highPassHz > 0f)
                {
                    var fhp = player.AddComponent<AudioHighPassFilter>();
                    fhp.cutoffFrequency = c.highPassHz;
                    fhp.highpassResonanceQ = 1f;
                }
                flat.Init(flatSrc, c, false);
                return flat;
            }
            var motor = player.GetComponent<Player.PlayerMotor>();
            var go = new GameObject("Voice");
            if (motor != null && motor.cameraPivot != null)
                go.transform.SetParent(motor.cameraPivot, false);
            else
            {
                go.transform.SetParent(player.transform, false);
                go.transform.localPosition = Vector3.up * c.mouthHeight;
            }
            // Order matters for the filter chain: source, voice, high-pass, reverb.
            AudioSource src = go.AddComponent<AudioSource>();
            VoicePlayback vp = go.AddComponent<VoicePlayback>();
            if (c.highPassHz > 0f)
            {
                var hp = go.AddComponent<AudioHighPassFilter>();
                hp.cutoffFrequency = c.highPassHz;
                hp.highpassResonanceQ = 1f;
            }
            var rv = go.AddComponent<AudioReverbFilter>();
            rv.reverbPreset = AudioReverbPreset.User;
            rv.dryLevel = c.dryLevel;
            rv.room = c.room;
            rv.roomHF = c.roomHF;
            rv.roomLF = c.roomLF;
            rv.decayTime = c.decayTime;
            rv.decayHFRatio = c.decayHFRatio;
            rv.reflectionsLevel = c.reflectionsLevel;
            rv.reflectionsDelay = c.reflectionsDelay;
            rv.reverbLevel = c.reverbLevel;
            rv.reverbDelay = c.reverbDelay;
            rv.hfReference = c.hfReference;
            rv.lfReference = c.lfReference;
            rv.diffusion = c.diffusion;
            rv.density = c.density;
            vp.Init(src, c, true);
            Debug.Log($"[Voice] playback made for {player.name} (output {vp.outRate} Hz, group {(src.outputAudioMixerGroup != null ? src.outputAudioMixerGroup.name : "none")}).");
            return vp;
        }

        void Init(AudioSource src, VoiceChatConfig c, bool spatial)
        {
            cfg = c;
            source = src;
            src.spatialBlend = spatial ? 1f : 0f;
            src.dopplerLevel = 0f;
            src.spread = c.spread;
            src.priority = 32;
            src.minDistance = c.minDistance;
            src.maxDistance = c.maxDistance;
            if (c.rolloff != null && c.rolloff.length >= 2)
            {
                src.rolloffMode = AudioRolloffMode.Custom;
                src.SetCustomCurve(AudioSourceCurveType.CustomRolloff, c.rolloff);
            }
            else
                src.rolloffMode = AudioRolloffMode.Linear;
            // Voice chat has its own level in code; route explicitly so the SFX router leaves it alone.
            src.outputAudioMixerGroup = AudioLevels.MasterGroup;
            src.loop = true;
            src.playOnAwake = false;
            src.volume = 1f;
            Rebuild();
            UpdateVolume();
            VoiceChatSettings.Changed += UpdateVolume;
            AudioSettings.OnAudioConfigurationChanged += OnAudioConfigurationChanged;
        }

        /// <summary>(Re)makes the rate-dependent parts: ring buffer and the constant-1 carrier clip, then plays.</summary>
        void Rebuild()
        {
            outRate = AudioSettings.outputSampleRate > 0 ? AudioSettings.outputSampleRate : 48000;
            lock (gate)
            {
                ring = new float[outRate * 2];
                readAt = writeAt = count = 0;
                primed = false;
                primeSamples = Mathf.Max(1, Mathf.RoundToInt(cfg.jitterBuffer * outRate));
                maxSamples = Mathf.Clamp(Mathf.RoundToInt(cfg.maxBuffered * outRate), primeSamples * 2, ring.Length - 1);
            }
            resamplePhase = 0;
            resampleLast = 0f;
            AudioClip old = source.clip;
            var ones = AudioClip.Create("VoiceCarrier", outRate, 1, outRate, false);
            var data = new float[outRate];
            for (int i = 0; i < data.Length; i++)
                data[i] = 1f;
            ones.SetData(data, 0);
            source.clip = ones;
            source.Play();
            if (old != null)
                Destroy(old);
        }

        // A device change (e.g. a headset switching profile) stops sources and may change the rate.
        void OnAudioConfigurationChanged(bool deviceWasChanged) => rebuildPending = true;

        void Update()
        {
            if (rebuildPending && source != null)
            {
                rebuildPending = false;
                Rebuild();
            }
            // A short burst under the jitter buffer would wait for the next one: play it once nothing more comes.
            if (cfg != null && Time.unscaledTime - LastHeard > cfg.jitterBuffer)
                lock (gate)
                    if (count > 0)
                        primed = true;
        }

        void OnDestroy()
        {
            VoiceChatSettings.Changed -= UpdateVolume;
            AudioSettings.OnAudioConfigurationChanged -= OnAudioConfigurationChanged;
            if (source != null && source.clip != null)
                Destroy(source.clip);
        }

        void UpdateVolume()
        {
            volume = VoiceChatSettings.ToGain(VoiceChatSettings.Volume) * (cfg != null ? cfg.playbackGain : 1f);
            limiterKnee = cfg != null ? Mathf.Clamp(cfg.limiterKnee, 0.3f, 1f) : 0.7f;
        }

        /// <summary>Linear up to the knee, then rounded off towards ±1 (no hard clipping when the gain is high).</summary>
        static float SoftLimit(float x, float knee)
        {
            float a = Math.Abs(x);
            if (a <= knee)
                return x;
            float room = 1f - knee;
            float y = knee + room * (float)Math.Tanh((a - knee) / room);
            return x < 0f ? -y : y;
        }

        float streamGain = 1f;

        /// <summary>
        /// Main thread, inside the network handler: decodes the packet's chunks into the ring.
        /// <paramref name="gain"/> = the speaker's own mic level × this listener's level for that speaker.
        /// </summary>
        public void Receive(ushort seq, byte codec, float gain, ArraySegment<byte> payload)
        {
            streamGain = Mathf.Clamp(gain, 0f, VoiceChatSettings.MaxGain * VoiceChatSettings.MaxGain);
            // Unreliable: drop duplicates and late packets (16-bit wrap-around compare).
            // After a long quiet spell any number is taken (the speaker may have rejoined and restarted from 0).
            if (haveSeq && Time.unscaledTime - LastHeard < 2f && (short)(seq - lastSeq) <= 0)
                return;
            haveSeq = true;
            lastSeq = seq;
            // A new utterance after a pause starts clean: nothing left over from the last one, a fresh jitter buffer.
            if (Time.unscaledTime - LastHeard > cfg.jitterBuffer + 0.2f)
            {
                lock (gate)
                {
                    readAt = writeAt;
                    count = 0;
                    primed = false;
                }
                resamplePhase = 0;
                resampleLast = 0f;
            }
            if (codec != lastCodec)
            {
                lastCodec = codec;
                resamplePhase = 0;
                resampleLast = 0f;
            }
            LastHeard = Time.unscaledTime;

            int at = 0;
            while (at < payload.Count && VoiceCodec.ReadChunk(payload, ref at, out int offset, out int length))
            {
                if (codec == (byte)VoiceCodecId.Steam)
                    DecodeSteam(payload.Array, offset, length);
                else if (codec == (byte)VoiceCodecId.Adpcm)
                    DecodeAdpcm(payload.Array, offset, length);
            }
        }

        void DecodeSteam(byte[] src, int offset, int length)
        {
            if (!SteamBootstrap.Ready)
            {
                // Mixed test (one side on Steam, this side -nosteam): Steam voice cannot be decoded here.
                if (Time.unscaledTime >= nextNoSteamLog)
                {
                    nextNoSteamLog = Time.unscaledTime + 10f;
                    Debug.LogWarning("[Voice] got Steam voice but Steam is off here; it cannot be played (start both sides with or without Steam).");
                }
                return;
            }
            // Steam decodes at 11025..48000 Hz; above that (88.2/96 kHz devices) decode at 48 kHz and resample.
            uint steamRate = (uint)Mathf.Min(outRate, 48000);
            // DecompressVoice takes the array from its start: copy the chunk out.
            byte[] chunk = offset == 0 ? src : CopyOut(src, offset, length);
            EVoiceResult r = SteamUser.DecompressVoice(chunk, (uint)length, steamPcm, (uint)steamPcm.Length, out uint bytes, steamRate);
            if (r == EVoiceResult.k_EVoiceResultBufferTooSmall)
            {
                steamPcm = new byte[Mathf.Max(steamPcm.Length * 2, (int)bytes)];
                r = SteamUser.DecompressVoice(chunk, (uint)length, steamPcm, (uint)steamPcm.Length, out bytes, steamRate);
            }
            if (r != EVoiceResult.k_EVoiceResultOK)
                return;
            int n = (int)bytes / 2;
            if (decoded.Length < n)
                decoded = new float[n * 2];
            for (int i = 0; i < n; i++)
                decoded[i] = (short)(steamPcm[2 * i] | (steamPcm[2 * i + 1] << 8)) / 32768f;
            if (steamRate == outRate)
                Push(decoded, n);
            else
                PushResampled(decoded, n, (int)steamRate);
        }

        byte[] copyBuffer = new byte[2048];

        byte[] CopyOut(byte[] src, int offset, int length)
        {
            if (copyBuffer.Length < length)
                copyBuffer = new byte[length * 2];
            Buffer.BlockCopy(src, offset, copyBuffer, 0, length);
            return copyBuffer;
        }

        void DecodeAdpcm(byte[] src, int offset, int length)
        {
            if (!VoiceCodec.DecodeAdpcm(src, offset, length, adpcmFrame, 0))
                return;
            PushResampled(adpcmFrame, adpcmFrame.Length, VoiceCodec.AdpcmRate);
        }

        /// <summary>Source rate → output rate, linear, phase kept across chunks.</summary>
        void PushResampled(float[] src, int n, int srcRate)
        {
            if (n <= 0)
                return;
            double step = (double)srcRate / outRate;
            int maxOut = (int)(n / step) + 4;
            if (resampled.Length < maxOut)
                resampled = new float[maxOut * 2];
            int o = 0;
            double p = resamplePhase;
            while (p < n)
            {
                int i = (int)p;
                float frac = (float)(p - i);
                float a = i == 0 ? resampleLast : src[i - 1];
                float b = src[i];
                resampled[o++] = a + (b - a) * frac;
                p += step;
            }
            resamplePhase = p - n;
            resampleLast = src[n - 1];
            Push(resampled, o);
        }

        void Push(float[] samples, int n)
        {
            DecodedSamples += n;
            if (!Mathf.Approximately(streamGain, 1f))
                for (int i = 0; i < n; i++)
                    samples[i] *= streamGain;
            lock (gate)
            {
                for (int i = 0; i < n; i++)
                {
                    ring[writeAt] = samples[i];
                    writeAt = (writeAt + 1) % ring.Length;
                    if (count < ring.Length)
                        count++;
                    else
                        readAt = (readAt + 1) % ring.Length;
                }
                // Too far behind (a hitch, a burst): skip ahead to a normal delay.
                if (count > maxSamples)
                {
                    int skip = count - primeSamples;
                    readAt = (readAt + skip) % ring.Length;
                    count -= skip;
                }
            }
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            float v = volume;
            float knee = limiterKnee;
            lock (gate)
            {
                if (ring == null)
                {
                    Array.Clear(data, 0, data.Length);
                    return;
                }
                if (!primed && count >= primeSamples)
                    primed = true;
                for (int i = 0; i < data.Length; i += channels)
                {
                    float s = 0f;
                    if (primed && count > 0)
                    {
                        s = SoftLimit(ring[readAt] * v, knee);
                        readAt = (readAt + 1) % ring.Length;
                        count--;
                    }
                    for (int c = 0; c < channels; c++)
                        data[i + c] *= s;
                }
                if (count == 0)
                    primed = false;   // ran dry: wait for a fresh jitter buffer
                if (primed || count > 0)
                {
                    int played = 0;
                    float peak = 0f;
                    for (int i = 0; i < data.Length; i += channels)
                    {
                        float a = Math.Abs(data[i]);
                        if (a > 0f) played++;
                        if (a > peak) peak = a;
                    }
                    PlayedSamples += played;
                    if (peak > PlayedPeak) PlayedPeak = peak;
                }
            }
        }
    }
}
