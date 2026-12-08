using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.Audio;

namespace UnderPressure.Intro
{
    /// <summary>
    /// What both endings do to the running game (MAIN_GDD › Zafer finali, Kötü son): the server ends the run (forced events
    /// held, the oxygen and torpedo stations stopped, so nothing restarts the scene) and this peer puts the game away
    /// (cursor freed and hidden, no walking or stations, other cameras blanked, screen-space HUD and OnGUI presenters off,
    /// player bodies hidden, the effects mixer group faded out without touching the saved level). <see cref="Restore"/>
    /// undoes all of it (scene unload, leaving Play Mode).
    /// </summary>
    public sealed class EndingRun
    {
        readonly List<(Camera c, int mask)> blanked = new List<(Camera, int)>();
        readonly List<Canvas> hiddenCanvases = new List<Canvas>();
        readonly List<Behaviour> stopped = new List<Behaviour>();
        readonly List<Renderer> hiddenBodies = new List<Renderer>();
        CursorLockMode cursorLock;
        bool cursorVisible;
        bool heldEvents;
        AudioMixer mixer;
        float sfxDb, sfxTarget = 0f, sfxStart;
        float fadeTime, fadeLength;

        /// <summary>The camera that was Camera.main when the game was put away (its clear flags and far plane).</summary>
        public Camera MainCamera { get; private set; }

        /// <summary>True once either ending has ended the run on this peer.</summary>
        public static bool Any { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Any = false;

        /// <summary>Ends the run (server) and puts the game away on this peer; game effects fade out over <paramref name="sfxFade"/> s.</summary>
        public void Begin(float sfxFade)
        {
            Any = true;
            UnderPressure.Menu.InGameSettings.CloseAny();   // the ending takes the screen
            if (NetworkServer.active)
            {
                UnderPressure.Events.MandatoryEventDirector.Held = true;
                heldEvents = true;
                foreach (var s in Object.FindObjectsByType<UnderPressure.Oxygen.OxygenStation>()) Stop(s);
                foreach (var s in Object.FindObjectsByType<UnderPressure.Torpedo.TorpedoStation>()) Stop(s);
            }

            cursorLock = Cursor.lockState;
            cursorVisible = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;

            MainCamera = Camera.main;
            foreach (Camera c in Camera.allCameras)
                if (c.targetTexture == null)
                {
                    blanked.Add((c, c.cullingMask));
                    c.cullingMask = 0;
                }
            foreach (Canvas c in Object.FindObjectsByType<Canvas>())
                if (c.isRootCanvas && c.renderMode != RenderMode.WorldSpace && c.enabled)
                {
                    c.enabled = false;
                    hiddenCanvases.Add(c);
                }
            // Players: no walking, no stations, no bodies in the shots (the stand-ins play them).
            foreach (var m in Object.FindObjectsByType<UnderPressure.Player.PlayerMotor>())
            {
                if (m.isLocalPlayer)
                {
                    Stop(m);
                    Stop(m.GetComponent<UnderPressure.Player.PlayerInteractor>());
                }
                foreach (Renderer r in m.GetComponentsInChildren<Renderer>())
                    if (r.enabled) { r.enabled = false; hiddenBodies.Add(r); }
            }
            // HUD drawn with OnGUI (the oxygen and torpedo presenters also draw the old red end screens).
            foreach (var p in Object.FindObjectsByType<UnderPressure.Oxygen.OxygenPresenter>()) Stop(p);
            foreach (var p in Object.FindObjectsByType<UnderPressure.Periscope.PeriscopePresenter>()) Stop(p);
            foreach (var p in Object.FindObjectsByType<UnderPressure.Torpedo.TorpedoPresenter>()) Stop(p);
            foreach (var p in Object.FindObjectsByType<UnderPressure.Multiplayer.InviteOverlay>()) Stop(p);
            // A tutorial still running (only when testing, or a very fast crew) drives the cabin lamps: put it away too.
            foreach (var p in Object.FindObjectsByType<UnderPressure.Tutorial.TutorialPresenter>()) Stop(p);

            // Every game sound goes through the effects group: fade the group out (the saved level is not touched).
            mixer = Resources.Load<AudioMixer>("Audio/UP_Mixer");
            if (mixer != null && !mixer.GetFloat("SfxVolume", out sfxStart))
                sfxStart = 0f;
            sfxTarget = -80f;
            fadeTime = 0f;
            fadeLength = Mathf.Max(0f, sfxFade);
            sfxDb = sfxStart;
            ApplySfx(fadeLength <= 0f ? 1f : 0f);
        }

        /// <summary>Per frame while the ending plays: carries the effects fade.</summary>
        public void Tick(float dt)
        {
            if (mixer == null || fadeTime >= fadeLength)
                return;
            fadeTime += dt;
            ApplySfx(Mathf.Clamp01(fadeTime / Mathf.Max(0.01f, fadeLength)));
        }

        void ApplySfx(float k)
        {
            if (mixer == null) return;
            // Fade in loudness, not in dB, so the tail does not hang and then drop.
            float lin = Mathf.Lerp(Mathf.Pow(10f, sfxStart / 20f), 0f, k);
            sfxDb = lin > 1e-4f ? 20f * Mathf.Log10(lin) : sfxTarget;
            mixer.SetFloat("SfxVolume", sfxDb);
        }

        void Stop(Behaviour b)
        {
            if (b != null && b.enabled)
            {
                b.enabled = false;
                stopped.Add(b);
            }
        }

        /// <summary>
        /// The two comrades for the cabin shots (stand-ins, like the opening's): the helmsman and the sonar man at the
        /// config's spots, colliders removed, the Sailor animator, look-at IK and one character shadow each.
        /// </summary>
        public static List<GameObject> SpawnStandIns(OutroConfig cfg, string prefix, out OutroLookAt helm, out OutroLookAt sonar)
        {
            helm = sonar = null;
            var list = new List<GameObject>();
            if (cfg == null || cfg.agentModel == null)
                return list;
            var spots = new[] { (cfg.helmSpot, cfg.helmYaw), (cfg.sonarSpot, cfg.sonarYaw) };
            for (int i = 0; i < spots.Length; i++)
            {
                var a = Object.Instantiate(cfg.agentModel, spots[i].Item1, Quaternion.Euler(0f, spots[i].Item2, 0f));
                a.name = prefix + i;
                a.transform.localScale = Vector3.one * cfg.agentScale;
                foreach (var col in a.GetComponentsInChildren<Collider>())
                    Object.Destroy(col);
                var anim = a.GetComponentInChildren<Animator>();
                if (anim == null)
                    anim = a.AddComponent<Animator>();
                if (cfg.agentController != null)
                    anim.runtimeAnimatorController = cfg.agentController;
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                var look = anim.gameObject.AddComponent<OutroLookAt>();
                if (i == 0) helm = look; else sonar = look;
                a.AddComponent<UnderPressure.Player.CharacterShadowLight>();
                list.Add(a);
            }
            return list;
        }

        public void Restore()
        {
            Cursor.lockState = cursorLock;
            Cursor.visible = cursorVisible;
            foreach (var (c, mask) in blanked) if (c != null) c.cullingMask = mask;
            foreach (Canvas c in hiddenCanvases) if (c != null) c.enabled = true;
            foreach (Renderer r in hiddenBodies) if (r != null) r.enabled = true;
            foreach (Behaviour b in stopped) if (b != null) b.enabled = true;
            blanked.Clear();
            hiddenCanvases.Clear();
            hiddenBodies.Clear();
            stopped.Clear();
            if (heldEvents && NetworkServer.active)
                UnderPressure.Events.MandatoryEventDirector.Held = false;
            heldEvents = false;
            UnderPressure.Settings.AudioLevels.ApplyAll();
            Any = false;
        }
    }
}
