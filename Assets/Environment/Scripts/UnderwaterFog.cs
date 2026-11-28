using UnityEngine;

namespace UnderPressure.Sea
{
    /// <summary>
    /// Hands the underwater sky's colours to the environment shader (Lit_Env_Underwater) as globals, so distant rock,
    /// seabed and fish fade into exactly the water colour behind them (lighter above the horizon, darker below)
    /// instead of one flat fog colour that left dark silhouettes popping in. Lives on the environment root; runs in the
    /// Editor too so the Scene view matches.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class UnderwaterFog : MonoBehaviour
    {
        static readonly int HorizonId = Shader.PropertyToID("_UP_SkyHorizon");
        static readonly int ShallowId = Shader.PropertyToID("_UP_SkyShallow");
        static readonly int DeepId = Shader.PropertyToID("_UP_SkyDeep");
        static readonly int ParamsId = Shader.PropertyToID("_UP_SkyParams");

        [Tooltip("The sky material whose colours the fog uses. Empty: the scene's skybox.")]
        public Material sky;
        [Tooltip("How far below the horizon the deep colour is reached (matches the sky shader).")]
        public float deepFade = 0.35f;

        void OnEnable() => Push();
        void OnValidate() => Push();

        static Vector4 Linear(Color c) => QualitySettings.activeColorSpace == ColorSpace.Linear ? (Vector4)c.linear : (Vector4)c;

        public void Push()
        {
            Material m = sky != null ? sky : RenderSettings.skybox;
            if (m == null || !m.HasProperty("_HorizonColor"))
            {
                Shader.SetGlobalVector(ParamsId, Vector4.zero);   // the shader falls back to the flat fog colour
                return;
            }
            // Material colours are stored as gamma; the sky shader reads them converted to linear, so do the same.
            Shader.SetGlobalVector(HorizonId, Linear(m.GetColor("_HorizonColor")));
            Shader.SetGlobalVector(ShallowId, Linear(m.GetColor("_ShallowColor")));
            Shader.SetGlobalVector(DeepId, Linear(m.GetColor("_DeepColor")));
            float horizon = m.HasProperty("_HorizonHeight") ? m.GetFloat("_HorizonHeight") : 0f;
            float power = m.HasProperty("_GradientPower") ? m.GetFloat("_GradientPower") : 1f;
            Shader.SetGlobalVector(ParamsId, new Vector4(horizon, power, deepFade, 1f));
        }
    }
}
