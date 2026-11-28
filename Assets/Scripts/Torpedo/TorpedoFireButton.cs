using UnderPressure.Interaction;
using UnderPressure.Player;
using UnityEngine;

namespace UnderPressure.Torpedo
{
    /// <summary>
    /// The red fire button to the right of the TORPEDA joystick (MAIN_GDD › Karşı torpido, user decision 2026-11-28):
    /// aim at it with the crosshair and left-click to launch a torpedo at the sonar's crosshair. Drawn on every peer: the
    /// red cap goes in on every press (a launch or a dry click), glows softly when the tube is loaded, sits dark while it
    /// loads, and is dead without power.
    /// </summary>
    /// <remarks>
    /// The parts are built by <c>Under Pressure/Setup/Torpedo Station</c> under <c>Helm_Torpedo_Joystick</c>
    /// (<c>Torpedo_Fire_Button</c> › <c>Fire_Button_Cap</c>, which moves along local −Y, the panel normal). The trigger box
    /// for the crosshair is fitted at start (no saved collider). The server decides; this only asks and shows.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class TorpedoFireButton : MonoBehaviour, IAimTarget
    {
        public TorpedoStation station;
        public string capName = "Fire_Button_Cap";
        [Tooltip("How far the cap goes in, metres.")]
        [Range(0f, 0.01f)] public float travel = 0.005f;
        [Tooltip("Glow of the red cap when the tube is loaded (emission multiplier).")]
        [Min(0f)] public float readyGlow = 1.4f;

        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        Transform cap;
        Vector3 capRest;
        Renderer[] capRenderers;
        MaterialPropertyBlock block;
        Color emissionBase = new Color(1f, 0.12f, 0.06f);
        float press, pressUntil, glow;
        bool hovered;

        void Start()
        {
            if (station == null)
                station = FindAnyObjectByType<TorpedoStation>();
            cap = transform.Find(capName);
            if (cap != null)
            {
                capRest = cap.localPosition;
                capRenderers = cap.GetComponentsInChildren<Renderer>(true);
                if (capRenderers.Length > 0 && capRenderers[0].sharedMaterial != null
                    && capRenderers[0].sharedMaterial.HasProperty(EmissionColor))
                    emissionBase = capRenderers[0].sharedMaterial.GetColor(EmissionColor);
            }
            block = new MaterialPropertyBlock();
            var meshes = new System.Collections.Generic.List<MeshFilter>();
            foreach (MeshFilter mf in GetComponentsInChildren<MeshFilter>(true))
                if (mf.GetComponent<TMPro.TMP_Text>() == null && !mf.name.Contains("Plate"))
                    meshes.Add(mf);   // the button itself, not its label plate
            AimTriggerBox.Fit(transform, meshes, 0.03f);
            if (station != null)
                station.Fx += OnFx;
        }

        void OnDestroy()
        {
            if (station != null)
                station.Fx -= OnFx;
        }

        void OnFx(TorpedoFx kind, Vector2 pos, int value)
        {
            if (kind == TorpedoFx.Fired || kind == TorpedoFx.DryFire)
                Press();   // the other player sees it go in too
        }

        void Press() => pressUntil = Time.unscaledTime + 0.14f;

        // ------------------------------------------------------------ crosshair

        public bool CanAim => station != null && !station.Sunk;
        public float Reach => station != null && station.config != null ? station.config.reachMeters : 1.6f;
        public string Label => "ATEŞ DÜĞMESİ";

        public string Hint
        {
            get
            {
                if (station == null) return null;
                if (!station.Powered) return "elektrik yok  ·  ateşlenmez";
                if (!station.TubeReady) return $"TÜP DOLUYOR  ·  %{Mathf.FloorToInt(station.LoadProgress * 100f)}";
                return "sol tık: ATEŞ";
            }
        }

        public void SetHovered(bool on) => hovered = on;

        public void Click()
        {
            if (station == null)
                return;
            Press();
            bool fires = station.Powered && station.TubeReady;
            station.RequestFire();
            // a firm push: a small nod on a dry click, a real thump when the tube fires
            ViewKick.Add(fires ? 6f : 1.5f, fires ? Random.Range(-1.2f, 1.2f) : 0f);
        }

        // ------------------------------------------------------------ look

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float now = Time.unscaledTime;
            if (cap != null)
            {
                float want = now < pressUntil ? 1f : 0f;
                // fast in, slower spring back out
                press = Mathf.Lerp(press, want, 1f - Mathf.Exp(-(want > press ? 60f : 16f) * dt));
                cap.localPosition = capRest + Vector3.down * (travel * press);
            }
            if (capRenderers == null || capRenderers.Length == 0 || station == null)
                return;
            // loaded: a slow warm pulse (brighter under the crosshair); loading: a faint ember; no power: dark
            float target = 0f;
            if (station.Powered && !station.Sunk)
                target = station.TubeReady ? readyGlow * (0.75f + 0.25f * Mathf.Sin(now * 3.2f)) * (hovered ? 1.25f : 1f)
                                           : 0.12f;
            glow = Mathf.Lerp(glow, target, 1f - Mathf.Exp(-10f * dt));
            foreach (Renderer r in capRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(EmissionColor, emissionBase * glow);
                r.SetPropertyBlock(block);
            }
        }
    }
}
