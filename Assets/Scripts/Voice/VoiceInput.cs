using System;
using Steamworks;
using UnderPressure.Multiplayer;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Voice
{
    /// <summary>
    /// The player's microphone (MAIN_GDD › Ses iletişimi — yakın ses). One per launch. Steam running: Steam voice
    /// (Steam picks the microphone, Opus inside). Steam off (<c>-nosteam</c>, local tests): Unity's microphone (device
    /// from <see cref="VoiceChatSettings.Device"/>) and the 16 kHz ADPCM fallback.
    /// <para>
    /// Two kinds of users: the settings menu's mic test (<see cref="AcquireMonitor"/>: measure only, never sends) and
    /// the game's sender (<see cref="AcquireSender"/>: hands out encoded chunks while the mic is open). The mic is open
    /// while V is held (push to talk) or while the voice is above the threshold (open mic).
    /// </para>
    /// The level and <see cref="IsTransmitting"/> are the hook for the noise meter (MAIN_GDD › Sessizlik kuralı);
    /// whether the real voice counts as noise is still ❓ AÇIK, so nothing listens to it yet.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class VoiceInput : MonoBehaviour
    {
        /// <summary>The local player's voice level 0..1 every frame the mic is listening (noise-meter hook).</summary>
        public static event Action<float> LocalVoiceLevel;

        /// <summary>An encoded chunk to send (codec, bytes, length). The bytes are reused after the call: copy them.</summary>
        public static event Action<VoiceCodecId, byte[], int> Chunk;

        /// <summary>Smoothed 0..1 microphone level (for the mic test bar).</summary>
        public static float Level { get; private set; }

        /// <summary>True while this player's voice is being sent.</summary>
        public static bool IsTransmitting { get; private set; }

        /// <summary>True when Steam voice is used (the microphone is then chosen by Steam, not the game).</summary>
        public static bool UsesSteam => SteamBootstrap.Ready;

        static VoiceInput instance;
        static int monitors;
        static int senders;

        // Steam path
        bool steamRecording;
        bool steamDraining;
        byte[] steamBuffer = new byte[8 * 1024];
        byte[] steamPcm = new byte[20 * 1024];
        float[] steamLevelSamples = new float[10 * 1024];

        // Unity microphone path
        AudioClip micClip;
        string micDevice;
        int micReadPos;
        readonly float[] micFrame = new float[VoiceCodec.AdpcmFrameSamples];
        float[] micRaw = new float[VoiceCodec.AdpcmFrameSamples];
        int micRawFrame;          // device samples per 20 ms frame (320 when the device gives 16 kHz)
        float nextMicTry;
        readonly byte[] adpcmFrame = new byte[VoiceCodec.AdpcmFrameBytes];

        float openUntil;
        bool settingsDirty;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            monitors = 0;
            PushToTalkBlocked = null;
            senders = 0;
            LocalVoiceLevel = null;
            Chunk = null;
            Level = 0f;
            IsTransmitting = false;
        }

        /// <summary>Starts listening for the mic test; pair with <see cref="ReleaseMonitor"/>.</summary>
        public static void AcquireMonitor() { monitors++; Ensure(); }
        public static void ReleaseMonitor() => monitors = Mathf.Max(0, monitors - 1);

        /// <summary>Starts the game's sender; pair with <see cref="ReleaseSender"/>.</summary>
        public static void AcquireSender() { senders++; Ensure(); }
        public static void ReleaseSender() => senders = Mathf.Max(0, senders - 1);

        static void Ensure()
        {
            if (instance != null)
                return;
            var go = new GameObject("VoiceInput");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<VoiceInput>();
        }

        void OnEnable() => VoiceChatSettings.Changed += OnSettingsChanged;

        void OnDisable()
        {
            VoiceChatSettings.Changed -= OnSettingsChanged;
            StopSteam(true);
            StopMic();
            SetTransmitting(false);
        }

        void OnSettingsChanged() => settingsDirty = true;

        /// <summary>True while V is a letter, not the talk key (the lobby chat field is typing).</summary>
        public static System.Func<bool> PushToTalkBlocked;

        static bool PushToTalkHeld()
        {
            if (SteamBootstrap.OverlayOpen || (PushToTalkBlocked != null && PushToTalkBlocked()))
                return false;
            Keyboard kb = Keyboard.current;
            return kb != null && kb.vKey.isPressed;
        }

        void Update()
        {
            bool sending = senders > 0;
            bool listening = monitors > 0 || sending;
            MicMode mode = VoiceChatSettings.Mode;
            bool ptt = sending && mode == MicMode.PushToTalk && PushToTalkHeld();

            if (!listening)
            {
                StopSteam(true);
                StopMic();
                Level = Mathf.MoveTowards(Level, 0f, Time.unscaledDeltaTime * 4f);
                SetTransmitting(false);
                return;
            }

            float frameLevel = -1f;
            if (UsesSteam)
            {
                StopMic();
                // Steam: record while the menu test runs, in open-mic mode, or while V is held.
                bool record = monitors > 0 || mode == MicMode.OpenMic || ptt;
                if (record && !steamRecording)
                {
                    SteamUser.StartVoiceRecording();
                    steamRecording = true;
                    steamDraining = false;
                }
                else if (!record && steamRecording)
                    StopSteam(false);
                frameLevel = ReadSteam(sending, mode, ptt);
            }
            else
            {
                StopSteam(true);
                if (settingsDirty)
                    StopMic();
                settingsDirty = false;
                StartMic();
                frameLevel = ReadMic(sending, mode, ptt);
            }

            if (frameLevel >= 0f)
                Level = Mathf.Max(frameLevel, Mathf.MoveTowards(Level, frameLevel, Time.unscaledDeltaTime * 3f));
            else
                Level = Mathf.MoveTowards(Level, 0f, Time.unscaledDeltaTime * 3f);
            if (sending)
                LocalVoiceLevel?.Invoke(IsTransmitting ? Level : 0f);
        }

        /// <summary>Gate for one chunk: push to talk (held, or the tail after release) or open mic above threshold.</summary>
        bool Gate(bool sending, MicMode mode, bool ptt, float chunkLevel)
        {
            if (!sending)
                return false;
            if (mode == MicMode.PushToTalk)
                return ptt || steamDraining;
            if (chunkLevel >= VoiceChatSettings.Threshold)
                openUntil = Time.unscaledTime + VoiceChatConfig.Get().openMicRelease;
            return Time.unscaledTime < openUntil;
        }

        // ------------------------------------------------------------------ Steam

        float ReadSteam(bool sending, MicMode mode, bool ptt)
        {
            if (!steamRecording && !steamDraining)
            {
                SetTransmitting(false);
                return -1f;
            }
            float level = -1f;
            bool any = false;
            for (int guard = 0; guard < 8; guard++)
            {
                EVoiceResult r = SteamUser.GetAvailableVoice(out uint available);
                if (r == EVoiceResult.k_EVoiceResultNotRecording)
                {
                    steamDraining = false;
                    break;
                }
                if (r != EVoiceResult.k_EVoiceResultOK || available == 0)
                    break;
                if (available > steamBuffer.Length)
                    steamBuffer = new byte[(int)available * 2];
                r = SteamUser.GetVoice(true, steamBuffer, (uint)steamBuffer.Length, out uint written);
                if (r != EVoiceResult.k_EVoiceResultOK || written == 0)
                    break;
                float chunkLevel = MeasureSteam((int)written);
                level = Mathf.Max(level, chunkLevel);
                if (Gate(sending, mode, ptt, chunkLevel))
                {
                    any = true;
                    Chunk?.Invoke(VoiceCodecId.Steam, steamBuffer, (int)written);
                }
            }
            // Push to talk: the mic counts as open while V is held; open mic: while the gate is open.
            SetTransmitting(sending && (mode == MicMode.PushToTalk ? ptt || (steamDraining && any) : Time.unscaledTime < openUntil));
            return level;
        }

        float MeasureSteam(int compressedBytes)
        {
            const uint rate = 16000;   // enough for a level meter, cheaper than the output rate
            EVoiceResult r = SteamUser.DecompressVoice(steamBuffer, (uint)compressedBytes, steamPcm, (uint)steamPcm.Length, out uint pcmBytes, rate);
            if (r == EVoiceResult.k_EVoiceResultBufferTooSmall)
            {
                steamPcm = new byte[Mathf.Max(steamPcm.Length * 2, (int)pcmBytes)];
                r = SteamUser.DecompressVoice(steamBuffer, (uint)compressedBytes, steamPcm, (uint)steamPcm.Length, out pcmBytes, rate);
            }
            if (r != EVoiceResult.k_EVoiceResultOK)
                return 0f;
            int n = (int)pcmBytes / 2;
            if (steamLevelSamples.Length < n)
                steamLevelSamples = new float[n * 2];
            for (int i = 0; i < n; i++)
                steamLevelSamples[i] = (short)(steamPcm[2 * i] | (steamPcm[2 * i + 1] << 8)) / 32768f;
            return VoiceCodec.Level(steamLevelSamples, 0, n);
        }

        void StopSteam(bool hard)
        {
            if (steamRecording && SteamBootstrap.Ready)
                SteamUser.StopVoiceRecording();
            // After a stop Steam still hands out the last moment of speech; keep reading until it says "not recording".
            steamDraining = steamRecording && !hard && SteamBootstrap.Ready;
            steamRecording = false;
        }

        // ------------------------------------------------------------------ Unity microphone (no Steam)

        void StartMic()
        {
            if (micClip != null || Time.unscaledTime < nextMicTry)
                return;
            // A failed start (no device, permission, busy) is retried every few seconds, not every frame.
            nextMicTry = Time.unscaledTime + 3f;
            if (Microphone.devices == null || Microphone.devices.Length == 0)
            {
                Debug.LogWarning("[Voice] no microphone found.");
                return;
            }
            string wanted = VoiceChatSettings.Device;
            micDevice = string.IsNullOrEmpty(wanted) || Array.IndexOf(Microphone.devices, wanted) < 0 ? null : wanted;
            micClip = Microphone.Start(micDevice, true, 1, VoiceCodec.AdpcmRate);
            micReadPos = 0;
            if (micClip == null)
            {
                Debug.LogWarning($"[Voice] microphone '{micDevice ?? "default"}' did not start.");
                return;
            }
            Debug.Log($"[Voice] microphone '{micDevice ?? "default"}' started at {micClip.frequency} Hz.");
            // The device may not honour 16 kHz: read its own rate and resample each frame to 16 kHz.
            micRawFrame = Mathf.Max(1, Mathf.RoundToInt(VoiceCodec.AdpcmFrameSamples * (float)micClip.frequency / VoiceCodec.AdpcmRate));
            if (micRaw.Length != micRawFrame)
                micRaw = new float[micRawFrame];
        }

        void StopMic()
        {
            if (micClip == null)
                return;
            Microphone.End(micDevice);
            Destroy(micClip);
            micClip = null;
        }

        float ReadMic(bool sending, MicMode mode, bool ptt)
        {
            if (micClip == null)
            {
                SetTransmitting(false);
                return -1f;
            }
            int pos = Microphone.GetPosition(micDevice);
            if (pos < 0)
                return -1f;
            int len = micClip.samples;
            int available = (pos - micReadPos + len) % len;
            float level = -1f;
            while (available >= micRawFrame)
            {
                ReadMicFrame(len);
                available -= micRawFrame;
                float frameLevel = VoiceCodec.Level(micFrame, 0, micFrame.Length);
                level = Mathf.Max(level, frameLevel);
                if (Gate(sending, mode, ptt, frameLevel))
                {
                    ApplyAgc();
                    VoiceCodec.EncodeAdpcm(micFrame, 0, adpcmFrame, 0);
                    Chunk?.Invoke(VoiceCodecId.Adpcm, adpcmFrame, adpcmFrame.Length);
                }
            }
            SetTransmitting(sending && (mode == MicMode.PushToTalk ? ptt : Time.unscaledTime < openUntil));
            return level;
        }

        float agcGain = 1f;

        /// <summary>
        /// Automatic gain on the fallback mic (Steam voice has its own): brings quiet speech up to
        /// <see cref="VoiceChatConfig.agcTargetRms"/>, drops fast on loud frames, rises slowly, never lifts noise.
        /// </summary>
        void ApplyAgc()
        {
            VoiceChatConfig c = VoiceChatConfig.Get();
            double sum = 0;
            for (int i = 0; i < micFrame.Length; i++)
                sum += micFrame[i] * micFrame[i];
            float rms = (float)Math.Sqrt(sum / micFrame.Length);
            if (rms > c.agcNoiseFloor)
            {
                float want = Mathf.Clamp(c.agcTargetRms / rms, 1f, c.agcMaxGain);
                // 20 ms frames: down within a frame or two, up over about half a second.
                agcGain = want < agcGain ? Mathf.Lerp(agcGain, want, 0.6f) : Mathf.Lerp(agcGain, want, 0.04f);
            }
            for (int i = 0; i < micFrame.Length; i++)
                micFrame[i] = Mathf.Clamp(micFrame[i] * agcGain, -1f, 1f);
        }

        /// <summary>Reads one 20 ms frame at the device rate (split at the loop end) into <see cref="micFrame"/> at 16 kHz.</summary>
        void ReadMicFrame(int len)
        {
            int n = micRawFrame;
            int first = Mathf.Min(n, len - micReadPos);
            if (first == n)
                micClip.GetData(micRaw, micReadPos);
            else
            {
                // GetData into an exact-size buffer so nothing past the end is read; then the rest from the start.
                float[] a = new float[first];
                micClip.GetData(a, micReadPos);
                Array.Copy(a, micRaw, first);
                float[] b = new float[n - first];
                micClip.GetData(b, 0);
                Array.Copy(b, 0, micRaw, first, n - first);
            }
            micReadPos = (micReadPos + n) % len;
            if (n == VoiceCodec.AdpcmFrameSamples)
            {
                Array.Copy(micRaw, micFrame, n);
                return;
            }
            float step = (float)n / VoiceCodec.AdpcmFrameSamples;
            for (int i = 0; i < VoiceCodec.AdpcmFrameSamples; i++)
            {
                float p = i * step;
                int k = Mathf.Min((int)p, n - 2);
                float f = p - k;
                micFrame[i] = micRaw[k] + (micRaw[k + 1] - micRaw[k]) * f;
            }
        }

        // ------------------------------------------------------------------

        void SetTransmitting(bool on)
        {
            if (IsTransmitting == on)
                return;
            IsTransmitting = on;
            // Mutes the player's Steam friends voice chat while they talk in the game (Steamworks voice guide).
            if (SteamBootstrap.Ready)
                SteamFriends.SetInGameVoiceSpeaking(SteamUser.GetSteamID(), on);
        }

        void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }
    }
}
