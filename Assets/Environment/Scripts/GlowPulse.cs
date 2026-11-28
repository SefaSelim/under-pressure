using UnityEngine;

namespace UnderPressure.Sea
{
    /// <summary>
    /// A soft living glow for the small lights among the glowing vines (MAIN_GDD: Kabin ve görüş › Deniz dibi): the
    /// light breathes and now and then blinks brighter, like an underwater firefly. Visual only, every peer on its own.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class GlowPulse : MonoBehaviour
    {
        [Tooltip("Breaths per second.")] public float speed = 0.6f;
        [Range(0f, 1f)] public float depth = 0.55f;
        [Tooltip("Seconds between brighter blinks (random within).")] public Vector2 blinkEvery = new Vector2(3f, 8f);
        public float blinkBoost = 0.8f;

        Light lamp;
        float baseIntensity, phase, nextBlink, blink;

        void Awake()
        {
            lamp = GetComponent<Light>();
            baseIntensity = lamp.intensity;
            phase = Mathf.Abs(transform.position.x * 0.37f + transform.position.z * 0.61f) % 6.28f;
            nextBlink = Random.Range(blinkEvery.x, blinkEvery.y);
        }

        void Update()
        {
            float t = Time.time;
            if (t >= nextBlink) { blink = 1f; nextBlink = t + Random.Range(blinkEvery.x, blinkEvery.y); }
            blink = Mathf.MoveTowards(blink, 0f, Time.deltaTime * 2.5f);
            float breath = 1f - depth * (0.5f + 0.5f * Mathf.Sin(t * speed * 6.2832f + phase));
            lamp.intensity = baseIntensity * (breath + blinkBoost * blink);
        }
    }
}
