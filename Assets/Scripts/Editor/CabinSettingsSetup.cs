using UnderPressure.Settings;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Menu Under Pressure/Setup/Cabin Settings Wheels (MAIN_GDD: Ayarlar): builds scene root <c>Cabin_Settings</c>
    /// with the exit handwheel (turns the aft hatch's own wheel) and three smaller copies of that wheel around it on
    /// the hatch door, for effects, music and speech volume. Re-running keeps objects that already exist (and
    /// where the user moved them), only fills in what is missing and refreshes the sound links. Saves the scene.
    /// </summary>
    public static class CabinSettingsSetup
    {
        const string RootName = "Cabin_Settings";
        const string HatchWheel = "Aft_Hatch_Handwheel_Pivot";
        const string HatchShaft = "Aft_Hatch_Wheel_Shaft";
        const string SoundDir = "Assets/Audio/Submarine/";
        const float SmallScale = 0.55f;
        const float WallZ = -4.15f;           // fallback door face if the ray finds nothing
        const float StandOff = 0.045f;        // wheel centre in front of the wall

        // Around the hatch's own wheel, on the door, 120 degrees apart and clear of the diagonal latch rods
        // (user, 2026-11-29). Angles in the door plane from world +X toward +Y.
        static readonly (string name, AudioChannel ch, string label, float angle)[] Wheels =
        {
            ("Volume_Wheel_Sfx", AudioChannel.Sfx, "EFEKT SESİ", 135f),
            ("Volume_Wheel_Music", AudioChannel.Music, "MÜZİK SESİ", 15f),
            ("Volume_Wheel_Voice", AudioChannel.Voice, "KONUŞMA SESİ", 255f),
        };
        const float RingRadius = 0.43f;       // hatch wheel rim 0.26 + small wheel 0.14 + a gap

        /// <summary>Surface depth (z) of the door at a point, by a ray from the cabin side; null if nothing is hit.</summary>
        static float? DoorZ(Vector2 xy, Transform exclude1, Transform exclude2)
        {
            var temp = new System.Collections.Generic.List<MeshCollider>();
            foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (mf.sharedMesh == null || mf.GetComponent<Collider>() != null) continue;
                if (mf.transform.IsChildOf(exclude1) || (exclude2 != null && mf.transform.IsChildOf(exclude2))) continue;
                if ((mf.transform.position - new Vector3(0f, 1.1f, -4.2f)).sqrMagnitude > 4f) continue;
                var mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                temp.Add(mc);
            }
            Physics.SyncTransforms();
            float? z = null;
            if (Physics.Raycast(new Vector3(xy.x, xy.y, -3.6f), Vector3.back, out RaycastHit h, 1.5f))
                z = h.point.z;
            foreach (MeshCollider mc in temp) Object.DestroyImmediate(mc);
            return z;
        }

        [MenuItem("Under Pressure/Setup/Cabin Settings Wheels")]
        public static string RunAll() => Run(false);

        /// <summary><paramref name="rebuildWheels"/>: delete and remake the three volume wheels at the default spots.</summary>
        public static string Run(bool rebuildWheels)
        {
            var sb = new System.Text.StringBuilder();
            GameObject pivot = GameObject.Find(HatchWheel);
            if (pivot == null)
                return "hatch wheel not found: " + HatchWheel;
            GameObject shaft = GameObject.Find(HatchShaft);
            var turn = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundDir + "SFX_Handwheel_Turn.wav");
            var tick = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundDir + "SFX_Handwheel_Tick.wav");
            var stop = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundDir + "SFX_Handwheel_Stop.wav");

            GameObject root = GameObject.Find(RootName);
            if (root == null)
            {
                root = new GameObject(RootName);
                sb.AppendLine("+ " + RootName);
            }

            // Exit: a holder at the hatch wheel (aim box and logic); it turns the hatch's own wheel model.
            Transform exitT = root.transform.Find("Exit_Handwheel");
            if (exitT == null)
            {
                exitT = new GameObject("Exit_Handwheel").transform;
                exitT.SetParent(root.transform, false);
                exitT.SetPositionAndRotation(pivot.transform.position, pivot.transform.rotation);
                sb.AppendLine("+ Exit_Handwheel");
            }
            var exit = exitT.GetComponent<ExitHandwheel>() ?? exitT.gameObject.AddComponent<ExitHandwheel>();
            exit.wheelName = HatchWheel;
            exit.turnLoop = turn; exit.tickClip = tick; exit.stopClip = stop;
            EditorUtility.SetDirty(exit);

            // Volume wheels: smaller copies of the hatch wheel (with a short shaft into the wall).
            if (rebuildWheels)
                foreach (var w in Wheels)
                {
                    Transform old = root.transform.Find(w.name);
                    if (old != null) Object.DestroyImmediate(old.gameObject);
                    Transform oldShaft = root.transform.Find(w.name + "_Shaft");
                    if (oldShaft != null) Object.DestroyImmediate(oldShaft.gameObject);
                }
            foreach (var w in Wheels)
            {
                Transform t = root.transform.Find(w.name);
                if (t == null)
                {
                    GameObject copy = Object.Instantiate(pivot);
                    copy.name = w.name;
                    t = copy.transform;
                    t.SetParent(root.transform, true);
                    t.rotation = pivot.transform.rotation;
                    t.localScale = Vector3.one * SmallScale;
                    Vector3 hc = pivot.transform.position;
                    float rad = w.angle * Mathf.Deg2Rad;
                    var xy = new Vector2(hc.x + Mathf.Cos(rad) * RingRadius, hc.y + Mathf.Sin(rad) * RingRadius);
                    float z = DoorZ(xy, root.transform, pivot.transform) ?? WallZ;
                    t.position = new Vector3(xy.x, xy.y, z + StandOff);
                    sb.AppendLine($"  {w.name} at ({xy.x:F2}, {xy.y:F2}), door z {z:F3}");
                    if (shaft != null)
                    {
                        GameObject s = Object.Instantiate(shaft);
                        s.name = w.name + "_Shaft";
                        s.transform.SetParent(root.transform, true);
                        s.transform.rotation = shaft.transform.rotation;
                        s.transform.localScale = shaft.transform.lossyScale * SmallScale;
                        // Same place behind the wheel, scaled; then pushed to reach the wall.
                        Vector3 rel = shaft.transform.position - pivot.transform.position;
                        s.transform.position = t.position + rel * SmallScale;
                    }
                    sb.AppendLine("+ " + w.name);
                }
                var v = t.GetComponent<VolumeHandwheel>() ?? t.gameObject.AddComponent<VolumeHandwheel>();
                v.wheelName = "";
                v.channel = w.ch;
                v.label = w.label;
                v.turnLoop = turn; v.tickClip = tick; v.stopClip = stop;
                EditorUtility.SetDirty(v);
            }

            EditorSceneManager.MarkSceneDirty(root.scene);
            EditorSceneManager.SaveScene(root.scene);
            sb.AppendLine("scene saved");
            Debug.Log("[CabinSettingsSetup]\n" + sb);
            return sb.ToString();
        }
    }
}
