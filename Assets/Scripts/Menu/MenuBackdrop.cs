using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The living key art behind the main menu (MAIN_GDD › Ana menü): the painting drifts slowly (Ken Burns) and leans
    /// with the mouse or stick (parallax); the sail windows and the lamp glow warm and flicker like old bulbs; light shafts
    /// sway down from the surface; marine snow drifts in three depths (the near flakes move most); bubbles rise from the
    /// hull; mist crawls along the bottom; a faint sonar ring leaves the boat now and then; vignette and film grain on
    /// top. The menu pushes it in for screen changes and dives into the windows for OYNA. All textures are made in code.
    /// </summary>
    public sealed class MenuBackdrop : MonoBehaviour
    {
        const float RefW = 1920f, RefH = 1080f, Overscan = 1.08f;

        MainMenuConfig cfg;
        RectTransform zoomRoot, art, snowRoot, frontRoot;
        RawImage fader, grain, vignette;
        readonly List<(RawImage img, Vector2 uv, float seed, float baseA)> glows = new List<(RawImage, Vector2, float, float)>();
        readonly List<(RawImage img, float seed, float baseA, float angle)> rays = new List<(RawImage, float, float, float)>();
        RawImage[] fogs;
        Texture2D dotTex, glowTex, rayTex, ringTex, bubbleTex, fogTex, vignetteTex, grainTex;

        struct Flake { public RectTransform rt; public RawImage img; public Vector2 pos, vel; public float depth, phase, size, a; }
        readonly List<Flake> flakes = new List<Flake>();
        struct Bubble { public RectTransform rt; public RawImage img; public Vector2 pos; public float vy, phase, life, size; }
        readonly List<Bubble> bubbles = new List<Bubble>();
        readonly Stack<RectTransform> bubblePool = new Stack<RectTransform>();

        // Motion state (tweened)
        Vector2 kenPos;
        float kenScale = 1f;
        Vector2 parallax, parallaxTarget;
        float pushScale = 1f;
        Vector2 pushOffset;
        float snowSpeed = 1f, bubbleRate = 1f, raysAlpha = 1f, glowBoost = 1f;
        float nextPing, nextBubble, nextDim;
        int dimIndex = -1;
        float dimUntil;
        bool calm;
        Sequence kenSeq;

        /// <summary>Raised when a sonar ring leaves the boat (the menu plays the far ping).</summary>
        public event System.Action Pinged;

        public bool ParallaxEnabled { get; set; } = true;

        public static MenuBackdrop Create(Transform parent, MainMenuConfig cfg)
        {
            var go = new GameObject("Backdrop", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var b = go.AddComponent<MenuBackdrop>();
            b.cfg = cfg;
            b.Build();
            return b;
        }

        static RectTransform Rect(string name, Transform parent, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            return rt;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        RawImage Img(string name, Transform parent, Texture tex, Vector2 size, Color c, bool additive = false)
        {
            RectTransform rt = Rect(name, parent, size);
            var img = rt.gameObject.AddComponent<RawImage>();
            img.texture = tex;
            img.color = c;
            img.raycastTarget = false;
            if (additive && cfg.additive != null) img.material = cfg.additive;
            return img;
        }

        void Build()
        {
            calm = GameSettings.ReducedMotion;
            var root = (RectTransform)transform;
            Stretch(root);
            MakeTextures();

            // the painting
            zoomRoot = Rect("Zoom", root, new Vector2(RefW, RefH));
            Stretch(zoomRoot);
            Vector2 artSize = new Vector2(RefW, RefH) * Overscan;
            var keyArt = Img("KeyArt", zoomRoot, cfg.keyArt, artSize, Color.white);
            art = keyArt.rectTransform;

            // warm lights on the painting (move with it)
            foreach (Vector2 uv in cfg.windowLights)
                AddGlow(uv, 64f, new Color(1f, 0.72f, 0.36f), 0.55f);
            AddGlow(cfg.lampLight, 90f, new Color(1f, 0.70f, 0.34f), 0.75f);
            // one wide soft spill over all the windows
            Vector2 mid = Vector2.zero;
            foreach (Vector2 uv in cfg.windowLights) mid += uv;
            mid /= Mathf.Max(1, cfg.windowLights.Length);
            AddGlow(mid, 300f, new Color(1f, 0.62f, 0.30f), 0.16f);

            // light shafts from the surface
            for (int i = 0; i < 3; i++)
            {
                var r = Img("Ray" + i, zoomRoot, rayTex, new Vector2(260f + 120f * i, 1500f), new Color(0.55f, 0.78f, 0.86f, 0f), true);
                r.rectTransform.anchoredPosition = new Vector2(-520f + 330f * i, 260f);
                float angle = 16f + 7f * i;
                r.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);
                rays.Add((r, Random.value * 10f, 0.07f - 0.015f * i, angle));
            }

            // marine snow: far, mid, near
            snowRoot = Rect("Snow", root, new Vector2(RefW, RefH));
            Stretch(snowRoot);
            int count = calm ? 70 : 150;
            for (int i = 0; i < count; i++)
            {
                float depth = i < count * 0.5f ? 0.25f : i < count * 0.85f ? 0.6f : 1f;
                var img = Img("Flake", snowRoot, dotTex, Vector2.one, Color.white);
                var f = new Flake
                {
                    rt = img.rectTransform, img = img, depth = depth, phase = Random.value * 50f,
                    pos = new Vector2(Random.Range(-RefW, RefW) * 0.55f, Random.Range(-RefH, RefH) * 0.55f),
                    vel = new Vector2(Random.Range(-6f, 10f), Random.Range(-14f, -4f)) * (0.4f + depth),
                    size = Mathf.Lerp(3f, 11f, depth) * Random.Range(0.7f, 1.3f),
                    a = Mathf.Lerp(0.3f, 0.8f, depth) * Random.Range(0.6f, 1f),
                };
                f.rt.sizeDelta = Vector2.one * f.size;
                flakes.Add(f);
            }

            // mist along the bottom, in front
            frontRoot = Rect("Front", root, new Vector2(RefW, RefH));
            Stretch(frontRoot);
            fogs = new RawImage[2];
            for (int i = 0; i < 2; i++)
            {
                fogs[i] = Img("Fog" + i, frontRoot, fogTex, new Vector2(RefW * 1.1f, 420f), new Color(0.32f, 0.46f, 0.52f, i == 0 ? 0.32f : 0.22f));
                RectTransform frt = fogs[i].rectTransform;
                frt.anchorMin = frt.anchorMax = new Vector2(0.5f, 0f);
                frt.pivot = new Vector2(0.5f, 0f);
                frt.anchoredPosition = new Vector2(0f, -40f + 30f * i);
            }

            vignette = Img("Vignette", root, vignetteTex, new Vector2(RefW, RefH), new Color(0f, 0f, 0f, 0.9f));
            Stretch(vignette.rectTransform);
            grain = Img("Grain", root, grainTex, new Vector2(RefW, RefH), new Color(1f, 1f, 1f, 0.055f));
            Stretch(grain.rectTransform);
            fader = Img("Fader", root, Texture2D.whiteTexture, new Vector2(RefW, RefH), Color.black);
            Stretch(fader.rectTransform);

            StartKenBurns();
            nextPing = Time.unscaledTime + 4f;
            nextDim = Time.unscaledTime + Random.Range(6f, 12f);
        }

        void AddGlow(Vector2 uv, float size, Color c, float a)
        {
            var g = Img("Glow", art, glowTex, Vector2.one * size, c.A(0f), true);
            g.rectTransform.anchoredPosition = ArtLocal(uv);
            glows.Add((g, uv, Random.value * 100f, a));
        }

        Vector2 ArtLocal(Vector2 uv) => new Vector2((uv.x - 0.5f) * art.sizeDelta.x, (uv.y - 0.5f) * art.sizeDelta.y);

        void StartKenBurns()
        {
            kenSeq?.Kill();
            if (calm)
            {
                kenScale = 1.02f;
                kenPos = Vector2.zero;
                return;
            }
            kenSeq = DOTween.Sequence().SetUpdate(true).SetLink(gameObject).SetLoops(-1, LoopType.Yoyo);
            kenSeq.Append(DOTween.To(() => kenScale, v => kenScale = v, 1.075f, 38f).SetEase(Ease.InOutSine));
            kenSeq.Join(DOTween.To(() => kenPos, v => kenPos = v, new Vector2(-34f, 14f), 38f).SetEase(Ease.InOutSine));
        }

        // ------------------------------------------------------------------ the menu's controls

        /// <summary>The boot reveal: black → the deep comes up while the picture settles from a little closer.</summary>
        public void Boot(float duration)
        {
            fader.color = Color.black;
            fader.DOFade(0f, duration).SetEase(Ease.OutSine).SetUpdate(true).SetLink(gameObject);
            pushScale = 1.06f;
            DOTween.To(() => pushScale, v => pushScale = v, 1f, duration * 2f).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameObject);
            glowBoost = 0f;
            raysAlpha = 0f;
            DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
                .AppendInterval(duration * 0.33f)
                .Append(DOTween.To(() => glowBoost, v => glowBoost = v, 1.4f, 0.06f))
                .Append(DOTween.To(() => glowBoost, v => glowBoost = v, 0.1f, 0.08f))
                .Append(DOTween.To(() => glowBoost, v => glowBoost = v, 1.3f, 0.05f))
                .Append(DOTween.To(() => glowBoost, v => glowBoost = v, 1f, 0.4f))
                .Join(DOTween.To(() => raysAlpha, v => raysAlpha = v, 1f, 1f));
        }

        /// <summary>Skips the boot: everything at rest at once.</summary>
        public void CompleteBoot()
        {
            DOTween.Kill(fader);
            fader.color = Color.clear;
            glowBoost = 1f;
            raysAlpha = 1f;
            pushScale = 1f;
        }

        /// <summary>Pushes the picture in (screen changes) or back out; <paramref name="offsetX"/> moves it right.</summary>
        public void Push(float scale, float offsetX, float duration)
        {
            if (calm) { scale = 1f; offsetX = 0f; }
            DOTween.To(() => pushScale, v => pushScale = v, scale, duration).SetEase(Ease.InOutSine).SetUpdate(true).SetLink(gameObject);
            DOTween.To(() => pushOffset, v => pushOffset = v, new Vector2(offsetX, 0f), duration).SetEase(Ease.InOutSine).SetUpdate(true).SetLink(gameObject);
            vignette.DOFade(scale > 1.001f ? 1f : 0.9f, duration).SetUpdate(true).SetLink(gameObject);
        }

        /// <summary>OYNA: dive into the lit windows, the snow rushes up, the lights are the last thing to go black.</summary>
        public void Dive(float duration)
        {
            ParallaxEnabled = false;
            DOTween.To(() => parallax, v => parallax = v, Vector2.zero, 0.3f).SetUpdate(true).SetLink(gameObject);
            Vector2 mid = Vector2.zero;
            foreach (Vector2 uv in cfg.windowLights) mid += uv;
            mid /= Mathf.Max(1, cfg.windowLights.Length);
            // keep the windows' point fixed while scaling: offset = -point × (scale − 1)
            Vector2 p = ArtLocal(mid) * kenScale + kenPos;
            float target = calm ? 1f : 1.24f;
            DOTween.To(() => pushScale, v => { pushScale = v; pushOffset = -p * (v - 1f); }, target, duration * 0.85f)
                .SetEase(Ease.InQuad).SetUpdate(true).SetLink(gameObject);
            DOTween.To(() => snowSpeed, v => snowSpeed = v, calm ? 1f : 4.5f, duration * 0.7f).SetEase(Ease.InQuad).SetUpdate(true).SetLink(gameObject);
            DOTween.To(() => bubbleRate, v => bubbleRate = v, 3f, duration * 0.5f).SetUpdate(true).SetLink(gameObject);
            DOTween.To(() => raysAlpha, v => raysAlpha = v, 0f, duration * 0.6f).SetUpdate(true).SetLink(gameObject);
            vignette.DOFade(1f, duration * 0.5f).SetUpdate(true).SetLink(gameObject);
            fader.DOFade(1f, duration * 0.5f).SetDelay(duration * 0.46f).SetEase(Ease.InCubic).SetUpdate(true).SetLink(gameObject);
        }

        /// <summary>
        /// Brightens (or dims back) the warm glows: the sail windows, the lamp and the wide window halo share one boost.
        /// The lobby countdown raises it to 1.15 ("the crew is waiting", Docs/MainMenu/LOBBY_SPEC.md §5); 0 s snaps.
        /// </summary>
        public void GlowTo(float boost, float duration)
        {
            DOTween.Kill(this);
            if (duration <= 0f) { glowBoost = boost; return; }
            DOTween.To(() => glowBoost, v => glowBoost = v, boost, duration).SetEase(Ease.OutQuad).SetTarget(this).SetUpdate(true).SetLink(gameObject);
        }

        /// <summary>Fades to black (quit).</summary>
        public Tween FadeOut(float duration) => fader.DOFade(1f, duration).SetUpdate(true).SetLink(gameObject);

        // ------------------------------------------------------------------ per frame

        Vector2 laidOutFor;

        // The painting always covers the canvas (wider screens than 16:9 too); the lights follow it.
        void Relayout()
        {
            Vector2 size = ((RectTransform)transform).rect.size;
            if (size.x < 1f || size == laidOutFor) return;
            laidOutFor = size;
            float k = Mathf.Max(size.x / RefW, size.y / RefH) * Overscan;
            art.sizeDelta = new Vector2(RefW, RefH) * k;
            foreach (var (img, uv, _, _) in glows)
                img.rectTransform.anchoredPosition = ArtLocal(uv);
        }

        void Update()
        {
            float t = Time.unscaledTime, dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            Relayout();

            // parallax from the mouse (or the right/left stick)
            if (ParallaxEnabled && !calm)
            {
                Vector2 aim = Vector2.zero;
                Mouse m = Mouse.current;
                if (m != null && Screen.width > 0)
                {
                    Vector2 mp = m.position.ReadValue();
                    aim = new Vector2(mp.x / Screen.width - 0.5f, mp.y / Screen.height - 0.5f) * 2f;
                }
                Gamepad g = Gamepad.current;
                if (g != null && g.rightStick.ReadValue().sqrMagnitude > 0.04f) aim = g.rightStick.ReadValue();
                parallaxTarget = Vector2.ClampMagnitude(aim, 1.4f);
            }
            else
                parallaxTarget = Vector2.zero;
            parallax = Vector2.Lerp(parallax, parallaxTarget, 1f - Mathf.Exp(-3.5f * dt));

            zoomRoot.localScale = Vector3.one * pushScale;
            zoomRoot.anchoredPosition = pushOffset;
            art.localScale = Vector3.one * kenScale;
            art.anchoredPosition = kenPos - parallax * 14f;
            snowRoot.anchoredPosition = -parallax * 30f;
            frontRoot.anchoredPosition = -parallax * 42f;

            // window lights: incandescent flicker, one dims now and then
            if (t >= nextDim)
            {
                dimIndex = Random.Range(0, cfg.windowLights.Length);
                dimUntil = t + Random.Range(0.15f, 0.6f);
                nextDim = t + Random.Range(7f, 16f);
            }
            for (int i = 0; i < glows.Count; i++)
            {
                var (img, _, seed, baseA) = glows[i];
                float flick = 0.86f + 0.14f * Mathf.PerlinNoise(seed, t * 3.1f) + (Mathf.PerlinNoise(seed + 9f, t * 17f) > 0.82f ? -0.12f : 0f);
                if (i == dimIndex && t < dimUntil) flick *= 0.35f;
                img.color = img.color.A(baseA * flick * glowBoost);
            }

            // light shafts sway and breathe
            foreach (var (img, seed, baseA, angle) in rays)
            {
                float breathe = 0.6f + 0.4f * Mathf.PerlinNoise(seed, t * 0.12f);
                img.color = img.color.A(baseA * breathe * raysAlpha);
                if (!calm) img.rectTransform.localEulerAngles = new Vector3(0f, 0f, angle + Mathf.Sin(t * 0.13f + seed) * 2.2f);
            }

            UpdateSnow(t, dt);
            UpdateBubbles(t, dt);

            // mist crawls
            for (int i = 0; i < fogs.Length; i++)
            {
                Rect r = fogs[i].uvRect;
                r.x = (t * (i == 0 ? 0.006f : -0.009f)) % 1f;
                r.width = i == 0 ? 1.2f : 0.9f;
                fogs[i].uvRect = r;
            }

            // film grain: a new noise offset every frame
            grain.uvRect = new Rect(Random.value, Random.value, 1.6f, 0.9f);

            if (t >= nextPing)
            {
                nextPing = t + Random.Range(7f, 10f);
                Ping();
            }
        }

        void UpdateSnow(float t, float dt)
        {
            float hw = RefW * 0.55f, hh = RefH * 0.55f;
            for (int i = 0; i < flakes.Count; i++)
            {
                Flake f = flakes[i];
                Vector2 v = f.vel;
                if (snowSpeed > 1.05f)
                    v = new Vector2(v.x * 0.4f, Mathf.Abs(v.y) * 6f * f.depth + 40f * f.depth) * snowSpeed;   // diving: the snow rushes up
                f.pos += v * dt + new Vector2(Mathf.Sin(t * 0.7f + f.phase) * 4f * f.depth * dt, 0f);
                if (f.pos.y < -hh) f.pos.y += hh * 2f;
                if (f.pos.y > hh) f.pos.y -= hh * 2f;
                if (f.pos.x < -hw) f.pos.x += hw * 2f;
                if (f.pos.x > hw) f.pos.x -= hw * 2f;
                f.rt.anchoredPosition = f.pos * (1f + 0.04f * f.depth);
                float tw = 0.75f + 0.25f * Mathf.Sin(t * 1.3f + f.phase);
                f.img.color = new Color(0.78f, 0.88f, 0.9f, f.a * tw);
                if (snowSpeed > 1.05f)
                    f.rt.sizeDelta = new Vector2(f.size, f.size * Mathf.Lerp(1f, 3.5f, (snowSpeed - 1f) / 3.5f * f.depth));
                flakes[i] = f;
            }
        }

        void UpdateBubbles(float t, float dt)
        {
            if (t >= nextBubble && cfg.bubbleSources.Length > 0)
            {
                nextBubble = t + Random.Range(0.18f, 0.55f) / Mathf.Max(0.2f, bubbleRate);
                Vector2 src = cfg.bubbleSources[Random.Range(0, cfg.bubbleSources.Length)];
                int n = Random.Range(1, 4);
                for (int k = 0; k < n; k++)
                    SpawnBubble(ArtLocal(src) + new Vector2(Random.Range(-18f, 18f), Random.Range(-6f, 6f)));
            }
            for (int i = bubbles.Count - 1; i >= 0; i--)
            {
                Bubble b = bubbles[i];
                b.life += dt;
                b.vy += 14f * dt;
                b.pos += new Vector2(Mathf.Sin(t * 5f + b.phase) * 12f * dt, b.vy * dt);
                b.rt.anchoredPosition = b.pos;
                float a = Mathf.Clamp01(b.life * 4f) * Mathf.Clamp01(1f - b.life / 3.2f) * 0.55f;
                b.img.color = new Color(0.75f, 0.9f, 0.95f, a);
                b.rt.localScale = Vector3.one * (1f + b.life * 0.25f);
                if (b.life > 3.2f)
                {
                    b.rt.gameObject.SetActive(false);
                    bubblePool.Push(b.rt);
                    bubbles.RemoveAt(i);
                    continue;
                }
                bubbles[i] = b;
            }
        }

        void SpawnBubble(Vector2 at)
        {
            RectTransform rt;
            RawImage img;
            if (bubblePool.Count > 0)
            {
                rt = bubblePool.Pop();
                rt.gameObject.SetActive(true);
                img = rt.GetComponent<RawImage>();
            }
            else
            {
                img = Img("Bubble", art, bubbleTex, Vector2.one, Color.clear);
                rt = img.rectTransform;
            }
            float s = Random.Range(5f, 13f);
            rt.sizeDelta = Vector2.one * s;
            bubbles.Add(new Bubble { rt = rt, img = img, pos = at, vy = Random.Range(18f, 40f), phase = Random.value * 10f, size = s });
        }

        void Ping()
        {
            Pinged?.Invoke();
            if (calm) return;
            Vector2 mid = Vector2.zero;
            foreach (Vector2 uv in cfg.windowLights) mid += uv;
            mid /= Mathf.Max(1, cfg.windowLights.Length);
            var ring = Img("SonarRing", art, ringTex, Vector2.one * 40f, new Color(0.55f, 0.95f, 0.8f, 0.09f), true);
            ring.rectTransform.anchoredPosition = ArtLocal(mid);
            ring.rectTransform.DOSizeDelta(Vector2.one * 2600f, 4.5f).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(ring.gameObject);
            ring.DOFade(0f, 4.5f).SetEase(Ease.InQuad).SetUpdate(true).SetLink(ring.gameObject)
                .OnComplete(() => Destroy(ring.gameObject));
        }

        // ------------------------------------------------------------------ textures (made once)

        void MakeTextures()
        {
            dotTex = Radial(32, 2.2f, "MenuDot");
            glowTex = Radial(128, 1.6f, "MenuGlow");
            ringTex = Ring(256, 0.95f, 0.02f, "MenuRing");
            bubbleTex = Ring(32, 0.78f, 0.16f, "MenuBubble");
            vignetteTex = Vignette(256);
            grainTex = Noise(256, "MenuGrain");
            fogTex = Fog(256, 128);
            rayTex = Ray(64, 256);
        }

        void OnDestroy()
        {
            foreach (Texture2D t in new[] { dotTex, glowTex, ringTex, bubbleTex, vignetteTex, grainTex, fogTex, rayTex })
                if (t != null) Destroy(t);
        }

        static Texture2D New(int w, int h, string name, TextureWrapMode wrap = TextureWrapMode.Clamp) =>
            new Texture2D(w, h, TextureFormat.RGBA32, false) { name = name, wrapMode = wrap, filterMode = FilterMode.Bilinear };

        static Texture2D Radial(int n, float power, string name)
        {
            Texture2D t = New(n, n, name);
            var px = new Color32[n * n];
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Clamp01(Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c);
                    float a = Mathf.Pow(1f - d, power);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D Ring(int n, float radius, float width, string name)
        {
            Texture2D t = New(n, n, name);
            var px = new Color32[n * n];
            float c = (n - 1) * 0.5f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                    float a = Mathf.Exp(-Mathf.Pow((d - radius) / width, 2f));
                    // a bubble's highlight: brighter on the upper left
                    if (n <= 64) a = Mathf.Max(a, 0.9f * Mathf.Exp(-(Mathf.Pow((x - c * 0.6f) / (c * 0.2f), 2f) + Mathf.Pow((y - c * 1.35f) / (c * 0.2f), 2f))));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D Vignette(int n)
        {
            Texture2D t = New(n, n, "MenuVignette");
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = x / (n - 1f) * 2f - 1f, v = y / (n - 1f) * 2f - 1f;
                    float d = Mathf.Sqrt(u * u * 0.8f + v * v);
                    float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.45f, d)) * 0.85f;
                    a = Mathf.Max(a, Mathf.InverseLerp(0.25f, 1f, -u) * 0.35f);   // a darker left side for the panel
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D Noise(int n, string name)
        {
            Texture2D t = New(n, n, name, TextureWrapMode.Repeat);
            t.filterMode = FilterMode.Point;
            var px = new Color32[n * n];
            var rng = new System.Random(7);
            for (int i = 0; i < px.Length; i++)
            {
                byte v = (byte)rng.Next(0, 256);
                px[i] = new Color32(v, v, v, (byte)(255 - v));   // dark specks and light specks
            }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D Fog(int w, int h)
        {
            Texture2D t = New(w, h, "MenuFog", TextureWrapMode.Repeat);
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    // tileable fbm along x (sampled on a circle), soft fall-off upward
                    float ang = x / (float)w * Mathf.PI * 2f;
                    float n = 0f, amp = 0.5f, f = 1.6f;
                    for (int o = 0; o < 4; o++)
                    {
                        n += amp * Mathf.PerlinNoise(Mathf.Cos(ang) * f + 10f, Mathf.Sin(ang) * f + y / (float)h * f * 0.9f);
                        amp *= 0.5f;
                        f *= 2.1f;
                    }
                    float fall = Mathf.Pow(1f - y / (h - 1f), 1.6f);
                    float a = Mathf.Clamp01((n - 0.25f) * 1.6f) * fall;
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D Ray(int w, int h)
        {
            Texture2D t = New(w, h, "MenuRay");
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float u = x / (w - 1f) * 2f - 1f, v = y / (h - 1f);
                    float a = Mathf.Exp(-u * u * 3.2f) * Mathf.SmoothStep(0f, 1f, v) * Mathf.SmoothStep(1f, 0.85f, v);
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }
    }
}
