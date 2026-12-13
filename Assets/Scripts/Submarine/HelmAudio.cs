using UnderPressure.Interaction;
using UnderPressure.Sea;
using UnderPressure.Settings;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The sounds of the new boat's helm: the wheel's gear, the levers' notches and stops, and the engine's hum through
    /// the hull. Recorded handwheel sounds where the project has them, the rest made in code at the PS1 pack's 22 kHz.
    /// Everything is 3D and on the effects channel; every peer plays its own from what it sees (<see cref="HelmFeel"/>).
    /// </summary>
    public sealed class HelmAudio : MonoBehaviour
    {
        const int SampleRate = 22050;

        HelmFeelConfig cfg;
        SubmarineDrive drive;
        AudioSource[] shots;
        AudioSource turn, slide, engine;
        AudioClip notchClip, notchEndClip, levelClip, engineClip, slideClip;
        float turnGoal, slideGoal, revs, gearAt;
        int next;

        public void Init(HelmFeelConfig config, SubmarineDrive source)
        {
            cfg = config;
            drive = source;
            shots = new AudioSource[6];
            for (int i = 0; i < shots.Length; i++)
                shots[i] = Source("Helm_OneShot_" + i, false, cfg.controlRange);
            // A spring-loaded pawl drops into a steel notch: the click, then the weight behind it.
            notchClip = Make("HelmNotch", 0.22f, (t, r) =>
                (Noise(r) * 0.55f + Sin(1720f, t) * 0.3f) * Mathf.Exp(-t * 330f)
                + (Sin(196f, t) * 0.6f + Sin(318f, t) * 0.25f) * Mathf.Exp(-t * 38f)
                + Late(t, 0.034f, r) * 0.45f);
            // STOP and FULL: the same with the quadrant's end plate behind it.
            notchEndClip = Make("HelmNotchEnd", 0.34f, (t, r) =>
                (Noise(r) * 0.6f + Sin(1480f, t) * 0.3f) * Mathf.Exp(-t * 290f)
                + (Sin(104f, t) * 0.8f + Sin(231f, t) * 0.35f) * Mathf.Exp(-t * 24f)
                + Late(t, 0.041f, r) * 0.5f);
            levelClip = Make("HelmLevel", 0.12f, (t, r) =>
                (Noise(r) * 0.4f + Sin(1240f, t) * 0.25f) * Mathf.Exp(-t * 360f) + Sin(262f, t) * Mathf.Exp(-t * 60f) * 0.35f);
            slideClip = MakeLoop("HelmSlide", 1.2f, SlideSample);
            engineClip = MakeLoop("HelmEngine", 3f, EngineSample);

            if (cfg.gearTurn != null)
            {
                turn = Source("Helm_GearTurn", true, cfg.controlRange);
                turn.clip = cfg.gearTurn;
                turn.pitch = 0.7f;
            }
            slide = Source("Helm_LeverSlide", true, cfg.controlRange);
            slide.clip = slideClip;
            engine = Source("Helm_EngineHum", true, cfg.engineRange);
            engine.clip = engineClip;
            engine.spatialBlend = 0.75f;   // part of it comes up through the deck, wherever you stand
            Transform room = ModelPart.Find(SeaLifeUtil.FindRoot(drive.submarineName), cfg.engineRoom);
            engine.transform.position = room != null ? Middle(room) : transform.position;
            revs = EngineGoal;
        }

        static Vector3 Middle(Transform room)
        {
            Bounds b = default;
            bool any = false;
            foreach (Renderer r in room.GetComponentsInChildren<Renderer>())
            {
                if (any) b.Encapsulate(r.bounds);
                else { b = r.bounds; any = true; }
            }
            return any ? b.center : room.position;
        }

        AudioSource Source(string name, bool loop, Vector2 range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Logarithmic;
            s.minDistance = range.x;
            s.maxDistance = range.y;
            s.dopplerLevel = 0f;
            AudioLevels.Route(s, AudioChannel.Sfx);
            return s;
        }

        // ------------------------------------------------------------ what the controls do

        public void Gear(Vector3 at, float loud)
        {
            if (Time.time < gearAt)
                return;   // a spun wheel purrs, it does not rattle
            gearAt = Time.time + 0.045f;
            Shot(cfg.gearTick, at, cfg.gearTickVolume * Mathf.Lerp(0.35f, 1f, loud), 0.78f, 0.07f);
        }

        public void Turning(Vector3 at, float loud)
        {
            turnGoal = loud > 0.04f ? loud : 0f;
            if (turn != null) turn.transform.position = at;
        }

        public void Sliding(Vector3 at, float loud)
        {
            slideGoal = loud > 0.04f ? loud : 0f;
            slide.transform.position = at;
        }

        /// <param name="at">The lever's knob.</param>
        /// <param name="end">STOP or the last notch.</param>
        /// <param name="high">0 at STOP, 1 at the last notch: the clicks climb with the speed.</param>
        public void Notch(Vector3 at, bool end, float high) =>
            Shot(end ? notchEndClip : notchClip, at, cfg.notchVolume, Mathf.Lerp(0.92f, 1.08f, high), 0.035f);

        public void Level(Vector3 at) => Shot(levelClip, at, cfg.notchVolume * 0.5f, 1f, 0.05f);

        public void Stop(Vector3 at, float strength, float pitch) =>
            Shot(cfg.endStop, at, cfg.endStopVolume * Mathf.Lerp(0.35f, 1f, strength), pitch, 0.05f);

        void Shot(AudioClip clip, Vector3 at, float volume, float pitch, float jitter)
        {
            if (clip == null)
                return;
            AudioSource s = shots[next];
            for (int k = 0; k < shots.Length && s.isPlaying; k++)
            {
                next = (next + 1) % shots.Length;
                s = shots[next];
            }
            next = (next + 1) % shots.Length;
            s.transform.position = at;
            s.pitch = pitch * (1f + Random.Range(-jitter, jitter));
            s.PlayOneShot(clip, Mathf.Clamp01(volume * Random.Range(0.88f, 1f)));
        }

        // ------------------------------------------------------------ loops

        // Half from the lever, half from the real speed: the note rises as soon as the lever moves and keeps climbing.
        float EngineGoal
        {
            get
            {
                SubmarineDriveSettings s = drive.settings;
                if (s == null || drive.engineHeld)
                    return 0f;
                float max = Mathf.Max(0.1f, s.MaxSpeed);
                float order = s.NotchSpeed(Mathf.RoundToInt(drive.VisualValue(HelmControlId.Speed))) / max;
                return Mathf.Clamp01(0.5f * order + 0.5f * drive.SimSpeed / max);
            }
        }

        public void Step(float dt)
        {
            Loop(turn, turnGoal * cfg.gearTurnVolume, dt, 0.08f);
            Loop(slide, slideGoal * cfg.leverSlideVolume, dt, 0.06f);
            revs = Mathf.Lerp(revs, EngineGoal, 1f - Mathf.Exp(-dt / Mathf.Max(0.05f, cfg.engineFollow)));
            engine.pitch = Mathf.Lerp(cfg.enginePitch.x, cfg.enginePitch.y, revs);
            Loop(engine, revs > 0.01f ? cfg.engineVolume * Mathf.Sqrt(revs) : 0f, dt, 0.25f);
        }

        static void Loop(AudioSource s, float goal, float dt, float time)
        {
            if (s == null)
                return;
            if (goal > 0.003f && !s.isPlaying)
            {
                s.volume = 0f;
                s.Play();
            }
            s.volume = Mathf.Lerp(s.volume, goal, 1f - Mathf.Exp(-dt / time));
            if (goal <= 0.003f && s.volume < 0.003f && s.isPlaying)
                s.Stop();
        }

        void OnDestroy()
        {
            foreach (AudioClip c in new[] { notchClip, notchEndClip, levelClip, slideClip, engineClip })
                if (c != null) Destroy(c);
        }

        // ------------------------------------------------------------ synthesis

        delegate float Synth(float t, System.Random r);

        static AudioClip Make(string name, float seconds, Synth f)
        {
            int n = Mathf.RoundToInt(seconds * SampleRate);
            var d = new float[n];
            var r = new System.Random(1985);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                d[i] = Mathf.Clamp(f(t, r) * Mathf.Clamp01(t / 0.001f) * Mathf.Clamp01((seconds - t) / 0.008f), -1f, 1f);
            }
            return Clip(name, d);
        }

        // The tail is cross-faded into the start, so the loop has no seam.
        AudioClip MakeLoop(string name, float seconds, Synth f)
        {
            int n = Mathf.RoundToInt(seconds * SampleRate), fade = SampleRate / 5;
            var raw = new float[n + fade];
            var r = new System.Random(1985);
            low = rough = 0f;
            for (int i = 0; i < raw.Length; i++)
                raw[i] = f(i / (float)SampleRate, r);
            var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float u = i < fade ? i / (float)fade : 1f;
                d[i] = Mathf.Clamp(raw[i] * u + (u < 1f ? raw[n + i] * (1f - u) : 0f), -1f, 1f);
            }
            return Clip(name, d);
        }

        static AudioClip Clip(string name, float[] d)
        {
            var clip = AudioClip.Create(name, d.Length, 1, SampleRate, false);
            clip.SetData(d, 0);
            return clip;
        }

        float low, rough;   // filter memory of the loop being made

        // Dry steel on grease.
        float SlideSample(float t, System.Random r)
        {
            low += (Noise(r) - low) * 0.16f;
            rough += (low - rough) * 0.02f;
            return (low - rough) * (0.5f + 0.9f * Mathf.PerlinNoise(t * 31f, 0.7f));
        }

        // Electric motors and a slow screw behind 40 m of steel. Whole cycles per second, so the loop's ends are in phase.
        float EngineSample(float t, System.Random r)
        {
            low += (Noise(r) - low) * 0.03f;
            float blade = 0.72f + 0.28f * Sin(5f, t);
            float hum = Sin(45f, t) * 0.34f + Sin(90f, t) * 0.26f + Sin(135f, t) * 0.12f + Sin(270f, t) * 0.05f;
            return (hum + low * 1.3f) * blade * 0.8f;
        }

        static float Late(float t, float after, System.Random r)
        {
            float k = t - after;
            return k > 0f ? (Noise(r) * 0.4f + Sin(2300f, k) * 0.25f) * Mathf.Exp(-k * 260f) : 0f;
        }

        static float Noise(System.Random r) => (float)(r.NextDouble() * 2.0 - 1.0);
        static float Sin(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);
    }
}
