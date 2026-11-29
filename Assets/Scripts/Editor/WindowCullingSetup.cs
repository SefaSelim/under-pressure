using UnderPressure.SubmarineSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace UnderPressure.EditorTools
{
    /// <summary>
    /// Under Pressure/Setup/Window Culling: makes (or updates) the scene root <c>Render_WindowCulling</c> with
    /// <see cref="WindowCulling"/>, linked to the bow glass <c>Forward_Observation_Glass</c> and the outside world root
    /// <c>Env_UnderwaterWorld</c>. Only in the cabin scene (SampleScene). Saves the scene.
    /// </summary>
    public static class WindowCullingSetup
    {
        const string CabinScene = "SampleScene";
        const string RootName = "Render_WindowCulling";

        [MenuItem("Under Pressure/Setup/Window Culling")]
        public static string Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != CabinScene)
            {
                string why = $"[WindowCullingSetup] open {CabinScene} first (the active scene is {scene.name}); nothing changed.";
                Debug.LogWarning(why);
                return why;
            }
            Renderer glass = null;
            foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (r.name == "Forward_Observation_Glass") { glass = r; break; }
            GameObject world = GameObject.Find("Env_UnderwaterWorld");
            if (glass == null || world == null)
                return $"[WindowCullingSetup] missing: {(glass == null ? "Forward_Observation_Glass " : "")}{(world == null ? "Env_UnderwaterWorld" : "")}";

            GameObject go = GameObject.Find(RootName);
            bool created = go == null;
            if (created) go = new GameObject(RootName);
            var wc = go.GetComponent<WindowCulling>();
            if (wc == null) wc = go.AddComponent<WindowCulling>();
            wc.glass = glass;
            wc.world = world.transform;
            EditorUtility.SetDirty(wc);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Bounds g = glass.bounds;
            string msg = $"[WindowCullingSetup] {(created ? "created" : "updated")} {RootName}: glass centre {g.center:F3} size {g.size:F3}, " +
                         $"{world.GetComponentsInChildren<MeshRenderer>(true).Length} outside renderers; scene saved";
            Debug.Log(msg);
            return msg;
        }
    }
}
