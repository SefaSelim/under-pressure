using System.Collections.Generic;
using System.Linq;
using System.Text;
using kcp2k;
using Mirror;
using UnderPressure.Multiplayer;
using UnderPressure.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Repeatable setup for the two-player FPS base: character import, arms-only mesh, Animator controller,
    /// Player prefab, network objects in the cabin scene and Steam settings. Each step can be run on its own
    /// from the menu (or the Unity CLI) and returns a short report.
    /// </summary>
    public static class UnderPressureSetup
    {
        const string Folder = "Assets/Characters/Sailor";
        const string ModelPath = Folder + "/Character_01.fbx";
        const string TexturePath = Folder + "/Character_01.png";
        const string MaterialPath = Folder + "/Sailor.mat";
        const string IdlePath = Folder + "/Animations/Sailor@Idle.fbx";
        const string WalkPath = Folder + "/Animations/Sailor@Walking.fbx";
        const string ArmsMeshPath = Folder + "/Sailor_Arms.asset";
        const string ControllerPath = Folder + "/Sailor.controller";
        const string PrefabPath = "Assets/Prefabs/Player.prefab";
        const string ScenePath = "Assets/Scenes/SampleScene.unity";
        const string SteamSettingsPath = "Assets/Resources/SteamSettings.asset";

        const float TargetHeight = 1.75f;
        const float WalkSpeed = 2.0f;
        const float InPlaceWalkPace = 1.35f;

        static readonly string[] ArmBones =
        {
            "LeftArm", "LeftForeArm", "LeftHand", "RightArm", "RightForeArm", "RightHand",
        };

        [MenuItem("Under Pressure/Setup/Run All")]
        public static string RunAll()
        {
            var sb = new StringBuilder();
            sb.AppendLine(ImportCharacter());
            sb.AppendLine(BakeArmsMesh());
            sb.AppendLine(BuildController());
            sb.AppendLine(BuildPlayerPrefab());
            sb.AppendLine(WireScene());
            Debug.Log("[Setup]\n" + sb);
            return sb.ToString();
        }

        // ------------------------------------------------------------------ 1. import

        [MenuItem("Under Pressure/Setup/1 Import Character")]
        public static string ImportCharacter()
        {
            var sb = new StringBuilder();

            var tex = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            tex.filterMode = FilterMode.Point;
            tex.mipmapEnabled = true;
            tex.textureCompression = TextureImporterCompression.Uncompressed;
            tex.SaveAndReimport();

            // The import stays at scale 1: changing globalScale after the avatar exists left the avatar's skeleton
            // at a mixed scale (bones 100x long, then hips sunk 0.6 m into the floor). The 1.75 m height is set on
            // the prefab's Body transform instead (BuildPlayerPrefab). The avatar is rebuilt from scratch here.
            var model = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
            model.globalScale = 1f;
            model.useFileScale = true;
            model.importAnimation = false;
            model.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            model.animationType = ModelImporterAnimationType.Generic;
            model.SaveAndReimport();
            model.animationType = ModelImporterAnimationType.Human;
            model.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            model.SaveAndReimport();

            float height = MeasureHeight();
            sb.AppendLine($"import height {height:F3} m -> body scale {BodyScale():F4}");

            // Material: URP Lit with the PSX texture, remapped onto the FBX's material slot.
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, MaterialPath);
            }
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Smoothness", 0.1f);
            EditorUtility.SetDirty(mat);
            foreach (Material embedded in AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Material>())
                model.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), embedded.name), mat);
            model.SaveAndReimport();

            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Avatar>().FirstOrDefault();
            sb.AppendLine($"avatar: {(avatar == null ? "MISSING" : $"valid={avatar.isValid} human={avatar.isHuman}")}");

            foreach (string clipPath in new[] { IdlePath, WalkPath })
                sb.AppendLine(ImportClip(clipPath, avatar));

            AssetDatabase.SaveAssets();
            return "[1 import]\n" + sb;
        }

        static float MeasureHeight()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                var smr = go.GetComponentInChildren<SkinnedMeshRenderer>();
                return smr != null ? smr.bounds.size.y : 0f;
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        /// <summary>The Body transform scale that makes the imported character 1.75 m tall.</summary>
        static float BodyScale()
        {
            float height = MeasureHeight();
            return height > 0.01f ? TargetHeight / height : 1f;
        }

        static string ImportClip(string path, Avatar avatar)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            // Each Mixamo clip uses an avatar of its own skeleton. Copying Character_01's avatar onto the X Bot
            // files mixed their units (X Bot in metres, Character_01's skeleton ~100x), so the root height curve
            // came out ~0 and the body sank 0.6 m into the floor.
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.sourceAvatar = null;
            importer.importAnimation = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;

            ModelImporterClipAnimation[] clips = importer.clipAnimations;
            if (clips == null || clips.Length == 0)
                clips = importer.defaultClipAnimations;
            foreach (ModelImporterClipAnimation c in clips)
            {
                c.loopTime = true;
                c.loopPose = true;
                c.lockRootRotation = true;
                c.keepOriginalOrientation = true;
                c.lockRootHeightY = true;
                c.keepOriginalPositionY = true;
                c.lockRootPositionXZ = true;
                c.keepOriginalPositionXZ = true;
            }
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
            AnimationClip clip = LoadClip(path);
            float rootY = 0f;
            if (clip != null)
                foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(clip))
                    if (binding.propertyName == "RootT.y")
                        rootY = AnimationUtility.GetEditorCurve(clip, binding).Evaluate(0f);
            return $"clip {System.IO.Path.GetFileName(path)}: {(clip == null ? "MISSING" : $"{clip.name} {clip.length:F2}s human={clip.humanMotion} rootY={rootY:F3} (about 1 expected)")}";
        }

        static AnimationClip LoadClip(string path) =>
            AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));

        // ------------------------------------------------------------------ 2. arms mesh

        [MenuItem("Under Pressure/Setup/2 Bake Arms Mesh")]
        public static string BakeArmsMesh()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var smr = prefab.GetComponentInChildren<SkinnedMeshRenderer>();
            Mesh source = smr.sharedMesh;

            var armIndices = new HashSet<int>();
            for (int i = 0; i < smr.bones.Length; i++)
            {
                string bone = smr.bones[i].name;
                int colon = bone.LastIndexOf(':');
                string shortName = colon >= 0 ? bone.Substring(colon + 1) : bone;
                if (ArmBones.Any(a => shortName.StartsWith(a)))
                    armIndices.Add(i);
            }

            BoneWeight[] weights = source.boneWeights;
            bool[] isArm = new bool[weights.Length];
            for (int v = 0; v < weights.Length; v++)
            {
                BoneWeight w = weights[v];
                float armWeight = 0f;
                if (armIndices.Contains(w.boneIndex0)) armWeight += w.weight0;
                if (armIndices.Contains(w.boneIndex1)) armWeight += w.weight1;
                if (armIndices.Contains(w.boneIndex2)) armWeight += w.weight2;
                if (armIndices.Contains(w.boneIndex3)) armWeight += w.weight3;
                isArm[v] = armWeight >= 0.5f;
            }

            Mesh arms = Object.Instantiate(source);
            arms.name = "Sailor_Arms";
            int kept = 0, total = 0;
            for (int s = 0; s < source.subMeshCount; s++)
            {
                int[] tris = source.GetTriangles(s);
                var keep = new List<int>();
                for (int t = 0; t < tris.Length; t += 3)
                {
                    total++;
                    int armCorners = (isArm[tris[t]] ? 1 : 0) + (isArm[tris[t + 1]] ? 1 : 0) + (isArm[tris[t + 2]] ? 1 : 0);
                    if (armCorners >= 2)
                    {
                        keep.Add(tris[t]); keep.Add(tris[t + 1]); keep.Add(tris[t + 2]);
                        kept++;
                    }
                }
                arms.SetTriangles(keep, s);
            }

            // Always a fresh asset: copying over the old one in place left the old (differently scaled) mesh on
            // the GPU, and the arms drew small at knee height. The prefab is rebuilt after this step.
            AssetDatabase.DeleteAsset(ArmsMeshPath);
            AssetDatabase.CreateAsset(arms, ArmsMeshPath);
            AssetDatabase.SaveAssets();
            return $"[2 arms] arm bones {armIndices.Count}, triangles kept {kept}/{total}";
        }

        // ------------------------------------------------------------------ 3. controller

        [MenuItem("Under Pressure/Setup/3 Build Animator Controller")]
        public static string BuildController()
        {
            AnimationClip idle = LoadClip(IdlePath);
            AnimationClip walk = LoadClip(WalkPath);
            if (idle == null || walk == null)
                return "[3 controller] FAIL: clips missing";

            AssetDatabase.DeleteAsset(ControllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

            AnimatorState state = controller.CreateBlendTreeInController("Locomotion", out BlendTree tree, 0);
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            // The walk clip plays at the rate that matches the walking speed (no foot sliding).
            // The Mixamo walk is in place (no root travel), so its stride speed is the usual Mixamo walk pace.
            float clipSpeed = walk.averageSpeed.magnitude;
            if (clipSpeed < 0.1f)
                clipSpeed = InPlaceWalkPace;
            float walkRate = WalkSpeed / clipSpeed;
            tree.AddChild(idle, 0f);
            tree.AddChild(walk, WalkSpeed);
            ChildMotion[] children = tree.children;
            children[1].timeScale = walkRate;
            tree.children = children;
            controller.layers[0].stateMachine.defaultState = state;
            AnimatorControllerLayer[] layers = controller.layers;
            layers[0].iKPass = true;   // PlayerLookIK
            controller.layers = layers;
            AssetDatabase.SaveAssets();
            return $"[3 controller] Idle@0, Walk@{WalkSpeed} (clip {clipSpeed:F2} m/s, rate {walkRate:F2})";
        }

        // ------------------------------------------------------------------ 4. player prefab

        [MenuItem("Under Pressure/Setup/4 Build Player Prefab")]
        public static string BuildPlayerPrefab()
        {
            var modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
            var armsMesh = AssetDatabase.LoadAssetAtPath<Mesh>(ArmsMeshPath);
            if (modelPrefab == null || controller == null || armsMesh == null)
                return "[4 prefab] FAIL: run steps 1-3 first";

            var root = new GameObject("Player");
            try
            {
                root.AddComponent<NetworkIdentity>();

                var cc = root.AddComponent<CharacterController>();
                cc.height = TargetHeight;
                cc.radius = 0.25f;
                cc.skinWidth = 0.02f;
                cc.stepOffset = 0.25f;
                cc.slopeLimit = 45f;
                cc.center = new Vector3(0f, TargetHeight * 0.5f + cc.skinWidth, 0f);

                var body = (GameObject)PrefabUtility.InstantiatePrefab(modelPrefab, root.transform);
                body.name = "Body";
                body.transform.localPosition = Vector3.zero;
                body.transform.localRotation = Quaternion.identity;
                body.transform.localScale = Vector3.one * BodyScale();
                var animator = body.GetComponent<Animator>();
                if (animator == null)
                    animator = body.AddComponent<Animator>();
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                var bodySmr = body.GetComponentInChildren<SkinnedMeshRenderer>();

                var armsGo = new GameObject("ArmsFP");
                armsGo.transform.SetParent(body.transform, false);
                var arms = armsGo.AddComponent<SkinnedMeshRenderer>();
                arms.sharedMesh = armsMesh;
                arms.bones = bodySmr.bones;
                arms.rootBone = bodySmr.rootBone;
                arms.sharedMaterials = bodySmr.sharedMaterials;
                arms.localBounds = bodySmr.localBounds;
                arms.updateWhenOffscreen = true;
                arms.enabled = false;

                // Eyes: a little in front of and above the head bone.
                Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
                float eyeY = head != null ? head.position.y - root.transform.position.y + 0.1f : 1.62f;
                var pivot = new GameObject("CameraPivot").transform;
                pivot.SetParent(root.transform, false);
                pivot.localPosition = new Vector3(0f, eyeY, 0.12f);

                var motor = root.AddComponent<PlayerMotor>();
                motor.cameraPivot = pivot;
                motor.walkSpeed = WalkSpeed;
                motor.syncDirection = SyncDirection.ClientToServer;
                motor.syncInterval = 0.05f;

                var lookIK = body.AddComponent<PlayerLookIK>();
                lookIK.motor = motor;

                var avatar = root.AddComponent<PlayerAvatar>();
                avatar.motor = motor;
                avatar.animator = animator;
                avatar.bodyRenderers = new Renderer[] { bodySmr };
                avatar.armsRenderer = arms;

                var nt = root.AddComponent<NetworkTransformReliable>();
                nt.target = root.transform;
                nt.syncDirection = SyncDirection.ClientToServer;
                nt.syncPosition = true;
                nt.syncRotation = true;
                nt.syncScale = false;

                System.IO.Directory.CreateDirectory("Assets/Prefabs");
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool ok);
                // The arms mesh asset was just recreated: reimport it and the prefab so the loaded prefab does not
                // keep pointing at the deleted in-memory mesh (spawned players had no arms mesh until a reimport).
                AssetDatabase.ImportAsset(ArmsMeshPath, ImportAssetOptions.ForceUpdate);
                AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceUpdate);
                var saved = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                var savedArms = saved != null ? saved.GetComponent<PlayerAvatar>().armsRenderer as SkinnedMeshRenderer : null;
                if (savedArms == null || savedArms.sharedMesh == null)
                    return "[4 prefab] FAIL: arms mesh reference missing after save";
                return $"[4 prefab] {(ok ? "saved" : "FAIL")} {PrefabPath}, eye {eyeY:F2} m, arms tris {armsMesh.triangles.Length / 3}";
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // ------------------------------------------------------------------ 5. scene

        [MenuItem("Under Pressure/Setup/5 Wire Scene")]
        public static string WireScene()
        {
            var sb = new StringBuilder();
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != ScenePath)
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // Steam settings asset.
            if (AssetDatabase.LoadAssetAtPath<SteamSettings>(SteamSettingsPath) == null)
            {
                System.IO.Directory.CreateDirectory("Assets/Resources");
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<SteamSettings>(), SteamSettingsPath);
                sb.AppendLine("created " + SteamSettingsPath);
            }

            GameObject net = GameObject.Find("Network") ?? new GameObject("Network");
            var kcp = net.GetComponent<KcpTransport>() ?? net.AddComponent<KcpTransport>();
            var manager = net.GetComponent<UPNetworkManager>() ?? net.AddComponent<UPNetworkManager>();
            manager.transport = kcp;
            manager.playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            manager.autoCreatePlayer = true;
            manager.maxConnections = 2;
            manager.offlineScene = string.Empty;
            manager.onlineScene = string.Empty;
            if (net.GetComponent<InviteOverlay>() == null)
                net.AddComponent<InviteOverlay>();
            sb.AppendLine($"Network: manager + KCP + InviteOverlay, player prefab {(manager.playerPrefab != null ? "set" : "MISSING")}");

            Spawn("Spawn_0_Sonar", new Vector3(-0.6f, 0f, -3.9f));
            Spawn("Spawn_1_Manual", new Vector3(0.7f, 0f, -2.4f));
            sb.AppendLine("spawns: Spawn_0_Sonar (-0.6, 0, -3.9), Spawn_1_Manual (0.7, 0, -2.4)");

            PlayerSettings.runInBackground = true;

            EditorUtility.SetDirty(net);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            return "[5 scene]\n" + sb;
        }

        static void Spawn(string name, Vector3 position)
        {
            GameObject go = GameObject.Find(name) ?? new GameObject(name);
            go.transform.SetPositionAndRotation(position, Quaternion.identity);
            if (go.GetComponent<NetworkStartPosition>() == null)
                go.AddComponent<NetworkStartPosition>();
        }
    }
}
