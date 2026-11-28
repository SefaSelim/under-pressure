using TMPro;
using UnderPressure.Power;
using UnityEngine;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// The small green LCD windows on the helm levers (MAIN_GDD: Sürüş › Kollar): SKOR shows the notch and the real
    /// speed ("YARIM 2.8"), DIFF shows which way the nose points and the depth from the start height ("DAL -1.8M").
    /// Display only: reads the drive's values every frame on every peer; dark while the ship's power is out.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HelmLeverReadout : MonoBehaviour
    {
        public SubmarineDrive drive;
        [Tooltip("Ship power (the windows are dark while it is out). Found in the scene when empty.")]
        public PowerFuseStation power;
        public TMP_Text speedText;
        public TMP_Text depthText;
        [Tooltip("Below this nose lever value either way the DIFF window reads DÜZ.")]
        public float levelBand = 0.12f;

        void Start()
        {
            if (drive == null) drive = FindAnyObjectByType<SubmarineDrive>();
            if (power == null) power = FindAnyObjectByType<PowerFuseStation>();
        }

        void LateUpdate()
        {
            if (drive == null || drive.settings == null)
                return;
            bool on = power == null || power.Powered;
            if (speedText != null)
            {
                speedText.enabled = on;
                if (on)
                {
                    string[] names = drive.settings.notchNames;
                    int notch = Mathf.Clamp(Mathf.RoundToInt(drive.VisualValue(HelmControlId.Speed)), 0, Mathf.Max(0, drive.settings.NotchCount - 1));
                    string n = names != null && notch < names.Length ? names[notch] : notch.ToString();
                    Set(speedText, n + " " + drive.SimSpeed.ToString("0.0"));
                }
            }
            if (depthText != null)
            {
                depthText.enabled = on;
                if (on)
                {
                    float lever = drive.VisualValue(HelmControlId.Nose);
                    string way = lever > levelBand ? "DAL" : lever < -levelBand ? "ÇIK" : "DÜZ";
                    float d = drive.SimDepth;
                    Set(depthText, way + " " + (d >= 0f ? "+" : "") + d.ToString("0.0") + "M");
                }
            }
        }

        static void Set(TMP_Text t, string s)
        {
            if (t.text != s) t.text = s;
        }
    }
}
