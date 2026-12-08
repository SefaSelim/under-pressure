using System.Collections.Generic;
using System.Text;
using kcp2k;
using Mirror;
using UnderPressure.Multiplayer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure/Setup/Lobby Network (MAIN_GDD › Steam sürümü › Lobi ve bağlantı): makes the network prefab
    /// (<c>UPNetworkManager</c> + KCP, 4 players, players made on request after the lobby), puts one copy in the main
    /// menu (where the lobby runs) and one in <c>SubmarineV2_Test</c> (only used when that scene is played directly in the
    /// Editor), places four <see cref="NetworkStartPosition"/>s in the new submarine's bunk room, and sets the build
    /// scenes to MainMenu + SubmarineV2_Test (the frozen jam scene stays in the list, disabled).
    /// Safe to run again: existing objects are updated, not duplicated. Prints every position and a PASS/FAIL per spawn.
    /// </summary>
    public static class LobbyNetworkSetup
    {
        public const string PrefabPath = "Assets/Prefabs/Network/UPNetwork.prefab";
        const string PlayerPrefabPath = "Assets/Prefabs/Player.prefab";
        public const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
        public const string GameScenePath = "Assets/Scenes/SubmarineV2_Test.unity";
        const string JamScenePath = "Assets/Scenes/SampleScene.unity";
        const string BunkRoomName = "PF_SubV2_Room03_Yatakhane";
        const string SpawnRootName = "Spawns";

        // Player capsule (AGENTS.md: 1.75 m × 0.5 m) and the four spawn offsets around the bunk room's floor centre:
        // two rows across the walkway, 1.2 m apart along the boat and 1.0 m across.
        const float CapsuleHeight = 1.75f, CapsuleRadius = 0.25f;
        static readonly Vector2[] Offsets = { new Vector2(-0.5f, -0.6f), new Vector2(0.5f, -0.6f), new Vector2(-0.5f, 0.6f), new Vector2(0.5f, 0.6f) };

        [MenuItem("Under Pressure/Setup/Lobby Network")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            var log = new StringBuilder("[LobbyNetworkSetup]\n");
            GameObject prefab = BuildPrefab(log);
            if (prefab == null)
            {
                Debug.LogError(log.Append("FAIL: network prefab not made").ToString());
                return;
            }
            string back = SceneManager.GetActiveScene().path;
            PlaceInScene(MenuScenePath, prefab, false, log);
            PlaceInScene(GameScenePath, prefab, true, log);
            SetBuildScenes(log);
            if (!string.IsNullOrEmpty(back) && System.IO.File.Exists(back))
                EditorSceneManager.OpenScene(back, OpenSceneMode.Single);
            Debug.Log(log.ToString());
        }

        static GameObject BuildPrefab(StringBuilder log)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs/Network"))
                AssetDatabase.CreateFolder("Assets/Prefabs", "Network");
            GameObject player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            if (player == null)
            {
                log.AppendLine("FAIL: " + PlayerPrefabPath + " missing");
                return null;
            }

            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            GameObject go = existing != null ? PrefabUtility.LoadPrefabContents(PrefabPath) : new GameObject("Network");
            go.name = "Network";
            var kcp = go.GetComponent<KcpTransport>() ?? go.AddComponent<KcpTransport>();
            var manager = go.GetComponent<UPNetworkManager>() ?? go.AddComponent<UPNetworkManager>();
            manager.transport = kcp;
            manager.playerPrefab = player;
            manager.autoCreatePlayer = false;   // bodies are made after the lobby, on request (RequestSpawnMessage)
            manager.maxConnections = 4;
            manager.dontDestroyOnLoad = true;
            manager.offlineScene = string.Empty;
            manager.onlineScene = string.Empty;

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            if (existing != null) PrefabUtility.UnloadPrefabContents(go);
            else Object.DestroyImmediate(go);
            log.AppendLine($"prefab {PrefabPath}: UPNetworkManager (max 4, autoCreatePlayer off, player {player.name}) + KcpTransport");
            return saved;
        }

        static void PlaceInScene(string path, GameObject prefab, bool spawns, StringBuilder log)
        {
            if (!System.IO.File.Exists(path))
            {
                log.AppendLine("FAIL: scene missing " + path);
                return;
            }
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            bool has = false;
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.GetComponentInChildren<UPNetworkManager>(true) != null) { has = true; break; }
            if (!has)
            {
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                inst.name = "Network";
                log.AppendLine($"{scene.name}: + Network (prefab instance)");
            }
            else log.AppendLine($"{scene.name}: Network already there");

            if (spawns) PlaceSpawns(scene, log);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        static void PlaceSpawns(Scene scene, StringBuilder log)
        {
            Transform room = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == BunkRoomName) { room = t; break; }
                if (room != null) break;
            }
            if (room == null)
            {
                log.AppendLine("FAIL: " + BunkRoomName + " not found: spawns NOT placed");
                return;
            }

            Bounds b = RoomBounds(room);
            var centre = new Vector3(b.center.x, b.min.y, b.center.z);
            GameObject rootGo = GameObject.Find(SpawnRootName);
            if (rootGo == null || rootGo.scene != scene)
            {
                rootGo = new GameObject(SpawnRootName);
                SceneManager.MoveGameObjectToScene(rootGo, scene);
            }
            Physics.SyncTransforms();
            for (int i = 0; i < Offsets.Length; i++)
            {
                string name = "Spawn_" + i;
                Transform t = rootGo.transform.Find(name);
                if (t == null)
                {
                    t = new GameObject(name).transform;
                    t.SetParent(rootGo.transform, false);
                }
                Vector3 p = centre + new Vector3(Offsets[i].x, 0f, Offsets[i].y);
                // the floor under the spot: a ray from above the knees down
                if (Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 3f, ~0, QueryTriggerInteraction.Ignore))
                    p.y = hit.point.y;
                t.position = p;
                // face along the boat, toward the bow side of the room's centre line
                t.rotation = Quaternion.LookRotation(Offsets[i].y < 0 ? Vector3.forward : Vector3.back, Vector3.up);
                if (t.GetComponent<NetworkStartPosition>() == null)
                    t.gameObject.AddComponent<NetworkStartPosition>();

                Vector3 a = p + Vector3.up * (CapsuleRadius + 0.05f);
                Vector3 c = p + Vector3.up * (CapsuleHeight - CapsuleRadius);
                bool blocked = Physics.CheckCapsule(a, c, CapsuleRadius, ~0, QueryTriggerInteraction.Ignore);
                log.AppendLine($"{name} at ({p.x:0.00}, {p.y:0.00}, {p.z:0.00}) floor {(hit.collider != null ? hit.collider.name : "NONE")}: " +
                               (blocked || hit.collider == null ? "FAIL (blocked or no floor)" : "PASS"));
            }
        }

        static Bounds RoomBounds(Transform room)
        {
            var rs = room.GetComponentsInChildren<Renderer>(true);
            if (rs.Length == 0) return new Bounds(room.position, Vector3.one);
            Bounds b = rs[0].bounds;
            foreach (Renderer r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        static void SetBuildScenes(StringBuilder log)
        {
            var list = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(MenuScenePath, true),
                new EditorBuildSettingsScene(GameScenePath, true),
            };
            bool jam = false;
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
            {
                if (s.path == MenuScenePath || s.path == GameScenePath) continue;
                if (s.path == JamScenePath) { jam = true; list.Add(new EditorBuildSettingsScene(JamScenePath, false)); continue; }
                list.Add(s);
            }
            if (!jam && System.IO.File.Exists(JamScenePath)) list.Add(new EditorBuildSettingsScene(JamScenePath, false));
            EditorBuildSettings.scenes = list.ToArray();
            log.AppendLine("build scenes: 0 MainMenu, 1 SubmarineV2_Test, SampleScene disabled");
        }
    }
}
