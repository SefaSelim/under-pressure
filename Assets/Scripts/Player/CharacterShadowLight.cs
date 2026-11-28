using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace UnderPressure.Player
{
    /// <summary>
    /// A character casts its shadow from one light only: the shadow-casting light that lights it most strongly
    /// right now (MAIN_GDD: Oyuncular ve bağlantı — karakter gölgesi). The cabin has several shadow-casting lamps,
    /// so without this every character threw three or four overlapping shadows. The character is still lit by every
    /// light; only the shadow is limited.
    /// </summary>
    /// <remarks>
    /// Uses URP rendering layers (light layers are on in both URP assets). Character renderers carry
    /// <see cref="CharacterBit"/> plus the slot bit of their chosen light instead of Default. Every light lights
    /// Default, the character bit and all slot bits, so lighting is unchanged. Each shadow-casting light gets a slot
    /// (rendering layers 2-7) and custom shadow layers = its own layers plus its slot bit, so it draws a character's
    /// shadow only when that character picked it. Lights made at runtime (tutorial spot, intro) are picked up by the
    /// periodic scan. Purely local visuals on every peer; nothing networked. Added by <see cref="PlayerAvatar"/> and
    /// the intro's agents.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class CharacterShadowLight : MonoBehaviour
    {
        const uint CharacterBit = 1u << 1;   // "Light Layer 1"
        const int FirstSlot = 2;             // slots use "Light Layer 2" .. "Light Layer 7"
        const int SlotCount = 6;
        const uint SlotBits = ((1u << SlotCount) - 1u) << FirstSlot;
        const float ScanInterval = 0.5f;
        const float PickInterval = 0.1f;
        const float SwitchMargin = 1.25f;    // a new light must be this much stronger to take over (no flicker)

        // Shared by every character: which light owns which slot, and each light's own layers before we added bits.
        static readonly Light[] slots = new Light[SlotCount];
        static readonly Dictionary<Light, uint> originalLayers = new Dictionary<Light, uint>();
        static readonly List<Light> lights = new List<Light>();
        static float nextScan = -1f;

        [Tooltip("Point on the character the light strength is measured at, from its root, metres.")]
        public Vector3 probeOffset = new Vector3(0f, 1.1f, 0f);

        Renderer[] renderers;
        int currentSlot = -1;
        float nextPick;

        void OnEnable()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
            currentSlot = -1;
            ApplyMask();
            nextPick = 0f;
        }

        void OnDisable()
        {
            if (renderers == null) return;
            foreach (Renderer r in renderers)
                if (r != null)
                    r.renderingLayerMask = 1u;   // back to Default
        }

        void LateUpdate()
        {
            Scan();
            if (Time.unscaledTime < nextPick) return;
            nextPick = Time.unscaledTime + PickInterval;

            Vector3 probe = transform.TransformPoint(probeOffset);
            int best = -1;
            float bestScore = 0f;
            float stillCurrent = 0f;
            for (int i = 0; i < SlotCount; i++)
            {
                float s = Score(slots[i], probe);
                if (i == currentSlot) stillCurrent = s;
                if (s > bestScore) { bestScore = s; best = i; }
            }
            // Keep the current light unless another is clearly stronger, so standing between two lamps does not
            // make the shadow jump back and forth.
            if (currentSlot >= 0 && stillCurrent > 0f && bestScore < stillCurrent * SwitchMargin)
                best = currentSlot;
            if (best != currentSlot)
            {
                currentSlot = best;
                ApplyMask();
            }
        }

        void ApplyMask()
        {
            uint mask = CharacterBit | (currentSlot >= 0 ? 1u << (FirstSlot + currentSlot) : 0u);
            foreach (Renderer r in renderers)
                if (r != null)
                    r.renderingLayerMask = mask;
        }

        /// <summary>How strongly the light reaches the point (0 when it is off, out of range or outside the cone).</summary>
        static float Score(Light l, Vector3 p)
        {
            if (l == null || !l.isActiveAndEnabled || l.intensity <= 0f || l.shadows == LightShadows.None)
                return 0f;
            if (l.type == LightType.Directional)
                return l.intensity * 0.01f;   // weak: any nearby lamp wins
            Vector3 d = p - l.transform.position;
            float dist = d.magnitude;
            if (dist > l.range) return 0f;
            float score = l.intensity / Mathf.Max(dist * dist, 0.25f);
            if (l.type == LightType.Spot)
            {
                float angle = Vector3.Angle(l.transform.forward, d);
                float outer = l.spotAngle * 0.5f;
                if (angle > outer) return 0f;
                float inner = Mathf.Min(l.innerSpotAngle * 0.5f, outer - 0.01f);
                score *= 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(inner, outer, angle));
            }
            return score;
        }

        /// <summary>Finds the scene's lights (also ones made since the last scan) and gives shadow casters a slot.</summary>
        static void Scan()
        {
            if (Time.unscaledTime < nextScan) return;
            nextScan = Time.unscaledTime + ScanInterval;

            for (int i = 0; i < SlotCount; i++)
                if (slots[i] != null && (!slots[i].isActiveAndEnabled || slots[i].shadows == LightShadows.None))
                    Release(i);

            lights.Clear();
            lights.AddRange(Object.FindObjectsByType<Light>(FindObjectsSortMode.None));
            foreach (Light l in lights)
            {
                UniversalAdditionalLightData data = l.GetUniversalAdditionalLightData();
                if (!originalLayers.TryGetValue(l, out uint own))
                {
                    own = data.renderingLayers & ~(CharacterBit | SlotBits);
                    originalLayers[l] = own;
                }
                // Lighting: the character and every slot are lit like Default.
                uint lit = own | ((own & 1u) != 0u ? CharacterBit | SlotBits : 0u);
                if (data.renderingLayers != lit) data.renderingLayers = lit;

                int slot = System.Array.IndexOf(slots, l);
                if (slot < 0 && l.shadows != LightShadows.None)
                    for (int i = 0; i < SlotCount; i++)
                        if (slots[i] == null) { slots[i] = l; slot = i; break; }

                // Shadows: the light's own layers (the cabin) plus only the characters that picked this light.
                uint shadow = own | (slot >= 0 ? 1u << (FirstSlot + slot) : 0u);
                if (!data.customShadowLayers) data.customShadowLayers = true;
                if (data.shadowRenderingLayers != shadow) data.shadowRenderingLayers = shadow;
            }
        }

        static void Release(int i)
        {
            Light l = slots[i];
            slots[i] = null;
            // Drop the slot bit so the light casts no character shadow if it comes back on before the next scan.
            if (l != null && originalLayers.TryGetValue(l, out uint own))
                l.GetUniversalAdditionalLightData().shadowRenderingLayers = own;
        }
    }
}
