using System.IO;
using System.Text;
using Mirror;
using TMPro;
using UnderPressure.Interaction;
using UnderPressure.SubmarineSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable setup of the captain's room mechanics in SubmarineV2_Test (MAIN_GDD › Kaptan odası). Everything goes
    /// into objects of its own in the scene; the room prefabs and the models are only read. Prints PASS or FAIL for
    /// every part it needs and saves the scene. So far: the helm.
    /// </summary>
    public static class CaptainRoomSetup
    {
        const string ScenePath = "Assets/Scenes/SubmarineV2_Test.unity";
        const string Boat = "SubmarineV2";
        const string HelmObject = "HelmSystem";
        const string WorldObject = "Env_UnderwaterWorld";

        const string JamSettings = "Assets/Settings/Gameplay/SubmarineDriveSettings.asset";
        const string SettingsPath = "Assets/Settings/Gameplay/SubmarineDriveSettings_V2.asset";
        const string FeelPath = "Assets/Settings/Gameplay/HelmFeelConfig.asset";
        const string Sounds = "Assets/Audio/Submarine/";
        const string GripModel = "1a19766c762599f4184228143f70330e";
        const string GripTop = "3b995ebd6cc63484992be28f7dfd63ef";
        const string GripSide = "19b2f37cb2cde624eb99ee3bcd9e8483";

        const string SpeedArm = "Lever_SKOR_Arm", NoseArm = "Lever_DIFF_Arm";

        // The pressure hull and the bow dome: outside water that meets this goes out.
        static readonly Vector3 HullMiddle = new Vector3(0f, 1.5f, 1.9f);
        const float HullRadius = 2.8f, HullLength = 45.8f;

        [MenuItem("Under Pressure/Setup/Captain Room (SubmarineV2)")]
        public static string RunAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return Report("FAIL: stop Play Mode first", false);
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
                return Report("FAIL: open " + ScenePath + " first (open now: " + scene.path + ")", false);

            var sb = new StringBuilder();
            SubmarineDriveSettings settings = EnsureSettings(sb);
            HelmFeelConfig feel = EnsureFeel(sb);
            GameObject helm = EnsureHelm(scene, settings, feel, sb);
            AssetDatabase.SaveAssets();
            bool ok = Check(scene, helm, settings, feel, sb);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            sb.AppendLine("scene saved");
            return Report(sb.ToString(), ok);
        }

        static string Report(string text, bool ok)
        {
            text = "[CaptainSetup] " + (ok ? "ALL PASS" : "FAIL") + "\n" + text;
            if (ok) Debug.Log(text);
            else Debug.LogError(text);
            return text;
        }

        // ------------------------------------------------------------ assets

        // Same numbers as the jam boat; only the words on the lever windows are English (no Turkish inside the new boat).
        static SubmarineDriveSettings EnsureSettings(StringBuilder sb)
        {
            var s = AssetDatabase.LoadAssetAtPath<SubmarineDriveSettings>(SettingsPath);
            if (s != null)
            {
                sb.AppendLine("settings: exists " + SettingsPath);
                return s;
            }
            AssetDatabase.CopyAsset(JamSettings, SettingsPath);
            s = AssetDatabase.LoadAssetAtPath<SubmarineDriveSettings>(SettingsPath);
            s.notchNames = new[] { "STOP", "SLOW", "HALF", "FULL" };
            s.detectionDepth = 1000f;   // the jam's depth warning: there are no ships over the new boat yet
            EditorUtility.SetDirty(s);
            sb.AppendLine("settings: created " + SettingsPath);
            return s;
        }

        static HelmFeelConfig EnsureFeel(StringBuilder sb)
        {
            var cfg = AssetDatabase.LoadAssetAtPath<HelmFeelConfig>(FeelPath);
            bool created = cfg == null;
            if (created)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FeelPath));
                cfg = ScriptableObject.CreateInstance<HelmFeelConfig>();
                AssetDatabase.CreateAsset(cfg, FeelPath);
            }
            // Only empty slots are filled: tuning by hand survives another run.
            if (cfg.gearTick == null) cfg.gearTick = AssetDatabase.LoadAssetAtPath<AudioClip>(Sounds + "SFX_Handwheel_Tick.wav");
            if (cfg.gearTurn == null) cfg.gearTurn = AssetDatabase.LoadAssetAtPath<AudioClip>(Sounds + "SFX_Handwheel_Turn.wav");
            if (cfg.endStop == null) cfg.endStop = AssetDatabase.LoadAssetAtPath<AudioClip>(Sounds + "SFX_Handwheel_Stop.wav");
            EditorUtility.SetDirty(cfg);
            sb.AppendLine("feel config: " + (created ? "created " : "exists ") + FeelPath);
            return cfg;
        }

        static T ByGuid<T>(string guid) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));

        // ------------------------------------------------------------ the scene

        static GameObject Root(Scene scene, string name)
        {
            foreach (GameObject r in scene.GetRootGameObjects())
                if (r.name == name)
                    return r;
            return null;
        }

        static T Ensure<T>(GameObject go) where T : Component
        {
            T c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        static GameObject EnsureHelm(Scene scene, SubmarineDriveSettings settings, HelmFeelConfig feelConfig, StringBuilder sb)
        {
            // Nothing in it until the first map is made; the water's particles are tied to it, so they stream past.
            GameObject world = Root(scene, WorldObject);
            if (world == null)
                world = new GameObject(WorldObject);

            GameObject go = Root(scene, HelmObject);
            bool created = go == null;
            if (created)
                go = new GameObject(HelmObject);

            Ensure<NetworkIdentity>(go);
            var drive = Ensure<SubmarineDrive>(go);
            var wheel = Ensure<HelmWheel>(go);
            var gauges = Ensure<HelmGauges>(go);
            var readout = Ensure<HelmLeverReadout>(go);
            var compass = Ensure<SonarCompass>(go);
            var impact = Ensure<HullImpactFeel>(go);
            var feel = Ensure<HelmFeel>(go);

            feel.drive = drive;
            feel.config = feelConfig;

            impact.impactClip = AssetDatabase.LoadAssetAtPath<AudioClip>(Sounds + "SFX_Hull_Impact.wav");

            drive.settings = settings;
            drive.worldRoot = world.transform;
            drive.submarineName = Boat;
            drive.canyonMap = null;
            drive.hullCollision = false;
            drive.cabinKillVolume = KillVolume(go.transform);
            drive.impactFeel = impact;
            drive.speedLever = Lever(go.transform, "Lever_Speed", drive, feel, HelmControlId.Speed, SpeedArm);
            drive.noseLever = Lever(go.transform, "Lever_Nose", drive, feel, HelmControlId.Nose, NoseArm);

            wheel.drive = drive;
            wheel.feel = feel;
            wheel.submarineName = Boat;
            wheel.gripModel = ByGuid<GameObject>(GripModel);
            wheel.gripTopMaterial = ByGuid<Material>(GripTop);
            wheel.gripSideMaterial = ByGuid<Material>(GripSide);

            gauges.drive = drive;
            gauges.submarineName = Boat;

            readout.drive = drive;
            readout.submarineName = Boat;
            readout.diveWord = "DIVE";
            readout.riseWord = "RISE";
            readout.levelWord = "LEVEL";
            readout.decimalPoint = true;

            compass.drive = drive;
            compass.submarineName = Boat;
            if (created)
            {
                gauges.needleResponse = 7f;
                gauges.needleDamping = 0.5f;   // worn needles swing past the value and back
                compass.lampRise = 0.07f;
                compass.lampFall = 0.22f;
            }

            foreach (Component c in go.GetComponentsInChildren<Component>(true))
                EditorUtility.SetDirty(c);
            EditorUtility.SetDirty(go);
            sb.AppendLine("scene object: " + (created ? "created " : "updated ") + HelmObject);
            return go;
        }

        static Collider KillVolume(Transform parent)
        {
            Transform t = parent.Find("Cabin_ParticleKill");
            if (t == null)
            {
                t = new GameObject("Cabin_ParticleKill").transform;
                t.SetParent(parent, false);
            }
            t.gameObject.layer = 2;   // Ignore Raycast
            t.SetPositionAndRotation(HullMiddle, Quaternion.identity);
            var c = Ensure<CapsuleCollider>(t.gameObject);
            c.isTrigger = true;
            c.direction = 2;
            c.center = Vector3.zero;
            c.radius = HullRadius;
            c.height = HullLength;
            return c;
        }

        static HelmLever Lever(Transform parent, string name, SubmarineDrive drive, HelmFeel feel, HelmControlId id, string arm)
        {
            Transform t = parent.Find(name);
            if (t == null)
            {
                t = new GameObject(name).transform;
                t.SetParent(parent, false);
            }
            var lever = Ensure<HelmLever>(t.gameObject);
            lever.drive = drive;
            lever.feel = feel;
            lever.controlId = id;
            lever.armName = arm;
            lever.submarineName = Boat;
            return lever;
        }

        // ------------------------------------------------------------ the check

        static bool Check(Scene scene, GameObject helm, SubmarineDriveSettings settings, HelmFeelConfig feel, StringBuilder sb)
        {
            bool ok = true;
            void Line(bool good, string what)
            {
                ok &= good;
                sb.AppendLine((good ? "PASS  " : "FAIL  ") + what);
            }

            GameObject boatObject = Root(scene, Boat);
            Line(boatObject != null, Boat + " in the scene");
            if (boatObject == null)
                return false;
            Transform boat = boatObject.transform;

            int copies = 0;
            foreach (GameObject r in scene.GetRootGameObjects())
                if (r.name == HelmObject || r.name == WorldObject)
                    copies++;
            Line(copies == 2, "one helm object and one world root");
            Line(Object.FindObjectsByType<SubmarineDrive>().Length == 1, "one submarine drive");
            Line(settings != null && settings.notchNames.Length == settings.NotchCount, "drive settings, a word for every notch");
            Line(feel.gearTick != null && feel.gearTurn != null && feel.endStop != null, "helm sounds");
            Line(helm.GetComponent<HullImpactFeel>().impactClip != null, "hull impact sound");

            var wheel = helm.GetComponent<HelmWheel>();
            int parts = 0;
            string hidden = "";
            foreach (string n in wheel.partNames)
            {
                if (n == "Helm_Wheel_Spinner")
                    continue;   // the jam wheel's knob; the new wheel has none
                var r = ModelPart.Find<MeshRenderer>(boat, n);
                if (Movable(r)) parts++;
                else hidden += " " + n;
            }
            Line(hidden == "", $"wheel: {parts} parts" + (hidden == "" ? "" : ", missing, hidden or static:" + hidden));
            Line(wheel.gripModel != null && wheel.gripTopMaterial != null && wheel.gripSideMaterial != null, "wheel grips");

            foreach (string n in new[] { SpeedArm, NoseArm })
                Line(Movable(ModelPart.Find<MeshRenderer>(boat, n)), "lever arm " + n);

            var readout = helm.GetComponent<HelmLeverReadout>();
            foreach (string n in new[] { readout.speedTextName, readout.depthTextName })
                Line(ModelPart.Find<TMP_Text>(boat, n) != null, "lever window " + n);

            foreach (HelmGauges.Gauge g in helm.GetComponent<HelmGauges>().gauges)
                foreach (string p in new[] { g.needle, g.centre, g.dial })
                {
                    Transform t = HelmGauges.FindPath(boat.GetComponentsInChildren<Transform>(), p);
                    if (t == null || p == g.needle && !Movable(t.GetComponent<MeshRenderer>()))
                        Line(false, $"gauge {g.label}: {p}");
                }
            Line(helm.GetComponent<HelmGauges>().gauges.Length == 4, "four helm gauges looked up");

            foreach (string n in helm.GetComponent<SonarCompass>().lampNames)
                Line(Movable(ModelPart.Find<MeshRenderer>(boat, n)), "compass lamp " + n);
            Line(ModelPart.Find(boat, feel.engineRoom) != null, "engine room " + feel.engineRoom);
            return ok;
        }

        // Drawn by itself: the performance pass switches merged parts' own renderers off, and those cannot move.
        static bool Movable(MeshRenderer r) =>
            r != null && r.enabled && r.gameObject.activeInHierarchy
            && (GameObjectUtility.GetStaticEditorFlags(r.gameObject) & StaticEditorFlags.BatchingStatic) == 0;
    }
}
