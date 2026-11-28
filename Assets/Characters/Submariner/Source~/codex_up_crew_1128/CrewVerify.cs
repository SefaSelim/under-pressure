using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnderPressure.Player;
using UnderPressure.Multiplayer;
using UnderPressure.EditorTools;
using Mirror;
using Object=UnityEngine.Object;

public static class CrewVerify
{
    static readonly StringBuilder log=new StringBuilder();
    static readonly string outDir=Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
    const string character="Assets/Characters/Sailor/";
    const string prefabPath="Assets/Prefabs/Player.prefab";
    static void Assert(bool condition,string detail)
    {
        if(!condition) throw new InvalidDataException(detail);
        log.AppendLine("PASS "+detail);
    }
    public static void Run()
    {
        GameObject instance=null;
        try {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            string[] paths={prefabPath,character+"Sailor.controller",character+"Sailor_Arms.asset"};
            var before=paths.Select(AssetDatabase.AssetPathToGUID).ToArray();
            log.AppendLine(UnderPressureSetup.ImportCharacter());
            log.AppendLine(UnderPressureSetup.BakeArmsMesh());
            log.AppendLine(UnderPressureSetup.BuildController());
            log.AppendLine(UnderPressureSetup.BuildPlayerPrefab());
            Assert(before.SequenceEqual(paths.Select(AssetDatabase.AssetPathToGUID)), "Player, controller and arms asset GUIDs retained.");
            var player=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            // Read the saved network reference without opening or writing the gameplay scene.
            string scene=File.ReadAllText("Assets/Scenes/SampleScene.unity");
            Assert(scene.Contains("playerPrefab: {fileID: "+GetFileId(player)+", guid: "+before[0]),"Saved network manager references this prefab instance.");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            instance=(GameObject)PrefabUtility.InstantiatePrefab(player);
            var vis=instance.GetComponent<PlayerAvatar>();
            var controller=instance.GetComponent<CharacterController>();
            var motor=instance.GetComponent<PlayerMotor>();
            Assert(vis && controller && motor && instance.GetComponent<NetworkIdentity>() && instance.GetComponent<NetworkTransformReliable>() && vis.GetComponentInChildren<PlayerLookIK>(), "Existing network, movement, first-person avatar and Humanoid IK components present.");
            Assert(Mathf.Abs(controller.height-1.75f)<.002f && Mathf.Abs(motor.walkSpeed-2f)<.001f,"Existing 1.75 m capsule and 2 m/s walking preserved.");
            Animator anim=vis.animator;
            Assert(anim && anim.avatar && anim.avatar.isValid && anim.isHuman && !anim.applyRootMotion, "Humanoid avatar valid. In-place locomotion.");
            var body=(SkinnedMeshRenderer)vis.bodyRenderers.Single();
            var arms=(SkinnedMeshRenderer)vis.armsRenderer;
            Assert(body && arms && arms.sharedMesh && body.rootBone==arms.rootBone && body.bones.SequenceEqual(arms.bones), "Body and first-person arms share all live bone transforms.");
            Assert(body.sharedMesh.bindposes.SequenceEqual(arms.sharedMesh.bindposes) &&
                 body.sharedMesh.triangles.Length>arms.sharedMesh.triangles.Length && arms.sharedMesh.triangles.Length>0,
                 "Arm subset uses source bind poses and contains "+arms.sharedMesh.triangles.Length/3+" of "+body.sharedMesh.triangles.Length/3+" triangles.");
            var bodyWorld=body.localToWorldMatrix;
            var armsWorld=arms.localToWorldMatrix;
            float matrixError=0f;
            for(int i=0;i<16;i++)matrixError=Mathf.Max(matrixError,Mathf.Abs(bodyWorld[i]-armsWorld[i]));
            Assert(matrixError<.002f,"Body and first-person mesh bind spaces agree, max difference "+matrixError.ToString("F5"));
            var mat=body.sharedMaterial;
            Assert(body.sharedMaterials.Length==1 && mat && arms.sharedMaterial==mat &&
                mat.shader.name=="Universal Render Pipeline/Lit" && mat.GetTexture("_BaseMap") && mat.GetTexture("_MetallicGlossMap") && mat.IsKeywordEnabled("_METALLICSPECGLOSSMAP"),"Both renderers resolve the URP atlas and packed metallic/smoothness mask.");
            var maskImporter=(TextureImporter)AssetImporter.GetAtPath(character+"Character_Surface.png");
            Assert(!maskImporter.sRGBTexture && maskImporter.alphaSource==TextureImporterAlphaSource.FromInput,"Surface mask is linear and retains smoothness alpha.");
            foreach(var bone in new[] {HumanBodyBones.Hips,HumanBodyBones.Spine,HumanBodyBones.Chest,HumanBodyBones.UpperChest,HumanBodyBones.Neck,HumanBodyBones.Head,HumanBodyBones.LeftUpperArm,HumanBodyBones.RightUpperArm,HumanBodyBones.LeftLowerArm,HumanBodyBones.RightLowerArm,HumanBodyBones.LeftHand,HumanBodyBones.RightHand,HumanBodyBones.LeftUpperLeg,HumanBodyBones.RightUpperLeg,HumanBodyBones.LeftLowerLeg,HumanBodyBones.RightLowerLeg,HumanBodyBones.LeftFoot,HumanBodyBones.RightFoot,HumanBodyBones.LeftToes,HumanBodyBones.RightToes})
                if(!anim.GetBoneTransform(bone)) throw new InvalidDataException("Unmapped bone "+bone);
            Assert(anim.GetBoneTransform(HumanBodyBones.LeftToes).position.z>anim.GetBoneTransform(HumanBodyBones.LeftFoot).position.z+.035f,"Toes face Unity +Z.");
            var ctrl=(AnimatorController)anim.runtimeAnimatorController;
            var tree=(BlendTree)ctrl.layers[0].stateMachine.defaultState.motion;
            Assert(tree.blendParameter=="Speed" && tree.children.Length==2 && ctrl.layers[0].iKPass,"Existing Speed blend and look IK layer connected.");
            var clips=tree.children.Select(c=>c.motion as AnimationClip).ToArray();
            Assert(clips[0].name=="Idle" && clips[1].name=="Walking" && tree.children[1].timeScale==1f && tree.children[1].threshold==2f,
                "Idle and Walking drive 0 and 2 m/s with authored cadence.");
            foreach(var c in clips) {
                var imp=(ModelImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(c));
                Assert(c.isLooping && c.humanMotion && c.length>.25f && imp.sourceAvatar==anim.avatar, c.name+" loops, reuses the model avatar and lasts "+c.length.ToString("F3")+" seconds.");
            }
            instance.GetComponentInChildren<PlayerLookIK>().enabled=false;
            instance.GetComponent<PlayerAvatar>().enabled=false;
            var graph=PlayableGraph.Create("CrewPoseSampling");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            try {
                var pose=AnimatorControllerPlayable.Create(graph,ctrl);
                var output=AnimationPlayableOutput.Create(graph,"Sailor",anim);output.SetSourcePlayable(pose);graph.Play();
                for(int k=0;k<2;k++) Sample(graph,pose,anim,body,k,clips[k].length);
                Capture(graph,pose,instance,anim,body);
            } finally { graph.Destroy(); }
            log.AppendLine("RESULT PASS");
        } catch(Exception e){log.AppendLine("RESULT FAIL "+e);throw;}
        finally {
            if(instance)Object.DestroyImmediate(instance);
            File.WriteAllText(Path.Combine(outDir,"report.txt"),log.ToString());
            Debug.Log(log.ToString());
        }
    }
    static long GetFileId(Object o){
        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o,out string guid,out long id);return id;
    }
    static void At(PlayableGraph graph,AnimatorControllerPlayable pose,int which,float norm){
        pose.SetFloat("Speed",which==0?0f:2f);
        pose.Play("Base Layer.Locomotion",0,norm);graph.Evaluate(0f);
    }
    static void Sample(PlayableGraph graph,AnimatorControllerPlayable pose,Animator anim,SkinnedMeshRenderer body,int k,float duration)
    {
        string name=k==0?"Idle":"Walking";
        var bp=new[]{HumanBodyBones.Hips,HumanBodyBones.Head,HumanBodyBones.LeftFoot,HumanBodyBones.RightFoot,HumanBodyBones.LeftHand,HumanBodyBones.RightHand,HumanBodyBones.Chest};
        var bones=bp.Select(anim.GetBoneTransform).ToArray();
        var points=new Vector3[33,bones.Length];
        var rotations=new Quaternion[33,bones.Length];
        float lowY=99,highY=-99,modelHeight=0,minFoot=99,maxFoot=-99;
        var baked=new Mesh();
        try{
            for(int i=0;i<=32;i++){
                At(graph,pose,k,i/32f);
                for(int b=0;b<bones.Length;b++){points[i,b]=bones[b].position;rotations[i,b]=bones[b].rotation;}
                float foot=Mathf.Min(points[i,2].y,points[i,3].y);
                minFoot=Mathf.Min(minFoot,foot);maxFoot=Mathf.Max(maxFoot,foot);
                if(i%4==0){
                    body.BakeMesh(baked);
                    float bottom=100,top=-100;
                    foreach(var v in baked.vertices){float y=body.transform.TransformPoint(v).y;bottom=Mathf.Min(bottom,y);top=Mathf.Max(top,y);}
                    if(i==0)modelHeight=top-bottom;
                    lowY=Mathf.Min(lowY,bottom);highY=Mathf.Max(highY,bottom);
                }
            }
        }finally{Object.DestroyImmediate(baked);}
        var steps=Enumerable.Range(0,32).ToArray();
        float opposition=0, peak=0,maxJointAngle=0,seam=0;
        for(int i=0;i<33;i++){
            var left=points[i,2].z-points[i,3].z; peak=Mathf.Max(peak,left);opposition=Mathf.Min(opposition,left);
            for(int b=0;b<bones.Length;b++)maxJointAngle=Mathf.Max(maxJointAngle,Quaternion.Angle(rotations[i,b],rotations[0,b]));
        }
        for(int b=0;b<bones.Length;b++)seam=Mathf.Max(seam,Vector3.Distance(points[0,b],points[32,b]));
        log.AppendLine($"{name} measured height {modelHeight:F3} m, animated sole range {lowY:F3}..{highY:F3}, foot joint {minFoot:F3}..{maxFoot:F3}, left-minus-right stride {opposition:F3}..{peak:F3}, joint angle {maxJointAngle:F2}, seam {seam:F5} m.");
        Assert(modelHeight>1.48f && modelHeight<1.90f && lowY>-.105f && highY<.155f,name+" feet remain near deck.");
        Assert(seam<.035f && maxJointAngle>(k==0?.20f:10f),name+" poses move and the loop returns to its origin.");
        if(k==1){
            float lLift=steps.Max(i=>points[i,2].y)-steps.Min(i=>points[i,2].y),
                  rLift=steps.Max(i=>points[i,3].y)-steps.Min(i=>points[i,3].y);
            Assert(opposition<-.10 && peak>.10 && lLift>.022 && rLift>.022,"Both legs alternate and lift ("+lLift.ToString("F3")+", "+rLift.ToString("F3")+" m).");
        }
    }

    static void Capture(PlayableGraph graph,AnimatorControllerPlayable pose,GameObject player,Animator anim,SkinnedMeshRenderer body){
        if(SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null){log.AppendLine("Capture skipped, Unity launched without a graphics device.");return;}
        var camera=new GameObject("QA Portrait Camera").AddComponent<Camera>();
        var made=new List<GameObject>{camera.gameObject};
        var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);made.Add(ground);
        var floorMat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
        floorMat.SetColor("_BaseColor",new Color(.145f,.166f,.16f));floorMat.SetFloat("_Smoothness",.12f);ground.GetComponent<Renderer>().sharedMaterial=floorMat;
        ground.transform.position=Vector3.down*.025f;ground.transform.localScale=Vector3.one*2;
        var bg=new Color(.16f,.193f,.192f);RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.39f,.42f,.39f);
        camera.backgroundColor=bg;camera.clearFlags=CameraClearFlags.SolidColor;camera.orthographic=true;camera.orthographicSize=1.01f;camera.nearClipPlane=.08f;camera.farClipPlane=45f;camera.allowHDR=true;
        foreach(var def in new[]{(new Vector3(27,146,0),new Color(1f,.90f,.73f),1.3f),(new Vector3(14,-105,0),new Color(.71f,.86f,1f),.62f),(new Vector3(56,5,0),new Color(1f,.94f,.8f),1f)}){
            var l=new GameObject("Portrait light").AddComponent<Light>();made.Add(l.gameObject);l.type=LightType.Directional;l.color=def.Item2;l.intensity=def.Item3;l.transform.rotation=Quaternion.Euler(def.Item1);l.shadows=LightShadows.Soft;
        }
        try {
            At(graph,pose,0,.17f);
            Vector3 look=new Vector3(0,.875f,0);
            var views=new[]{new Vector3(1.86f,1.35f,3.8f),new Vector3(0,1.16f,4.3f),new Vector3(-2.02f,1.35f,-3.7f)};
            string[] ids={"ThreeQuarter","Front","Rear"};
            for(int i=0;i<views.Length;i++) WriteView(camera,views[i],look,ids[i],640,840);
            At(graph,pose,1,.15f);WriteView(camera,new Vector3(2.42f,1.32f,3.3f),look,"Walk",640,840);
            string motion=Path.Combine(outDir,"UnityMotion");Directory.CreateDirectory(motion);
            for(int i=0;i<18;i++){
                At(graph,pose,1,i/18f);
                WriteView(camera,new Vector3(2.42f,1.32f,3.3f),look,"UnityMotion/Walk_"+i.ToString("D2"),320,400);
            }
            for(int i=0;i<15;i++){
                At(graph,pose,0,i/15f);WriteView(camera,views[0],look,"UnityMotion/Idle_"+i.ToString("D2"),320,400);
            }
        } finally {
            foreach(var go in made)Object.DestroyImmediate(go);Object.DestroyImmediate(floorMat);
        }
    }
    static void WriteView(Camera c,Vector3 pos,Vector3 target,string filename,int w,int h){
        c.transform.position=pos;c.transform.LookAt(target);
        var rt=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);rt.antiAliasing=2;rt.Create();
        var original=RenderTexture.active;c.targetTexture=rt;c.aspect=(float)w/h;
        var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
        try {
            c.Render();c.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(outDir,filename+".png"),tex.EncodeToPNG());
        }finally{
            c.targetTexture=null;RenderTexture.active=original;Object.DestroyImmediate(tex);rt.Release();Object.DestroyImmediate(rt);
        }
    }
}
