using UnderPressure.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnderPressure.SubmarineSystems
{
    /// <summary>
    /// Window (portal) culling for the cabin view: from inside the cabin the outside world can only be seen through the
    /// bow glass, so outside objects that no line from the eye through the glass can reach are not drawn (user,
    /// 2026-11-29: a small, safe optimisation). Every frame, after the camera and the world are placed, a portal frustum
    /// is built from the eye through the glass rectangle (four side planes and the glass plane); each outside
    /// MeshRenderer whose bounds lie fully outside it is set to ShadowsOnly (not drawn, but its shadow stays, so nothing
    /// in view changes), or turned off when it casts no shadow; the code-drawn flora asks the same test
    /// (<see cref="UnderPressure.Sea.SeaLifeUtil.OutsideWindow"/>).
    /// </summary>
    /// <remarks>
    /// Local only, nothing networked: each peer culls for its own camera; colliders, physics and server state are not
    /// touched (only render flags). It switches itself off and shows everything again whenever the cabin view is not
    /// what the camera shows: the periscope (the same camera moved outside), the eye outside the cabin, the main camera
    /// missing or masked out (intro, ending films), an ending running, or this component disabled.
    /// </remarks>
    [DefaultExecutionOrder(10000)]   // after PlayerAvatar placed the camera and SubmarineDrive moved the world
    public sealed class WindowCulling : MonoBehaviour
    {
        [Tooltip("The bow glass; its bounds give the window rectangle (the cabin never moves).")]
        public Renderer glass;
        [Tooltip("Root of the outside world (moved around the cabin by SubmarineDrive).")]
        public Transform world;
        [Tooltip("The window rectangle is widened by this much on every side, metres (frame, glass wobble, one-frame lag).")]
        public float margin = 0.3f;
        [Tooltip("The eye must be inside this box (the cabin) for culling to run; elsewhere (periscope) everything is drawn.")]
        public Bounds cabin = new Bounds(new Vector3(0f, 1.5f, 0.15f), new Vector3(4.3f, 3.2f, 9.4f));

        /// <summary>The active culler (one per scene), for the flora test and for tools.</summary>
        public static WindowCulling Instance { get; private set; }

        /// <summary>True while the portal is in use this frame.</summary>
        public bool Active { get; private set; }
        public int TotalRenderers => renderers != null ? renderers.Length : 0;
        public int HiddenRenderers { get; private set; }
        /// <summary>Flora patches skipped in the last frame (code-drawn, not counted in renderers).</summary>
        public int SkippedFlora => skippedFloraLast;
        /// <summary>The eye and the four (widened) window corners of the last frame, for debug drawing.</summary>
        public Vector3 Eye { get; private set; }
        public readonly Vector3[] Corners = new Vector3[4];

        MeshRenderer[] renderers;
        ShadowCastingMode[] original;
        bool[] hidden;
        readonly Plane[] planes = new Plane[5];
        Vector3 winMin, winMax;     // the glass rectangle (x, y) and its plane z
        float winZ;
        int skippedFlora, skippedFloraLast;

        void OnEnable()
        {
            Instance = this;
            UnderPressure.Sea.SeaLifeUtil.OutsideWindowTest = SphereHidden;
        }

        void Start()
        {
            if (glass != null)
            {
                Bounds g = glass.bounds;
                winMin = g.min - new Vector3(margin, margin, 0f);
                winMax = g.max + new Vector3(margin, margin, 0f);
                winZ = g.center.z;
            }
            if (world != null)
            {
                renderers = world.GetComponentsInChildren<MeshRenderer>(true);
                original = new ShadowCastingMode[renderers.Length];
                hidden = new bool[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                    original[i] = renderers[i].shadowCastingMode;
            }
        }

        void OnDisable()
        {
            ShowAll();
            Active = false;
            if (Instance == this)
            {
                Instance = null;
                UnderPressure.Sea.SeaLifeUtil.OutsideWindowTest = null;
            }
        }

        void LateUpdate()
        {
            skippedFloraLast = skippedFlora;
            skippedFlora = 0;
            Camera cam = Camera.main;
            bool on = glass != null && renderers != null && ShouldCull(cam);
            if (!on)
            {
                if (Active) ShowAll();
                Active = false;
                return;
            }
            Active = true;
            BuildPortal(cam);

            int count = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                MeshRenderer r = renderers[i];
                if (r == null) continue;
                bool hide = !GeometryUtility.TestPlanesAABB(planes, r.bounds);
                if (hide) count++;
                if (hide == hidden[i]) continue;   // write only when the state flips
                hidden[i] = hide;
                Apply(i, hide);
            }
            HiddenRenderers = count;
        }

        bool ShouldCull(Camera cam)
        {
            if (cam == null || !cam.isActiveAndEnabled || cam.cullingMask == 0)
                return false;   // intro / ending films draw with their own cameras
            if (UnderPressure.Intro.EndingRun.Any)
                return false;
            Vector3 eye = cam.transform.position;
            if (!cabin.Contains(eye) || eye.z >= winZ)
                return false;   // periscope (the same camera, outside the hull) or anything else outside
            Mirror.NetworkIdentity local = Mirror.NetworkClient.localPlayer;
            PlayerAvatar avatar = local != null ? local.GetComponent<PlayerAvatar>() : null;
            return avatar == null || avatar.viewOverride == null;   // the periscope view, even before the camera moved
        }

        void BuildPortal(Camera cam)
        {
            Vector3 eye = cam.transform.position;
            Eye = eye;
            Corners[0] = new Vector3(winMin.x, winMin.y, winZ);   // bottom left
            Corners[1] = new Vector3(winMin.x, winMax.y, winZ);   // top left
            Corners[2] = new Vector3(winMax.x, winMax.y, winZ);   // top right
            Corners[3] = new Vector3(winMax.x, winMin.y, winZ);   // bottom right
            Vector3 inside = new Vector3((winMin.x + winMax.x) * 0.5f, (winMin.y + winMax.y) * 0.5f, winZ + 1f);
            for (int k = 0; k < 4; k++)
            {
                var p = new Plane(eye, Corners[k], Corners[(k + 1) % 4]);
                if (!p.GetSide(inside)) p.Flip();   // normals point into the portal
                planes[k] = p;
            }
            planes[4] = new Plane(Vector3.forward, new Vector3(0f, 0f, winZ));   // only what is in front of the glass
        }

        void Apply(int i, bool hide)
        {
            MeshRenderer r = renderers[i];
            if (original[i] == ShadowCastingMode.Off)
                r.forceRenderingOff = hide;
            else
                r.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : original[i];
        }

        void ShowAll()
        {
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (!hidden[i] || renderers[i] == null) continue;
                hidden[i] = false;
                Apply(i, false);
            }
            HiddenRenderers = 0;
        }

        /// <summary>True when a sphere lies fully outside the window portal (only while culling is active).</summary>
        bool SphereHidden(Vector3 centre, float radius)
        {
            if (!Active) return false;
            for (int k = 0; k < planes.Length; k++)
                if (planes[k].GetDistanceToPoint(centre) < -radius)
                {
                    skippedFlora++;
                    return true;
                }
            return false;
        }
    }
}
