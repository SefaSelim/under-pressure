// Under Pressure/Setup/Tutorial: builds the start-of-game tutorial (MAIN_GDD › Başlangıç eğitimi).
//  - Assets/Settings/Gameplay/TutorialConfig.asset: the four lessons (sonar code, helm wires, fuse box, oxygen), their
//    spotlight targets, the lines and subtitles read from Assets/Audio/Tutorial/Voice/TUTORIAL_LINES.md with the clips
//    of the same names, the radio sound effects and the subtitle font;
//  - scene root "Tutorial" (NetworkIdentity + TutorialDirector + TutorialPresenter);
//  - the R-48 on the table (scene root "TwoWayRadio"): TutorialRadio with its speaker, display and wire material.
// Re-runnable: it updates what it made. Saves the scene.
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Mirror;
using TMPro;
using UnderPressure.Tutorial;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    public static class TutorialSetup
    {
        const string ConfigPath = "Assets/Settings/Gameplay/TutorialConfig.asset";
        const string CabinScene = "SampleScene";
        const string VoiceDir = "Assets/Audio/Tutorial/Voice/";
        const string SfxDir = "Assets/Audio/Tutorial/";
        const string LinesFile = VoiceDir + "TUTORIAL_LINES.md";
        const string SubtitleFontPath = "Assets/Fonts/PTMono/PT Mono SDF.asset";
        const string RadioTraceMaterialPath = "Assets/Models/TwoWayRadio/Materials/UP_radio_led.mat";

        [MenuItem("Under Pressure/Setup/Tutorial")]
        public static string RunAll()
        {
            // The tutorial lives in the cabin scene; run elsewhere (the main menu) it would add a stray Tutorial object and save it.
            string active = EditorSceneManager.GetActiveScene().name;
            if (active != CabinScene)
            {
                string why = $"[TutorialSetup] open {CabinScene} first (the active scene is {active}); nothing changed.";
                Debug.LogWarning(why);
                return why;
            }
            var sb = new StringBuilder();
            TutorialConfig cfg = AssetDatabase.LoadAssetAtPath<TutorialConfig>(ConfigPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<TutorialConfig>();
                AssetDatabase.CreateAsset(cfg, ConfigPath);
                sb.AppendLine("config: created");
            }
            FillConfig(cfg, sb);
            EditorUtility.SetDirty(cfg);
            AssetDatabase.SaveAssets();
            sb.AppendLine(EnsureSceneObjects(cfg));
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[TutorialSetup]\n" + sb);
            return sb.ToString();
        }

        static void FillConfig(TutorialConfig cfg, StringBuilder sb)
        {
            // Lessons in order; spotlight targets are the station roots (world positions noted for reference).
            cfg.steps = new[]
            {
                // 0. Invite, first (user, 2026-11-29: the tutorial starts with one player; the green crew button on the aft
                //    door is shown and nothing goes on until the second player is aboard). One line; the cap also glows.
                Outline(StepLines(TutorialConfig.Puzzle.Invite, "INV_00", new string[0],
                    Spot("Crew_Button", new Vector3(0f, -0.03f, 0f), new Vector3(0.25f, 0.95f, 1.4f))),
                    "Crew_Button_Cap", "Crew_Button_Bezel", "Crew_Button_Base", "Crew_Button_Plate"),
                // 1. Radio: the two knobs and the direction keys (the radio case, port side, z 2.0).
                Outline(Step(TutorialConfig.Puzzle.RadioTuning, "TUT_R",
                    Spot("Radio_Pressed_Case", new Vector3(0.25f, 0f, -0.05f), new Vector3(1.1f, 1.3f, -0.4f))),
                    "Radio_Knob_Left_Pivot", "Radio_Knob_Right_Pivot", "Radio_Dir_*_Pivot"),
                // 2. Morse: the radio stays lit (the code comes from it), plus the sonar screen and keyboard on the left
                //    (z 0.7-1.2) and the chalk Morse chart on the right (z 2.6-3.4): three lights at once.
                Outline(Step(TutorialConfig.Puzzle.SonarCode, "TUT_M",
                    Spot("Radio_Pressed_Case", new Vector3(0.25f, 0f, -0.05f), new Vector3(1.1f, 1.3f, -0.4f)),
                    Spot("Screen_Sonar_Code", new Vector3(0.05f, -0.12f, -0.2f), new Vector3(1.1f, 1.3f, -0.3f)),
                    // centred on the chart's letters on the wall (a stray chalk word elsewhere is left out), straight in front
                    // of it, with a wider cone so the whole chart is in the bright part (user, 2026-11-29: it fell to one side)
                    Spot("Morse_Chalk_Chart", ClusterCentreOffset("Morse_Chalk_Chart"), new Vector3(1.6f, 0.15f, 0f), 70f)),   // at the chart's height: a slanted light is brightest level with the lamp
                    "Keyboard_Key_*_Pivot"),
                // 3. Torpedo (the sonar is open now): the contact screen and the joystick module; one American submarine
                //    comes (it fires, but cannot hurt the boat in the tutorial). Four lines: intro and three hints.
                Outline(StepLines(TutorialConfig.Puzzle.Torpedo, "TOR_00", new[] { "TOR_01", "TOR_02", "TOR_03" },
                    Spot("Listening_Contact_CRT_Display_Layers", new Vector3(0f, 0.03f, 0.1f), new Vector3(1.1f, 1.2f, -0.3f)),
                    Spot("Helm_Torpedo_Joystick", new Vector3(0f, 0.02f, -0.02f), new Vector3(-0.2f, 0.95f, -1.4f))),
                    "Torpedo_Joystick_Grip", "Torpedo_Fire_Button"),
                // 4. Helm: the wheel (the boat stays still in the tutorial; turning the wheel past 45° ends it). Two lines.
                Outline(StepLines(TutorialConfig.Puzzle.Helm, "DUM_00", new[] { "DUM_01" },
                    Spot("Helm_Bakelite_Wheel_Rim", Vector3.zero, new Vector3(0.1f, 1.0f, -1.5f))),
                    "Helm_Bakelite_Wheel_Rim", "Helm_Wheel_*"),
                // 3. Helm wires: the cabinet under the helm, lit from behind and above (the console would shade a top light),
                //    plus the paper card to the right of the cables (which sign goes in which socket).
                Outline(Step(TutorialConfig.Puzzle.HelmWires, "TUT_W",
                    Spot("WireCabinetStation", new Vector3(0f, 0.1f, -0.3f), new Vector3(0.2f, 0.9f, -1.7f)),
                    Spot("Wire_Note_Paper", CentreOffset("Wire_Note_Paper"), new Vector3(-0.15f, 0.85f, -1.5f))),
                    "Wire_Plug_*_Pivot"),
                // 4. Fuse box by the aft pressure door.
                Outline(Step(TutorialConfig.Puzzle.FuseBox, "TUT_F",
                    Spot("PowerFuseStation", Vector3.zero, new Vector3(-1.1f, 0.95f, 0.9f))),
                    "Fuse_Door_Pivot", "Fuse_Switch_*_Pivot"),
                // 5. Oxygen pumps on the starboard wall.
                Outline(Step(TutorialConfig.Puzzle.Oxygen, "TUT_O",
                    Spot("OxygenPressureStation", new Vector3(0f, 0.4f, 0.3f), new Vector3(-1.4f, 1.4f, -0.2f))),
                    "Oxygen_Release_A_Pivot", "Oxygen_Release_B_Pivot"),
                // 8. Exit and volume valves on the aft door: one line, information only (moves on when it ends).
                Outline(StepLines(TutorialConfig.Puzzle.ExitValves, "EXT_00", new string[0],
                    Spot("Aft_Hatch_Handwheel_Pivot", new Vector3(0f, 0.05f, 0f), new Vector3(0.3f, 1.0f, 1.5f))),
                    "Aft_Hatch_Handwheel_Pivot", "Volume_Wheel_*"),
            };
            cfg.openingLine = "TUT_00";
            cfg.endingLine = "TUT_99";

            var lines = new List<TutorialConfig.Line>();
            string md = File.ReadAllText(LinesFile, Encoding.UTF8);
            foreach (Match m in Regex.Matches(md, @"(?m)^\| ((?:TUT|TOR|DUM|EXT|INV)_\w+) \| [^|]* \| (.+?) \|\s*$"))
            {
                string id = m.Groups[1].Value;
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(VoiceDir + id + ".wav");
                if (clip == null) sb.AppendLine("line: MISSING clip " + id);
                lines.Add(new TutorialConfig.Line { id = id, clip = clip, subtitle = m.Groups[2].Value.Trim() });
            }
            // When each recorded part starts in a joined line (table "part starts" in the lines file).
            var partStarts = new Dictionary<string, float[]>();
            foreach (Match m in Regex.Matches(md, @"(?m)^\| ((?:TUT|TOR|DUM|EXT|INV)_\w+) \| ([0-9., ]+) \|\s*$"))
            {
                string[] bits = m.Groups[2].Value.Split(',');
                var t = new float[bits.Length];
                for (int k = 0; k < bits.Length; k++)
                    t[k] = float.Parse(bits[k].Trim(), System.Globalization.CultureInfo.InvariantCulture);
                partStarts[m.Groups[1].Value] = t;
            }
            int timed = 0;
            foreach (TutorialConfig.Line line in lines)
            {
                List<string> pages = TutorialConfig.SplitPages(line.subtitle, out List<int> partOf);
                partStarts.TryGetValue(line.id, out float[] starts);
                line.pageTimes = PageTimes(line.clip, pages, partOf, starts);
                if (line.pageTimes.Length > 0) timed++;
            }
            sb.AppendLine("subtitle pages timed to the recording's pauses: " + timed + " line(s)");
            cfg.lines = lines.ToArray();
            sb.AppendLine("lines: " + lines.Count);
            cfg.clickClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "SFX_Radio_Click.wav");
            cfg.staticClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "SFX_Radio_Static.wav");
            cfg.cutoffClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxDir + "SFX_Radio_Cutoff.wav");
            cfg.subtitleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SubtitleFontPath);
        }

        /// <summary>
        /// When each subtitle page after the first should appear, seconds from the start of the voice: the length-based
        /// estimate moved to the nearest pause in the recording (quiet stretches of at least 0.15 s), so the text
        /// changes where the speaker breaks (user, 2026-11-29: subtitles ran ahead of the voice). Empty for one page.
        /// </summary>
        static float[] PageTimes(AudioClip clip, List<string> pages, List<int> partOf, float[] partStarts)
        {
            if (clip == null || pages == null || pages.Count < 2)
                return new float[0];
            if (partStarts != null && partOf != null && partOf.Count == pages.Count && partStarts.Length > partOf[partOf.Count - 1])
            {
                // A line recorded in parts: a page that starts a part appears exactly when that part starts; pages inside
                // one part share that part's time by their length (user, 2026-11-29: the opening lines' text drifted).
                var partTimes = new float[pages.Count - 1];
                for (int pg = 1; pg < pages.Count; pg++)
                {
                    int part = partOf[pg];
                    if (partOf[pg - 1] != part)
                    {
                        partTimes[pg - 1] = partStarts[part];
                        continue;
                    }
                    int first = pg;
                    while (first > 0 && partOf[first - 1] == part) first--;
                    int lastPg = pg;
                    while (lastPg + 1 < pages.Count && partOf[lastPg + 1] == part) lastPg++;
                    float start = partStarts[part];
                    float end = part + 1 < partStarts.Length ? partStarts[part + 1] - 0.25f : clip.length - 0.25f;
                    int partChars = 0, before = 0;
                    for (int k = first; k <= lastPg; k++) partChars += pages[k].Length;
                    for (int k = first; k < pg; k++) before += pages[k].Length;
                    partTimes[pg - 1] = start + (end - start) * before / Mathf.Max(1, partChars);
                }
                return partTimes;
            }
            var data = new float[clip.samples * clip.channels];
            if (!clip.GetData(data, 0))
                return new float[0];
            const float win = 0.02f;
            int step = Mathf.Max(1, Mathf.RoundToInt(clip.frequency * win)) * clip.channels;
            int n = data.Length / step;
            var rms = new float[n];
            for (int i = 0; i < n; i++)
            {
                double acc = 0;
                for (int k = 0; k < step; k++) { float v = data[i * step + k]; acc += v * v; }
                rms[i] = (float)System.Math.Sqrt(acc / step);
            }
            var sorted = (float[])rms.Clone();
            System.Array.Sort(sorted);
            float loud = sorted[Mathf.Clamp((int)(n * 0.8f), 0, n - 1)];
            float quiet = loud * 0.22f;
            // Pause midpoints.
            var pauses = new List<float>();
            for (int i = 0; i < n; i++)
            {
                if (rms[i] >= quiet) continue;
                int j = i;
                while (j < n && rms[j] < quiet) j++;
                if ((j - i) * win >= 0.15f && i > 0 && j < n)
                    pauses.Add((i + j) * 0.5f * win);
                i = j;
            }
            int total = 0;
            foreach (string pg in pages) total += pg.Length;
            float length = clip.length, acc2 = 0f, last = 0f;
            var times = new float[pages.Count - 1];
            for (int p = 0; p < pages.Count - 1; p++)
            {
                acc2 += length * pages[p].Length / Mathf.Max(1, total);
                float best = acc2, bestD = float.MaxValue;
                foreach (float t in pauses)
                {
                    if (t <= last + 0.8f || t >= length - 0.5f) continue;
                    float d = Mathf.Abs(t - acc2);
                    if (d < bestD && d <= length * 0.25f) { bestD = d; best = t; }
                }
                times[p] = Mathf.Max(best, last + 0.8f);
                last = times[p];
            }
            return times;
        }

        /// <summary>A lesson with its own line ids: the opening and 0–3 hints (no hints: it only informs).</summary>
        static TutorialConfig.Step StepLines(TutorialConfig.Puzzle p, string intro, string[] hints, params TutorialConfig.Spot[] spots) =>
            new TutorialConfig.Step { puzzle = p, spots = spots, intro = intro, hints = hints };

        static TutorialConfig.Step Step(TutorialConfig.Puzzle p, string prefix, params TutorialConfig.Spot[] spots) =>
            new TutorialConfig.Step
            {
                puzzle = p, spots = spots,
                intro = prefix + "0", hints = new[] { prefix + "1", prefix + "2", prefix + "3" },
            };

        /// <summary>The objects that blink with a white outline during the lesson (what the crew must use).</summary>
        static TutorialConfig.Step Outline(TutorialConfig.Step s, params string[] names)
        {
            s.outlines = names;
            return s;
        }

        /// <summary>From an object's position to the middle of what it draws (for roots that sit at the origin).</summary>
        static Vector3 CentreOffset(string name)
        {
            GameObject go = GameObject.Find(name);
            if (go == null) return Vector3.zero;
            Renderer[] rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return Vector3.zero;
            Bounds b = rs[0].bounds;
            foreach (Renderer r in rs) b.Encapsulate(r.bounds);
            return b.center - go.transform.position;
        }

        static TutorialConfig.Spot Spot(string target, Vector3 aim, Vector3 lamp, float angle = 0f) =>
            new TutorialConfig.Spot { target = target, aimOffset = aim, lampOffset = lamp, angle = angle };

        /// <summary>
        /// Like <see cref="CentreOffset"/>, but only over the renderers within 1.5 m of their median position, so one piece
        /// that wandered elsewhere (a chalk word copied onto the aft door) does not pull the light off the main group.
        /// </summary>
        static Vector3 ClusterCentreOffset(string name)
        {
            GameObject go = GameObject.Find(name);
            if (go == null) return Vector3.zero;
            Renderer[] rs = go.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return Vector3.zero;
            float[] xs = new float[rs.Length], ys = new float[rs.Length], zs = new float[rs.Length];
            for (int i = 0; i < rs.Length; i++) { Vector3 c = rs[i].bounds.center; xs[i] = c.x; ys[i] = c.y; zs[i] = c.z; }
            System.Array.Sort(xs); System.Array.Sort(ys); System.Array.Sort(zs);
            var median = new Vector3(xs[rs.Length / 2], ys[rs.Length / 2], zs[rs.Length / 2]);
            bool any = false;
            Bounds b = default;
            foreach (Renderer r in rs)
            {
                if (Vector3.Distance(r.bounds.center, median) > 1.5f) continue;
                if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
            }
            return (any ? b.center : median) - go.transform.position;
        }

        static string EnsureSceneObjects(TutorialConfig cfg)
        {
            var sb = new StringBuilder();
            GameObject root = GameObject.Find("Tutorial");
            if (root == null)
            {
                root = new GameObject("Tutorial");
                root.AddComponent<NetworkIdentity>();
                sb.AppendLine("scene: + Tutorial");
            }
            var director = root.GetComponent<TutorialDirector>();
            if (director == null) director = root.AddComponent<TutorialDirector>();
            director.config = cfg;
            if (root.GetComponent<TutorialPresenter>() == null) root.AddComponent<TutorialPresenter>();
            EditorUtility.SetDirty(director);

            sb.Append(SetupRadio(cfg));
            return sb.ToString();
        }

        /// <summary>Puts TutorialRadio on the R-48 and points it at the model's speaker, case and display.</summary>
        public static string SetupRadio(TutorialConfig cfg)
        {
            GameObject radio = GameObject.Find(cfg.radioName);
            if (radio == null)
                return "radio: scene object not found: " + cfg.radioName + "\n";
            Transform Part(string name) => radio.transform.Find("TwoWayRadio_" + name);
            Renderer Mesh(string name) => Part(name) != null ? Part(name).GetComponent<Renderer>() : null;
            var talker = radio.GetComponent<TutorialRadio>();
            if (talker == null) talker = radio.AddComponent<TutorialRadio>();
            talker.speaker = Part("Speaker_Grille");
            talker.body = Mesh("Case");
            talker.screen = Mesh("Screen");
            talker.digits = Mesh("Screen_Text");
            talker.unlitSegments = null;
            if (talker.screen != null)
                foreach (Material m in talker.screen.sharedMaterials)
                    if (m != null && m.name == "UP_led_red") talker.unlitSegments = m;
            talker.traceMaterial = AssetDatabase.LoadAssetAtPath<Material>(RadioTraceMaterialPath);
            EditorUtility.SetDirty(talker);
            bool complete = talker.speaker != null && talker.body != null && talker.screen != null &&
                            talker.digits != null && talker.unlitSegments != null && talker.traceMaterial != null;
            return "radio: " + cfg.radioName + (complete ? " wired\n" : " wired, but a part is missing\n");
        }
    }
}
