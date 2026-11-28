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
        const string Folder = "Assets/Characters/Submariner";   // Codex's submariner (was Sailor)
        const string ModelPath = Folder + "/Character_01.fbx";
        const string TexturePath = Folder + "/Character_01.png";
        const string SurfacePath = Folder + "/Character_Surface.png";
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
        const float RunSpeed = 4.0f;   // Sprint (Shift); the walk clip plays RunSpeed/WalkSpeed times faster
        const string ViewArmsPath = Folder + "/Submariner_ViewArms.fbx";   // first-person arms, origin at the eye

        static readonly string[] ArmBones =
        {
            "LeftUpperArm", "LeftLowerArm", "LeftHand", "RightUpperArm", "RightLowerArm", "RightHand",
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

            ConfigureTexture(TexturePath, true);
            ConfigureTexture(SurfacePath, false);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, MaterialPath);
            }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            material.SetColor("_BaseColor", Color.white);
            material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(SurfacePath));
            material.SetFloat("_Metallic", 1f);
            material.SetFloat("_Smoothness", 1f);
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
            EditorUtility.SetDirty(material);

            var model = (ModelImporter)AssetImporter.GetAtPath(ModelPath);
            model.globalScale = 1f;
            model.useFileScale = true;
            model.importAnimation = false;
            model.optimizeGameObjects = false;
            model.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            model.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            model.animationType = ModelImporterAnimationType.Generic;
            model.sourceAvatar = null;
            model.SaveAndReimport();

            var source = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var renderers = source.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (renderers.Length != 1 || renderers[0].sharedMesh.subMeshCount != 1)
                throw new System.InvalidOperationException("Expected one skinned sailor mesh using one atlas.");
            var embeddedMaterials = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Material>().ToArray();
            foreach (var embedded in embeddedMaterials)
                model.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), embedded.name), material);
            var pose = ModelPose(source);
            model.animationType = ModelImporterAnimationType.Human;
            model.humanDescription = pose;
            model.SaveAndReimport();

            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(ModelPath).OfType<Avatar>().FirstOrDefault();
            if (!avatar || !avatar.isValid || !avatar.isHuman)
                throw new System.InvalidOperationException("The sailor Humanoid Avatar did not import.");
            sb.AppendLine($"model {MeasureHeight():F3} m, body scale {BodyScale():F4}, {pose.human.Length} mapped bones");
            sb.AppendLine(ImportClip(IdlePath, "Idle", avatar));
            sb.AppendLine(ImportClip(WalkPath, "Walking", avatar));

            AssetDatabase.SaveAssets();
            return "[1 import]\n" + sb;
        }

        static void ConfigureTexture(string path, bool colorMap)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = colorMap;
            importer.alphaSource = colorMap ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        // The artwork is skinned in a relaxed A-pose; Unity expects a T reference when translating
        // authored joint curves into Humanoid muscles. Only the temporary bind-pose copy is straightened.
        static HumanDescription ModelPose(GameObject source)
        {
            var copy = (GameObject)PrefabUtility.InstantiatePrefab(source);
            try
            {
                var nodes = copy.GetComponentsInChildren<Transform>(true);
                var transforms = nodes.ToDictionary(t => t.name);
                Vector3 right = (transforms["RightUpperArm"].position - transforms["LeftUpperArm"].position).normalized;
                foreach (string side in new[] { "Left", "Right" })
                {
                    Vector3 outward = side == "Right" ? right : -right;
                    Transform arm = transforms[side + "UpperArm"];
                    Transform elbow = transforms[side + "LowerArm"];
                    Transform hand = transforms[side + "Hand"];
                    arm.rotation = Quaternion.FromToRotation(elbow.position - arm.position, outward) * arm.rotation;
                    elbow.rotation = Quaternion.FromToRotation(hand.position - elbow.position, outward) * elbow.rotation;
                }
                var human = new List<HumanBone>();
                for (int i = 0; i < (int)HumanBodyBones.LastBone; i++)
                {
                    string bone = ((HumanBodyBones)i).ToString();
                    if (transforms.ContainsKey(bone))
                        human.Add(new HumanBone { boneName = bone, humanName = HumanTrait.BoneName[i],
                            limit = new HumanLimit { useDefaultValues = true } });
                }
                return new HumanDescription {
                    human = human.ToArray(),
                    skeleton = nodes.Select(t => new SkeletonBone { name=t.name, position=t.localPosition,
                        rotation=t.localRotation, scale=t.localScale }).ToArray(),
                    upperArmTwist=.5f, lowerArmTwist=.5f, upperLegTwist=.5f, lowerLegTwist=.5f,
                    armStretch=.05f, legStretch=.05f
                };
            }
            finally { Object.DestroyImmediate(copy); }
        }

        static float MeasureHeight()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                var smr = go.GetComponentInChildren<SkinnedMeshRenderer>();
                var baked = new Mesh();
                try
                {
                    smr.BakeMesh(baked);
                    var vertices = baked.vertices;
                    float min = float.PositiveInfinity, max = float.NegativeInfinity;
                    foreach (Vector3 vertex in vertices)
                    {
                        float y = smr.transform.TransformPoint(vertex).y;
                        min = Mathf.Min(min,y);
                        max = Mathf.Max(max,y);
                    }
                    return max - min;
                }
                finally { Object.DestroyImmediate(baked); }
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

        static string ImportClip(string path, string name, Avatar avatar)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
            importer.sourceAvatar = avatar;
            importer.importAnimation = true;
            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.animationCompression = ModelImporterAnimationCompression.Off;
            importer.clipAnimations = System.Array.Empty<ModelImporterClipAnimation>();
            importer.SaveAndReimport();
            var takes = importer.defaultClipAnimations;
            if (takes.Length != 1)
                throw new System.InvalidOperationException($"{path} contains {takes.Length} takes; expected one.");
            var take = takes[0];
            take.name = name;
            take.loopTime = true;
            take.loopPose = true;
            take.lockRootRotation = take.keepOriginalOrientation = true;
            take.lockRootHeightY = take.keepOriginalPositionY = true;
            take.lockRootPositionXZ = take.keepOriginalPositionXZ = true;
            importer.clipAnimations = new[] {take};
            importer.SaveAndReimport();
            var clip = LoadClip(path);
            if (!clip || !clip.humanMotion || clip.name != name || clip.length <= 0)
                throw new System.InvalidOperationException($"Invalid Humanoid take {name} in {path}");
            return $"{name}: {clip.length:F3}s, frames {take.firstFrame}–{take.lastFrame}";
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
                if (ArmBones.Contains(shortName))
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

            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(ArmsMeshPath);
            if (existing)
            {
                EditorUtility.CopySerialized(arms, existing);
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(arms);
            }
            else
                AssetDatabase.CreateAsset(arms, ArmsMeshPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(ArmsMeshPath, ImportAssetOptions.ForceUpdate);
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

            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (!controller)
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            if (!controller.parameters.Any(p => p.name == "Speed"))
                controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            var machine = controller.layers[0].stateMachine;
            var state = machine.states.Select(child => child.state).FirstOrDefault(child => child.name == "Locomotion");
            if (!state)
                state = controller.CreateBlendTreeInController("Locomotion", out _, 0);
            var tree = state.motion as BlendTree;
            if (!tree)
                throw new System.InvalidOperationException("Locomotion must contain a blend tree.");
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            tree.children = new[] {
                new ChildMotion { motion=idle, threshold=0f, timeScale=1f },
                new ChildMotion { motion=walk, threshold=WalkSpeed, timeScale=1f },
                new ChildMotion { motion=walk, threshold=RunSpeed, timeScale=RunSpeed / WalkSpeed }
            };
            machine.defaultState = state;
            EditorUtility.SetDirty(tree);
            AnimatorControllerLayer[] layers = controller.layers;
            layers[0].iKPass = true;   // PlayerLookIK
            controller.layers = layers;
            AssetDatabase.SaveAssets();
            return $"[3 controller] Idle@0, Walking@{WalkSpeed} m/s at the authored cadence, run@{RunSpeed} m/s (walk x{RunSpeed / WalkSpeed:F1})";
        }

        // ------------------------------------------------------------------ 4. player prefab

        [MenuItem("Under Pressure/Setup/4 Build Player Prefab")]
        public static string BuildPlayerPrefab()
        {
            var modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
            var viewArmsModel = AssetDatabase.LoadAssetAtPath<GameObject>(ViewArmsPath);
            var bodyMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (modelPrefab == null || controller == null || viewArmsModel == null || bodyMaterial == null)
                return "[4 prefab] FAIL: run steps 1-3 first and build Submariner_ViewArms.fbx (Source~/build_view_arms.py)";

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
                var toes = animator.GetBoneTransform(HumanBodyBones.LeftToes);
                var foot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
                if (toes && foot && Vector3.Dot(toes.position-foot.position, root.transform.forward) < 0f)
                    body.transform.localRotation = Quaternion.Euler(0f,180f,0f);
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                var bodySmr = body.GetComponentInChildren<SkinnedMeshRenderer>();

                // Eyes: a little in front of and above the head bone.
                Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
                float eyeY = head != null ? head.position.y - root.transform.position.y + 0.1f : 1.62f;
                var pivot = new GameObject("CameraPivot").transform;
                pivot.SetParent(root.transform, false);
                pivot.localPosition = new Vector3(0f, eyeY, 0.12f);

                var motor = root.AddComponent<PlayerMotor>();
                motor.cameraPivot = pivot;
                motor.walkSpeed = WalkSpeed;
                motor.runSpeed = RunSpeed;

                // First-person arms: a separate model (cut from the character in Blender, origin at the eye)
                // under the camera pivot, so they stay on screen and follow the view; ViewArmsSway adds the bob.
                var viewArms = new GameObject("ViewArms");
                viewArms.transform.SetParent(pivot, false);
                var armsModel = (GameObject)PrefabUtility.InstantiatePrefab(viewArmsModel, viewArms.transform);
                armsModel.name = "Submariner_ViewArms";
                armsModel.transform.localPosition = Vector3.zero;
                // Exported with the axis conversion baked into the mesh (bake_space_transform): +Z forward, +Y up.
                armsModel.transform.localRotation = Quaternion.identity;
                armsModel.transform.localScale = Vector3.one;
                var arms = armsModel.GetComponentInChildren<MeshRenderer>();
                arms.sharedMaterial = bodyMaterial;
                arms.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                arms.receiveShadows = true;
                arms.enabled = false;   // PlayerAvatar turns it on for the local player only
                var sway = viewArms.AddComponent<ViewArmsSway>();
                sway.motor = motor;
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
                AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceUpdate);
                var saved = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                var savedArms = saved != null ? saved.GetComponent<PlayerAvatar>().armsRenderer : null;
                var savedFilter = savedArms != null ? savedArms.GetComponent<MeshFilter>() : null;
                if (savedFilter == null || savedFilter.sharedMesh == null)
                    return "[4 prefab] FAIL: view arms mesh reference missing after save";
                return $"[4 prefab] {(ok ? "saved" : "FAIL")} {PrefabPath}, eye {eyeY:F2} m, view arms tris {savedFilter.sharedMesh.triangles.Length / 3}, walk {WalkSpeed} / run {RunSpeed} m/s";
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
