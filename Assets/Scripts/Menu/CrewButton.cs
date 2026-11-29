using DG.Tweening;
using UnderPressure.Interaction;
using UnityEngine;

namespace UnderPressure.Menu
{
    /// <summary>
    /// The crew push button on the aft door, under the volume wheels (MAIN_GDD › Oyuncular ve bağlantı, user 2026-11-29:
    /// one button, built like the torpedo fire button in another colour): aim and left-click; the cap sinks with a clack
    /// and the crew terminal opens (invite a friend / join a friend's boat, two tabs). The aim box sits on this object, as StationInteractor expects. Local only.
    /// </summary>
    public sealed class CrewButton : MonoBehaviour, IAimTarget
    {
        public CrewPanel.Mode mode;
        [Tooltip("Crosshair label; empty = by mode.")]
        public string label = "EKİP TERMİNALİ";
        public MainMenuConfig config;
        [Tooltip("The coloured cap that sinks when pressed.")]
        public Transform cap;
        public float reach = 2.4f;
        [Tooltip("How far the cap sinks, metres.")]
        public float travel = 0.006f;
        public AudioClip clickClip;

        Vector3 capRest;
        Renderer[] capRenderers = new Renderer[0];
        MaterialPropertyBlock block;
        Color capEmission;
        bool hovered;
        bool pulsing;
        UnderPressure.Tutorial.TutorialDirector tutorial;
        AudioSource source;

        void Awake()
        {
            if (config != null) CrewPanel.Config = config;
        }

        void Start()
        {
            if (cap != null)
            {
                capRest = cap.localPosition;
                capRenderers = cap.GetComponentsInChildren<Renderer>();
                if (capRenderers.Length > 0 && capRenderers[0].sharedMaterial != null && capRenderers[0].sharedMaterial.HasProperty("_EmissionColor"))
                    capEmission = capRenderers[0].sharedMaterial.GetColor("_EmissionColor");
            }
            block = new MaterialPropertyBlock();
            AimTriggerBox.Fit(transform, GetComponentsInChildren<MeshFilter>(), 0.03f);
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = 0.8f;
            source.maxDistance = 8f;
            // a networked scene object stays inactive until the server spawns it, so look among inactive ones too
            tutorial = FindAnyObjectByType<UnderPressure.Tutorial.TutorialDirector>(FindObjectsInactive.Include);
        }

        /// <summary>
        /// While the tutorial's invite lesson runs (the last one), the cap breathes brighter so the crew find it in the dark
        /// cabin (user, 2026-11-29). The lesson state is a SyncVar, so every peer sees the same glow.
        /// </summary>
        void Update()
        {
            bool lesson = tutorial != null && tutorial.active && tutorial.CurrentStep != null
                          && tutorial.CurrentStep.puzzle == UnderPressure.Tutorial.TutorialConfig.Puzzle.Invite;
            if (!lesson && !pulsing) return;
            pulsing = lesson;
            float k = hovered ? 3.5f : 1f;
            if (lesson)
                k = Mathf.Max(k, 2.5f + 3.5f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f)));   // 2.5x..6x, one breath every ~1.6 s
            SetGlow(k);
        }

        void SetGlow(float k)
        {
            foreach (Renderer r in capRenderers)
            {
                r.GetPropertyBlock(block);
                block.SetColor("_EmissionColor", capEmission * k);
                r.SetPropertyBlock(block);
            }
        }

        public bool CanAim => !CrewPanel.IsOpen;
        public float Reach => reach;
        public string Label => !string.IsNullOrEmpty(label) ? label : mode == CrewPanel.Mode.Invite ? "ARKADAŞ DAVET ET" : "OYUNA KATIL";
        public string Hint => null;

        public void SetHovered(bool on)
        {
            if (hovered == on) return;
            hovered = on;
            // the cap glows brighter under the crosshair
            if (!pulsing) SetGlow(on ? 3.5f : 1f);
        }

        public void Click()
        {
            if (cap != null)
            {
                cap.DOKill(true);
                // this object's forward points out of the door; the cap sinks the other way
                cap.localPosition = capRest;
                Transform parent = cap.parent;
                Vector3 restWorld = parent != null ? parent.TransformPoint(capRest) : capRest;
                Vector3 inWorld = restWorld - transform.forward * travel;
                Vector3 pressed = parent != null ? parent.InverseTransformPoint(inWorld) : inWorld;
                DOTween.Sequence().SetLink(cap.gameObject)
                    .Append(cap.DOLocalMove(pressed, 0.05f).SetEase(Ease.OutQuad))
                    .Append(cap.DOLocalMove(capRest, 0.18f).SetEase(Ease.OutBack, 2f));
            }
            if (clickClip != null) source.PlayOneShot(clickClip, 0.8f);
            CrewPanel.Open(mode);
        }
    }
}
