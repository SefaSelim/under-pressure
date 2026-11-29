using UnityEngine;

namespace UnderPressure.Torpedo
{
    /// <summary>
    /// Procedural sounds of the counter-torpedo battle (MAIN_GDD › Karşı torpido), no audio files, like
    /// <see cref="Oxygen.OxygenAudio"/>: the launch (a deep tube thump, compressed air, the tube door), the dry click of an
    /// empty tube, the button's click, the sonar's blips as the sweep finds a contact, the American launch transient, the
    /// wave alert, the homing ping of an incoming torpedo (faster as it closes), our hit far out (a muffled boom), the
    /// confirm chirp of a kill, a hull hit (a hard close blast with groaning steel) and the sinking.
    /// </summary>
    /// <remarks>Local presentation; <see cref="TorpedoPresenter"/> drives it on every peer. Clips are built once.</remarks>
    [DisallowMultipleComponent]
    public sealed class TorpedoSound : MonoBehaviour
    {
        public enum Cue { Launch, DryClick, Button, Blip, BlipHot, EnemyLaunch, WaveAlert, HomingPing, DistantBoom, KillChirp, HullHit, Sink, Loaded }

        int sr;
        AudioSource scopeSrc, helmSrc, flat;
        AudioSource[] boomSrc;   // own sources for blasts: they change pitch with distance
        int nextBoom;
        AudioClip boomNear;
        AudioClip launch, dry, buttonClick, blip, blipHot, enemyLaunch, alert, homing, boom, chirp, hullHit, sink, loaded;
        bool ready;
        System.Random rng = new System.Random(17);

        public void Init(Transform scope, Transform helm, float minDistance, float maxDistance)
        {
            sr = AudioSettings.outputSampleRate;
            scopeSrc = Source("Torpedo_ScopeAudio", scope, minDistance, maxDistance);
            helmSrc = Source("Torpedo_HelmAudio", helm, minDistance, maxDistance * 1.4f);
            var fg = new GameObject("Torpedo_FlatAudio");
            fg.transform.SetParent(transform, false);
            flat = fg.AddComponent<AudioSource>();
            flat.playOnAwake = false;
            flat.spatialBlend = 0f;

            launch = MakeLaunch();
            dry = MakeDry();
            buttonClick = MakeButton();
            blip = MakeBlip("TorpBlip", 1180f, 0.32f);
            blipHot = MakeBlip("TorpBlipHot", 1560f, 0.5f);
            enemyLaunch = MakeEnemyLaunch();
            alert = MakeAlert();
            homing = MakeHoming();
            boom = MakeBoom("TorpBoomFar", 2.6f, 32f, 0.7f, 320f);     // far: muffled, deep, long
            boomNear = MakeBoom("TorpBoomNear", 1.9f, 46f, 0.5f, 2600f); // near: a hard bright crack
            boomSrc = new AudioSource[4];
            for (int i = 0; i < boomSrc.Length; i++)
            {
                var bg = new GameObject("Torpedo_BoomAudio_" + i);
                bg.transform.SetParent(transform, false);
                boomSrc[i] = bg.AddComponent<AudioSource>();
                boomSrc[i].playOnAwake = false;
                boomSrc[i].spatialBlend = 0f;
            }
            chirp = MakeChirp();
            hullHit = MakeHullHit();
            sink = MakeSink();
            loaded = MakeLoaded();
            ready = true;
        }

        AudioSource Source(string n, Transform at, float min, float max)
        {
            var go = new GameObject(n);
            go.transform.SetParent(at != null ? at : transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = min;
            s.maxDistance = max;
            s.dopplerLevel = 0f;
            return s;
        }

        void OnDestroy()
        {
            foreach (AudioClip c in new[] { launch, dry, buttonClick, blip, blipHot, enemyLaunch, alert, homing, boom, boomNear, chirp, hullHit, sink, loaded })
                if (c != null) Destroy(c);
        }

        public void Play(Cue cue, float volume = 1f)
        {
            if (!ready)
                return;
            float pitch = 0.96f + 0.08f * (float)rng.NextDouble();
            switch (cue)
            {
                case Cue.Launch: One(helmSrc, launch, 1.0f * volume, pitch); One(flat, launch, 0.35f * volume, pitch * 0.9f); break;
                case Cue.DryClick: One(helmSrc, dry, 0.8f * volume, pitch); break;
                case Cue.Button: One(helmSrc, buttonClick, 0.6f * volume, pitch); break;
                case Cue.Blip: One(scopeSrc, blip, 0.35f * volume, 1f); break;
                case Cue.BlipHot: One(scopeSrc, blipHot, 0.5f * volume, 1f); break;
                case Cue.EnemyLaunch: One(scopeSrc, enemyLaunch, 0.8f * volume, pitch); break;
                case Cue.WaveAlert: One(scopeSrc, alert, 0.525f * volume, 1f); One(flat, alert, 0.126f * volume, 1f); break;   // sirens 30 % quieter (user 2026-11-29; was 0.75 / 0.18)
                case Cue.HomingPing: One(flat, homing, 0.28f * volume, 1f); One(scopeSrc, homing, 0.35f * volume, 1f); break;
                case Cue.DistantBoom: One(flat, boom, 0.8f * volume, pitch); break;
                case Cue.KillChirp: One(scopeSrc, chirp, 0.7f * volume, 1f); break;
                case Cue.HullHit: One(flat, hullHit, 1f * volume, pitch); break;
                case Cue.Sink: One(flat, sink, 1f * volume, 1f); break;
                case Cue.Loaded: One(helmSrc, loaded, 0.55f * volume, 1f); break;
            }
        }

        /// <summary>
        /// One of our blasts out in the water, heard by its distance (0 = at the hull … 1 = the scope's rim): near is
        /// loud, sharp and a little higher; far is quiet, muffled and deep (the near and far recordings are mixed).
        /// </summary>
        public void PlayBlast(float distance01)
        {
            if (!ready)
                return;
            float d = Mathf.Clamp01(distance01);
            float vol = Mathf.Lerp(1f, 0.28f, Mathf.Pow(d, 0.8f));
            float pitch = Mathf.Lerp(1.08f, 0.78f, d) * (0.97f + 0.06f * (float)rng.NextDouble());
            AudioSource a = boomSrc[nextBoom], b = boomSrc[(nextBoom + 1) % boomSrc.Length];
            nextBoom = (nextBoom + 2) % boomSrc.Length;
            a.pitch = pitch;
            b.pitch = pitch;
            a.PlayOneShot(boomNear, vol * (1f - d));
            b.PlayOneShot(boom, vol * Mathf.Lerp(0.35f, 1f, d));
        }

        static void One(AudioSource s, AudioClip c, float v, float pitch)
        {
            if (s == null || c == null)
                return;
            // sources are shared: changing their pitch would re-pitch sounds still playing, so it stays at 1
            _ = pitch;
            s.PlayOneShot(c, Mathf.Clamp01(v));
        }

        // ------------------------------------------------------------ synthesis

        float Noise() => (float)rng.NextDouble() * 2f - 1f;

        AudioClip Clip(string n, float[] d)
        {
            Normalize(d, 0.9f);
            AudioClip c = AudioClip.Create(n, d.Length, 1, sr, false);
            c.SetData(d, 0);
            return c;
        }

        static void Normalize(float[] d, float peak)
        {
            float m = 1e-5f;
            foreach (float v in d) m = Mathf.Max(m, Mathf.Abs(v));
            float k = peak / m;
            for (int i = 0; i < d.Length; i++) d[i] *= k;
        }

        // one-pole low pass coefficient for a cutoff in Hz
        float Lp(float hz) => 1f - Mathf.Exp(-2f * Mathf.PI * hz / sr);

        AudioClip MakeLaunch()
        {
            // 0–40 ms: the tube's piston slams (low thump, pitch falling 70 → 35 Hz); 30–700 ms: compressed air rushes
            // out (band-limited noise swelling then dying); ~450 ms: the outer door's clank.
            float len = 1.3f;
            var d = new float[(int)(sr * len)];
            float ph = 0f, lpA = 0f, lpB = 0f, a1 = Lp(1400f), a2 = Lp(260f);
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float f = Mathf.Lerp(70f, 35f, Mathf.Clamp01(t / 0.25f));
                ph += 2f * Mathf.PI * f / sr;
                float thump = Mathf.Sin(ph) * Mathf.Exp(-t * 7f) * (t < 0.004f ? t / 0.004f : 1f);
                float n = Noise();
                lpA += a1 * (n - lpA);
                lpB += a2 * (lpA - lpB);
                float airEnv = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.02f, 0.12f, t)) * Mathf.Exp(-Mathf.Max(0f, t - 0.12f) * 4.2f);
                float air = (lpA - lpB) * airEnv * 0.9f + lpB * airEnv * 0.5f;
                float ct = t - 0.45f;
                float clank = ct > 0f ? (Mathf.Sin(2f * Mathf.PI * 410f * ct) * 0.5f + Mathf.Sin(2f * Mathf.PI * 663f * ct) * 0.3f) * Mathf.Exp(-ct * 30f) : 0f;
                d[i] = thump * 1.3f + air + clank * 0.35f;
            }
            return Clip("TorpLaunch", d);
        }

        AudioClip MakeDry()
        {
            var d = new float[(int)(sr * 0.18f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                d[i] = (Mathf.Sin(2f * Mathf.PI * 1900f * t) * 0.5f + Noise() * 0.6f) * Mathf.Exp(-t * 90f)
                       + Mathf.Sin(2f * Mathf.PI * 240f * t) * Mathf.Exp(-t * 40f) * 0.4f;
            }
            return Clip("TorpDry", d);
        }

        AudioClip MakeButton()
        {
            var d = new float[(int)(sr * 0.06f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                d[i] = (Noise() * 0.5f + Mathf.Sin(2f * Mathf.PI * 3100f * t)) * Mathf.Exp(-t * 160f);
            }
            return Clip("TorpButton", d);
        }

        AudioClip MakeBlip(string n, float hz, float len)
        {
            // a sonar blip: a clean tone with a short echo behind it
            var d = new float[(int)(sr * len)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Min(1f, t / 0.003f) * Mathf.Exp(-t * 26f);
                float e = t - 0.09f;
                float echo = e > 0f ? Mathf.Exp(-e * 30f) * 0.3f : 0f;
                d[i] = Mathf.Sin(2f * Mathf.PI * hz * t) * (env + echo);
            }
            return Clip(n, d);
        }

        AudioClip MakeEnemyLaunch()
        {
            // far, sharp transient: a crack and a short rising whine of a propeller spinning up
            var d = new float[(int)(sr * 0.7f)];
            float ph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                ph += 2f * Mathf.PI * Mathf.Lerp(600f, 1500f, Mathf.Clamp01(t / 0.6f)) / sr;
                float crack = Noise() * Mathf.Exp(-t * 60f);
                float whine = Mathf.Sin(ph) * Mathf.SmoothStep(0f, 1f, t / 0.08f) * Mathf.Exp(-t * 4f) * 0.4f;
                d[i] = crack + whine;
            }
            return Clip("TorpEnemyLaunch", d);
        }

        AudioClip MakeAlert()
        {
            // two-tone warning, twice
            var d = new float[(int)(sr * 1.0f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                int step = Mathf.FloorToInt(t / 0.25f);
                float local = t - step * 0.25f;
                float hz = step % 2 == 0 ? 880f : 660f;
                float env = Mathf.Min(1f, local / 0.01f) * Mathf.Clamp01((0.22f - local) / 0.02f);
                float sq = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * hz * t)) * 0.35f + Mathf.Sin(2f * Mathf.PI * hz * t) * 0.65f;
                d[i] = sq * env;
            }
            return Clip("TorpAlert", d);
        }

        AudioClip MakeHoming()
        {
            // the incoming torpedo's own active sonar: a hard, narrow ping
            var d = new float[(int)(sr * 0.25f)];
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float env = Mathf.Min(1f, t / 0.002f) * Mathf.Exp(-t * 22f);
                d[i] = (Mathf.Sin(2f * Mathf.PI * 2350f * t) + 0.3f * Mathf.Sin(2f * Mathf.PI * 4700f * t)) * env;
            }
            return Clip("TorpHoming", d);
        }

        AudioClip MakeBoom(string n, float len, float bassHz, float bassAmt, float cutoff)
        {
            var d = new float[(int)(sr * len)];
            float lp1 = 0f, lp2 = 0f, a = Lp(cutoff), ph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp1 += a * (Noise() - lp1);
                lp2 += a * (lp1 - lp2);
                ph += 2f * Mathf.PI * Mathf.Lerp(bassHz * 1.6f, bassHz, Mathf.Clamp01(t / 0.4f)) / sr;
                float env = Mathf.Min(1f, t / 0.01f) * Mathf.Exp(-t * 2.6f);
                d[i] = (lp2 * 2.2f + Mathf.Sin(ph) * bassAmt) * env;
            }
            return Clip(n, d);
        }

        AudioClip MakeChirp()
        {
            // the kill confirm: a falling double chirp
            var d = new float[(int)(sr * 0.4f)];
            float ph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                float local = t % 0.16f;
                ph += 2f * Mathf.PI * Mathf.Lerp(1800f, 900f, local / 0.16f) / sr;
                float env = t < 0.32f ? Mathf.Min(1f, local / 0.004f) * Mathf.Exp(-local * 22f) : 0f;
                d[i] = Mathf.Sin(ph) * env;
            }
            return Clip("TorpChirp", d);
        }

        AudioClip MakeLoaded()
        {
            // the tube is loaded again (user, 2026-11-29): a short metal latch clack, then a small rising two-note beep
            var d = new float[(int)(sr * 0.42f)];
            float lp = 0f, a = Lp(1800f), ph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                float clack = t < 0.05f ? lp * Mathf.Exp(-t * 90f) * 1.4f : 0f;
                float beep = 0f;
                if (t > 0.12f && t < 0.38f)
                {
                    float bt = t - 0.12f;
                    float f = bt < 0.1f ? 1320f : 1760f;
                    float local = bt < 0.1f ? bt : bt - 0.12f;
                    ph += 2f * Mathf.PI * f / sr;
                    float env = local < 0f ? 0f : Mathf.Min(1f, local / 0.004f) * Mathf.Exp(-local * 18f);
                    beep = (Mathf.Sin(ph) + 0.25f * Mathf.Sin(ph * 2f)) * env * 0.5f;
                }
                d[i] = clack + beep;
            }
            return Clip("TorpLoaded", d);
        }

        AudioClip MakeHullHit()
        {
            // close blast: hard broadband crack, sub-bass punch, the hull ringing and groaning after
            float len = 3.2f;
            var d = new float[(int)(sr * len)];
            float lp = 0f, a = Lp(2600f), ph = 0f, gph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                ph += 2f * Mathf.PI * Mathf.Lerp(90f, 28f, Mathf.Clamp01(t / 0.5f)) / sr;
                gph += 2f * Mathf.PI * (55f + 8f * Mathf.Sin(t * 3.1f)) / sr;
                float crack = lp * Mathf.Exp(-t * 7f) * 1.6f;
                float punch = Mathf.Sin(ph) * Mathf.Exp(-t * 3.5f) * 1.2f;
                float ring = (Mathf.Sin(2f * Mathf.PI * 213f * t) * 0.4f + Mathf.Sin(2f * Mathf.PI * 347f * t) * 0.25f) * Mathf.Exp(-t * 1.6f) * 0.5f;
                float groan = Mathf.Sin(gph + Mathf.Sin(gph * 0.5f) * 2f) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.9f, t)) * Mathf.Exp(-Mathf.Max(0f, t - 0.9f) * 1.2f) * 0.35f;
                d[i] = (crack + punch + ring + groan) * Mathf.Min(1f, t / 0.002f);
            }
            return Clip("TorpHullHit", d);
        }

        AudioClip MakeSink()
        {
            // the last hit, then the hull gives: long groan, rushing water, a deep failing boom
            float len = 6f;
            var d = new float[(int)(sr * len)];
            float lp = 0f, a = Lp(700f), gph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = (float)i / sr;
                lp += a * (Noise() - lp);
                gph += 2f * Mathf.PI * Mathf.Lerp(70f, 32f, t / len) / sr;
                float rush = lp * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 2.5f, t)) * 1.4f;
                float groan = Mathf.Sin(gph + 1.5f * Mathf.Sin(gph * 0.33f)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1.2f, t)) * 0.6f;
                float bt = t - 2.4f;
                float boom2 = bt > 0f ? Mathf.Sin(2f * Mathf.PI * 30f * bt) * Mathf.Exp(-bt * 1.5f) * 0.9f : 0f;
                d[i] = (rush + groan + boom2) * Mathf.Clamp01((len - t) / 1.5f);
            }
            return Clip("TorpSink", d);
        }
    }
}

