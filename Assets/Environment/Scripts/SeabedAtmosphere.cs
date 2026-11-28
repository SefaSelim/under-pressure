// Seabed atmosphere (MAIN_GDD: Çevre — deniz dibi atmosferi): cold-seep bubble columns rising from the floor,
// slow silt haze drifting along the bottom and faint bioluminescent plankton. Visual only, no gameplay.
// The emitters are built by the editor menu (Tools/Under Pressure/Build Seabed Atmosphere) under this root.
// The root copies the moving underwater world's pose every frame (the cabin stays at the origin and the world moves
// around it), and the particles simulate in local space, so they travel with the rocks. Particles are not fogged by
// the water shader, so each emitter fades out with distance from the camera here instead. Every peer draws its own.
using UnityEngine;

namespace UnderPressure.Sea
{
    [DisallowMultipleComponent]
    public sealed class SeabedAtmosphere : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Tooltip("The moving world root whose pose this root follows.")]
        public string followRoot = "Env_UnderwaterWorld";
        [Tooltip("Emitters are fully visible up to this distance from the camera, metres.")]
        public float fadeStart = 22f;
        [Tooltip("Emitters are hidden beyond this distance from the camera, metres (the water fog hides rocks by ~70 m).")]
        public float fadeEnd = 60f;

        Transform follow;
        ParticleSystemRenderer[] renderers;
        Color[] baseColors;
        MaterialPropertyBlock block;

        void Awake()
        {
            GameObject g = GameObject.Find(followRoot);
            follow = g != null ? g.transform : null;
            renderers = GetComponentsInChildren<ParticleSystemRenderer>(true);
            baseColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                Material m = renderers[i].sharedMaterial;
                baseColors[i] = m != null && m.HasProperty(BaseColorId) ? m.GetColor(BaseColorId) : Color.white;
            }
            block = new MaterialPropertyBlock();
        }

        void LateUpdate()
        {
            if (follow != null)
                transform.SetPositionAndRotation(follow.position, follow.rotation);
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 eye = cam.transform.position;
            for (int i = 0; i < renderers.Length; i++)
            {
                ParticleSystemRenderer r = renderers[i];
                if (r == null) continue;
                float d = Vector3.Distance(eye, r.transform.position);
                float k = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(fadeStart, fadeEnd, d));
                bool show = k > 0.002f;
                if (r.enabled != show) r.enabled = show;
                if (!show) continue;
                r.GetPropertyBlock(block);
                Color c = baseColors[i];
                block.SetColor(BaseColorId, new Color(c.r, c.g, c.b, c.a * k));
                r.SetPropertyBlock(block);
            }
        }
    }
}
