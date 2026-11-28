using System.Collections.Generic;
using UnderPressure.Radio.Logic;
using UnityEngine;

namespace UnderPressure.Radio
{
    /// <summary>
    /// Finds the radio and sonar parts of the submarine model by name (SYSTEM_MAP › Radio and sonar station parts).
    /// Everything sits under <c>Station_Soviet_Listening</c> in the submarine FBX.
    /// </summary>
    public sealed class RadioStationParts
    {
        public const string StationRootName = "Station_Soviet_Listening";

        public Transform Root;
        public Transform KnobLeft, KnobRight;
        public readonly Dictionary<RadioDirection, Transform> Directions = new Dictionary<RadioDirection, Transform>();
        public readonly Dictionary<char, Transform> Keys = new Dictionary<char, Transform>();
        public Transform KeyBackspace, KeyEnter;
        public Transform ScreenSonarCode, ScreenSonarInput, ScreenRadio;
        public Renderer LockLamp;
        public Transform ContactDisplay;

        public bool IsComplete => Root != null && KnobLeft != null && KnobRight != null && Directions.Count == 4
                                  && ScreenSonarCode != null && ScreenSonarInput != null && ScreenRadio != null;

        public static RadioStationParts Find()
        {
            var p = new RadioStationParts();
            GameObject rootGo = GameObject.Find(StationRootName);
            if (rootGo == null)
                return p;
            p.Root = rootGo.transform;

            var byName = new Dictionary<string, Transform>();
            foreach (Transform t in p.Root.GetComponentsInChildren<Transform>(true))
                byName.TryAdd(t.name, t);

            Transform Get(string n) => byName.TryGetValue(n, out Transform t) ? t : null;

            p.KnobLeft = Get("Radio_Knob_Left_Pivot");
            p.KnobRight = Get("Radio_Knob_Right_Pivot");
            Add(p, RadioDirection.North, Get("Radio_Dir_North_Pivot"));
            Add(p, RadioDirection.East, Get("Radio_Dir_East_Pivot"));
            Add(p, RadioDirection.South, Get("Radio_Dir_South_Pivot"));
            Add(p, RadioDirection.West, Get("Radio_Dir_West_Pivot"));
            for (char c = 'A'; c <= 'Z'; c++)
            {
                Transform k = Get("Keyboard_Key_" + c + "_Pivot");
                if (k != null)
                    p.Keys[c] = k;
            }
            p.KeyBackspace = Get("Keyboard_Key_Backspace_Pivot");
            p.KeyEnter = Get("Keyboard_Key_Enter_Pivot");
            p.ScreenSonarCode = Get("Screen_Sonar_Code");
            p.ScreenSonarInput = Get("Screen_Sonar_Input");
            p.ScreenRadio = Get("Screen_Radio_Display");
            Transform lamp = Get("Radio_Lock_Lamp_Lens");
            p.LockLamp = lamp != null ? lamp.GetComponent<Renderer>() : null;
            p.ContactDisplay = Get("Listening_Contact_CRT_Display_Layers");
            return p;
        }

        static void Add(RadioStationParts p, RadioDirection d, Transform t)
        {
            if (t != null)
                p.Directions[d] = t;
        }

        public string MissingReport()
        {
            var missing = new List<string>();
            if (Root == null) missing.Add(StationRootName);
            if (KnobLeft == null) missing.Add("Radio_Knob_Left_Pivot");
            if (KnobRight == null) missing.Add("Radio_Knob_Right_Pivot");
            if (Directions.Count < 4) missing.Add("Radio_Dir_*_Pivot (" + Directions.Count + "/4)");
            if (Keys.Count < 26) missing.Add("Keyboard_Key_*_Pivot (" + Keys.Count + "/26)");
            if (KeyBackspace == null) missing.Add("Keyboard_Key_Backspace_Pivot");
            if (KeyEnter == null) missing.Add("Keyboard_Key_Enter_Pivot");
            if (ScreenSonarCode == null) missing.Add("Screen_Sonar_Code");
            if (ScreenSonarInput == null) missing.Add("Screen_Sonar_Input");
            if (ScreenRadio == null) missing.Add("Screen_Radio_Display");
            if (LockLamp == null) missing.Add("Radio_Lock_Lamp_Lens");
            if (ContactDisplay == null) missing.Add("Listening_Contact_CRT_Display_Layers");
            return missing.Count == 0 ? "none" : string.Join(", ", missing);
        }
    }
}
