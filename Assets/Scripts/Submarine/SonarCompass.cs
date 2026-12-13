using UnderPressure.Interaction;
using UnderPressure.Interaction.Logic;
using UnderPressure.Power;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The four small compass lamps on the helm sonar screen's frame (MAIN_GDD: Sonar minimap ekranı › Pusula):
    /// K (kuzey, north) at the top, G (güney) at the bottom, D (doğu) on the right, B (batı) on the left. The way out is
    /// always north, so the lamps tell the pilot which way to turn back:
    /// heading within <see cref="northHalfAngle"/> of north → K blinks green; turned too far left (west) → D blinks
    /// yellow ("turn right"); too far right (east) → B blinks yellow ("turn left"); heading south (beyond
    /// <see cref="southHalfAngle"/> off north) → G blinks red. Only one lamp is lit at a time; a few degrees of
    /// hysteresis keep the lamp from chattering at a boundary. Without ship power every lamp is dark.
    /// Every peer drives its own lamps from the drive's simulated heading; nothing is networked.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SonarCompass : MonoBehaviour
    {
        public enum Lamp { None = -1, K = 0, D = 1, G = 2, B = 3 }

        [Tooltip("The submarine drive (its simulated heading: 0 = north, +90 = east).")]
        public SubmarineDrive drive;
        [Tooltip("Ship power (lamps dark while the power is out). Found in the scene when empty.")]
        public PowerFuseStation power;
        [Tooltip("Lamp renderers in the order K, D, G, B.")]
        public Renderer[] lamps = new Renderer[4];
        [Tooltip("Found by lampNames under this submarine when set (SubmarineV2); empty: the lamps above.")]
        public string submarineName = "";
        public string[] lampNames = { "Compass_Lamp_K", "Compass_Lamp_D", "Compass_Lamp_G", "Compass_Lamp_B" };

        [Header("Zones (degrees off north)")]
        [Tooltip("Up to this far off north the K lamp is green.")]
        public float northHalfAngle = 35f;
        [Tooltip("Beyond this far off north the G lamp is red.")]
        public float southHalfAngle = 120f;
        [Tooltip("A lamp keeps burning this many degrees past its boundary before the next one takes over.")]
        public float hysteresis = 5f;

        [Header("Look")]
        [ColorUsage(false, true)] public Color green = new Color(0.25f, 1.6f, 0.45f);
        [ColorUsage(false, true)] public Color yellow = new Color(1.7f, 1.15f, 0.15f);
        [ColorUsage(false, true)] public Color red = new Color(1.9f, 0.12f, 0.08f);
        [Tooltip("Blink period per colour (green, yellow, red), seconds: the further off course, the faster.")]
        public Vector3 blinkPeriod = new Vector3(1.2f, 0.8f, 0.45f);
        [Tooltip("Share of the period the lamp is lit.")]
        [Range(0.1f, 0.9f)] public float duty = 0.6f;
        [Tooltip("Base colour of an unlit lamp: dark coloured glass.")]
        [Range(0f, 1f)] public float unlitGlass = 0.18f;
        [Tooltip("Seconds the filament takes to warm up and to fade (0 = at once).")]
        public float lampRise, lampFall;

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        Lamp current = Lamp.K;
        MaterialPropertyBlock block;
        readonly float[] glow = new float[4];

        /// <summary>The lamp that is lit now (None while the power is out).</summary>
        public Lamp Current => Powered ? current : Lamp.None;
        bool Powered => power == null || power.Powered;

        void Start()
        {
            if (drive == null) drive = FindAnyObjectByType<SubmarineDrive>();
            if (power == null) power = FindAnyObjectByType<PowerFuseStation>();
            block = new MaterialPropertyBlock();
            if (!string.IsNullOrEmpty(submarineName))
            {
                Transform sub = Sea.SeaLifeUtil.FindRoot(submarineName);
                lamps = new Renderer[lampNames.Length];
                for (int i = 0; i < lamps.Length; i++)
                    if ((lamps[i] = ModelPart.Find<Renderer>(sub, lampNames[i])) == null)
                        Debug.LogWarning("SonarCompass: no lamp " + lampNames[i] + " under " + submarineName, this);
            }
            if (drive == null)
            {
                Debug.LogWarning("SonarCompass: no SubmarineDrive; lamps stay dark.", this);
                enabled = false;
                Apply(Lamp.None, false);
            }
        }

        /// <summary>The lamp for a heading, given the lamp lit before (hysteresis). 0 = north, +90 = east.</summary>
        public static Lamp Pick(float heading, Lamp before, float north, float south, float hysteresis)
        {
            float off = Mathf.DeltaAngle(0f, heading);   // + = turned right (east), - = turned left (west)
            float abs = Mathf.Abs(off);
            // Widen the zone of the lamp that is already lit by the hysteresis.
            float n = north + (before == Lamp.K ? hysteresis : 0f);
            float s = south - (before == Lamp.G ? hysteresis : 0f);
            if (abs <= n) return Lamp.K;
            if (abs >= s) return Lamp.G;
            // Sideways: stay on the same side's lamp unless clearly across north (only possible through the K zone).
            return off < 0f ? Lamp.D : Lamp.B;
        }

        void Update()
        {
            current = Pick(drive.SimHeading, current, northHalfAngle, southHalfAngle, hysteresis);
            Lamp lit = Powered ? current : Lamp.None;
            float period = lit == Lamp.K ? blinkPeriod.x : lit == Lamp.G ? blinkPeriod.z : blinkPeriod.y;
            bool on = lit != Lamp.None && Mathf.Repeat(Time.time, Mathf.Max(0.05f, period)) < period * duty;
            Apply(lit, on);
        }

        Color ColourOf(Lamp l) => l == Lamp.K ? green : l == Lamp.G ? red : yellow;

        void Apply(Lamp lit, bool on)
        {
            if (block == null) block = new MaterialPropertyBlock();
            for (int i = 0; i < lamps.Length; i++)
            {
                Renderer r = lamps[i];
                if (r == null) continue;
                var l = (Lamp)i;
                Color c = ColourOf(l);
                Color glass = new Color(Mathf.Clamp01(c.r * 0.5f), Mathf.Clamp01(c.g * 0.5f), Mathf.Clamp01(c.b * 0.5f)) * unlitGlass;
                float k = glow[i] = LampGlow.Step(glow[i], on && l == lit, lampRise, lampFall, Time.deltaTime);
                r.GetPropertyBlock(block);
                block.SetColor(BaseColorId, Color.Lerp(glass, new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b)), k));
                block.SetColor(EmissionId, c * (2.2f * k * k));
                r.SetPropertyBlock(block);
            }
        }
    }
}
