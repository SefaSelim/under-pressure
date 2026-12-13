using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.Fire
{
    /// <summary>
    /// What the foam sticks to (MAIN_GDD › Yangın söndürme): the boat as it is seen, triangle by triangle, in a physics
    /// world of its own. The boat's real colliders are simple boxes much larger than the pipes and bottles they stand
    /// for, so foam that landed on those hung in the air.
    /// </summary>
    /// <remarks>
    /// Only the foam asks here: players, clicks and gameplay rays keep the simple boxes and never meet these triangles.
    /// The meshes are copied out of the models by the editor (<c>FoamSurfaceBake</c>): into every build, and at the first
    /// Play in the Editor. Until they are cooked (a background job) the caller uses the boxes.
    /// A snapshot: parts that move later (levers, wheels) are met where they stood when it was taken.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class FoamSurface : MonoBehaviour
    {
        /// <summary>Set by the editor: the meshes, made (or taken from the last Play) on demand. Null in a build.</summary>
        public static System.Func<Scene, Mesh[]> EditorBake;

        Mesh[] meshes;
        ResourceRequest loading;
        PhysicsScene world;
        GameObject holder;
        NativeArray<EntityId> ids;
        JobHandle cooking;
        bool started;

        /// <summary>True when the visible surface can be asked; before that only the simple colliders exist.</summary>
        public bool Ready { get; private set; }

        struct Cook : IJobParallelFor
        {
            [ReadOnly] public NativeArray<EntityId> meshes;
            public void Execute(int i) => Physics.BakeMesh(meshes[i], false);
        }

        void Start()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                return;   // a host without a screen shows no foam
            if (EditorBake != null)
                Begin(EditorBake(gameObject.scene));
            else
                loading = Resources.LoadAsync<FoamSurfaceData>(FoamSurfaceData.NameFor(gameObject.scene.name));
        }

        void Begin(Mesh[] from)
        {
            meshes = from;
            if (meshes == null || meshes.Length == 0)
            {
                Debug.LogWarning("[Fire] no foam surface for this scene: foam sticks to the simple colliders.", this);
                enabled = false;
                return;
            }
            ids = new NativeArray<EntityId>(meshes.Length, Allocator.Persistent);
            for (int i = 0; i < meshes.Length; i++)
                ids[i] = meshes[i].GetEntityId();
            cooking = new Cook { meshes = ids }.Schedule(meshes.Length, 1);
            JobHandle.ScheduleBatchedJobs();
            started = true;
        }

        void Update()
        {
            if (loading != null)
            {
                if (!loading.isDone)
                    return;
                var data = loading.asset as FoamSurfaceData;
                loading = null;
                Begin(data != null ? data.meshes : null);
                return;
            }
            if (!started || Ready || !cooking.IsCompleted)
                return;
            cooking.Complete();
            Scene scene = SceneManager.CreateScene("FoamSurface_" + GetEntityId(), new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            holder = new GameObject("FoamSurface");
            SceneManager.MoveGameObjectToScene(holder, scene);
            foreach (Mesh m in meshes)
                holder.AddComponent<MeshCollider>().sharedMesh = m;
            world = scene.GetPhysicsScene();
            Ready = true;
            enabled = false;
        }

        void OnDestroy()
        {
            if (started)
                cooking.Complete();
            if (ids.IsCreated)
                ids.Dispose();
            if (holder != null)
                Destroy(holder);   // its empty scene goes with the next scene load
        }

        /// <summary>The first visible surface on the way; <paramref name="dir"/> is of length 1.</summary>
        public bool Raycast(Vector3 from, Vector3 dir, float length, out RaycastHit hit)
            => world.Raycast(from, dir, out hit, length);

        /// <summary>The surface right under a lump lying at <paramref name="at"/> (a few centimetres either way).</summary>
        public bool Under(Vector3 at, Vector3 normal, float reach, out RaycastHit hit)
            => world.Raycast(at + normal * reach, -normal, out hit, reach * 2f);
    }
}
