from pathlib import Path
p=Path(__file__).parent/'Stage/Assets/Scripts/Editor/UnderPressureSetup.cs'
s=p.read_text(encoding='utf-8-sig')
s=s.replace('const string MaterialPath', 'const string SurfacePath = Folder + "/Character_Surface.png";\n        const string MaterialPath')
s=s.replace('        const float InPlaceWalkPace = 1.35f;\n','')
s=s.replace('"LeftArm", "LeftForeArm", "LeftHand", "RightArm", "RightForeArm", "RightHand",','"LeftUpperArm", "LeftLowerArm", "LeftHand", "RightUpperArm", "RightLowerArm", "RightHand",')
i=s.index('            var tex = ');j=s.index('            AssetDatabase.SaveAssets();',i)
s=s[:i]+'''            ConfigureTexture(TexturePath, true);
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

'''+s[j:]
i=s.index('        static float MeasureHeight()')
s=s[:i]+'''        static void ConfigureTexture(string path, bool colorMap)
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

'''+s[i:]
a=s.index('                return smr != null ? smr.bounds.size.y : 0f;')
s=s[:a]+s[a:].replace('                return smr != null ? smr.bounds.size.y : 0f;','''                var baked = new Mesh();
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
                finally { Object.DestroyImmediate(baked); }''',1)
i=s.index('        static string ImportClip(');j=s.index('        static AnimationClip LoadClip',i)
s=s[:i]+'''        static string ImportClip(string path, string name, Avatar avatar)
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

'''+s[j:]
s=s.replace('if (ArmBones.Any(a => shortName.StartsWith(a)))','if (ArmBones.Contains(shortName))')
i=s.index('            // Always a fresh asset:');j=s.index('            return $"[2 arms]',i)
s=s[:i]+'''            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(ArmsMeshPath);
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
'''+s[j:]
i=s.index('            AssetDatabase.DeleteAsset(ControllerPath)');j=s.index('            AnimatorControllerLayer[] layers =',i)
s=s[:i]+'''            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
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
                new ChildMotion { motion=walk, threshold=WalkSpeed, timeScale=1f }
            };
            machine.defaultState = state;
            EditorUtility.SetDirty(tree);
'''+s[j:]
s=s.replace('return $"[3 controller] Idle@0, Walk@{WalkSpeed} (clip {clipSpeed:F2} m/s, rate {walkRate:F2})";','return $"[3 controller] Idle@0, Walking@{WalkSpeed} m/s at the authored cadence";')
s=s.replace('                armsGo.transform.SetParent(body.transform, false);','''                armsGo.transform.SetParent(bodySmr.transform, false);
                armsGo.transform.SetParent(body.transform, true);''')
s=s.replace('                // The arms mesh asset was just recreated: reimport it and the prefab so the loaded prefab does not\n                // keep pointing at the deleted in-memory mesh (spawned players had no arms mesh until a reimport).\n                AssetDatabase.ImportAsset(ArmsMeshPath, ImportAssetOptions.ForceUpdate);\n','')
s=s.replace('                animator.runtimeAnimatorController = controller;','''                animator.runtimeAnimatorController = controller;
                var toes = animator.GetBoneTransform(HumanBodyBones.LeftToes);
                var foot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
                if (toes && foot && Vector3.Dot(toes.position-foot.position, root.transform.forward) < 0f)
                    body.transform.localRotation = Quaternion.Euler(0f,180f,0f);''')
p.write_text(s,encoding='utf8')
