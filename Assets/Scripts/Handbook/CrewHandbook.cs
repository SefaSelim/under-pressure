using System.Collections.Generic;
using UnderPressure.Interaction;
using UnderPressure.Handbook.Logic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Handbook
{
    /// <summary>
    /// The crew handbook on the manual desk's shelf (MAIN_GDD: Mürettebat el kitabı). Crosshair on the book and E:
    /// the cover swings open onto two pages; E again closes it. Faded red arrows in the pages' outer margins are
    /// clicked with the crosshair to turn the page, which bends over like paper. The book keeps its place when closed.
    /// Local only: each player opens and reads their own view of it.
    /// </summary>
    /// <remarks>
    /// States: closed → (E) opening → open → (arrow) turning → open → (E) closing → closed. E while opening or closing
    /// turns the cover around; E while turning finishes the turn at once and closes. The open amount and the turn
    /// progress are the whole state. Aiming and left clicks come from <see cref="Radio.StationInteractor"/>.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class CrewHandbook : MonoBehaviour, IAimTarget
    {
        public CrewHandbookConfig config;

        [Header("Built by BuildCrewManual")]
        [Tooltip("Swings the front board and the left half of the pages: local Z 0 → 180.")]
        public Transform coverHinge;
        public Transform spine;
        public Material pageMaterial;
        public Material arrowMaterial;
        [Tooltip("Gutter at the near edge, at the height of the open pages (local).")]
        public Vector3 pageOrigin;
        [Tooltip("Page width (gutter to outer edge) and depth, metres.")]
        public Vector2 pageSize = new Vector2(0.42f, 0.42f);
        public float gutter = 0.001f;
        [Tooltip("Spine height as a share of its closed height once the book lies open.")]
        public float spineOpenScale = 0.14f;

        const float PageLift = 0.0006f, LeafLift = 0.0016f, ArrowLift = 0.0011f;

        HandbookSheet leftSheet, rightSheet, leafSheet;
        HandbookFace leftPage, rightPage, leafFront, leafBack;
        HandbookArrow previous, next;
        readonly List<MeshFilter> body = new List<MeshFilter>();
        bool wantOpen, hovered;
        float openAmount, turnProgress;
        int spread, turnStep;           // turnStep: 0 = no page in the air

        int PageCount => config != null ? config.pages.Length : 0;
        bool FullyOpen => wantOpen && openAmount >= 1f;
        bool Aimed => hovered || (previous != null && previous.Hovered) || (next != null && next.Hovered);

        void Start()
        {
            if (config == null || coverHinge == null || pageMaterial == null || arrowMaterial == null)
            {
                Debug.LogError("[Handbook] config, cover hinge or materials are missing: run BuildCrewManual.", this);
                enabled = false;
                return;
            }
            GetComponentsInChildren(body);          // the book itself, before any page exists

            leftSheet = Sheet();
            rightSheet = Sheet();
            leafSheet = Sheet();
            leftSheet.Flat(true);
            rightSheet.Flat(false);

            rightPage = new HandbookFace("Page_Right", transform, pageMaterial, false, PageLift);
            leafFront = new HandbookFace("Leaf_Front", transform, pageMaterial, false, LeafLift);
            leafBack = new HandbookFace("Leaf_Back", transform, pageMaterial, true, LeafLift);
            // The left page rides on the cover: its object hangs on the hinge so that, with the cover open, its own
            // space is the book's space (its mesh is written like the others).
            leftPage = new HandbookFace("Page_Left", transform, pageMaterial, true, PageLift);
            Quaternion closed = coverHinge.localRotation;
            coverHinge.localRotation = Quaternion.Euler(0f, 0f, 180f);
            leftPage.Transform.SetParent(coverHinge, true);
            coverHinge.localRotation = closed;

            previous = Arrow(-1);
            next = Arrow(1);
            ShowSpread();
            Pose();
            FitAimBox();
        }

        HandbookSheet Sheet() => new HandbookSheet(pageOrigin, gutter, pageSize.x, pageSize.y);

        HandbookArrow Arrow(int step)
        {
            var go = new GameObject(step < 0 ? "Arrow_Previous" : "Arrow_Next");
            go.transform.SetParent(transform, false);
            float fromGutter = gutter + pageSize.x * (1f - config.arrowInset);
            go.transform.localPosition = pageOrigin + new Vector3(step * fromGutter, ArrowLift, pageSize.y * 0.5f);
            var arrow = go.AddComponent<HandbookArrow>();
            arrow.Build(this, step, arrowMaterial);
            return arrow;
        }

        void Update()
        {
            Keyboard kb = Keyboard.current;
            // StationInteractor drops the hover whenever gameplay input is blocked, so aiming implies input is live.
            if (kb != null && Aimed && kb.eKey.wasPressedThisFrame)
                Toggle();

            bool moved = false;
            float target = wantOpen ? 1f : 0f;
            if (openAmount != target)
            {
                openAmount = Mathf.MoveTowards(openAmount, target, Time.deltaTime / Mathf.Max(0.01f, config.openSeconds));
                moved = true;
                if (openAmount == target)
                {
                    Pose();
                    FitAimBox();
                }
            }
            if (turnStep != 0)
            {
                turnProgress += Time.deltaTime / Mathf.Max(0.01f, config.turnSeconds);
                if (turnProgress >= 1f)
                    FinishTurn();
                else
                    BendLeaf();
                moved = true;
            }
            if (moved)
                Pose();

            if (openAmount > 0f)
            {
                double now = Time.timeAsDouble;
                leftPage.Animate(now);
                rightPage.Animate(now);
                if (turnStep != 0)
                {
                    leafFront.Animate(now);
                    leafBack.Animate(now);
                }
            }
        }

        /// <summary>E on the book.</summary>
        public void Toggle()
        {
            wantOpen = !wantOpen;
            if (!wantOpen && turnStep != 0)
                FinishTurn();
            Pose();
        }

        public bool CanTurn(int step) => FullyOpen && turnStep == 0 && HandbookSpreads.CanTurn(spread, step, PageCount);

        /// <summary>An arrow was clicked: lift a page and take it over to the other side.</summary>
        public void Turn(int step)
        {
            if (!CanTurn(step))
                return;
            int to = spread + step;
            turnStep = step;
            turnProgress = 0f;
            if (step > 0)
            {
                // The right page lifts: its back carries the new left page; the new right page is under it.
                leafFront.SetPage(PageAt(HandbookSpreads.Right(spread, PageCount)));
                leafBack.SetPage(PageAt(HandbookSpreads.Left(to, PageCount)));
                rightPage.SetPage(PageAt(HandbookSpreads.Right(to, PageCount)));
            }
            else
            {
                leafBack.SetPage(PageAt(HandbookSpreads.Left(spread, PageCount)));
                leafFront.SetPage(PageAt(HandbookSpreads.Right(to, PageCount)));
                leftPage.SetPage(PageAt(HandbookSpreads.Left(to, PageCount)));
            }
            rightPage.Rebuild(rightSheet);
            leftPage.Rebuild(leftSheet);
            BendLeaf();
            Pose();
        }

        void FinishTurn()
        {
            spread += turnStep;
            turnStep = 0;
            ShowSpread();
            Pose();
        }

        CrewHandbookConfig.Page? PageAt(int index) => index >= 0 ? config.pages[index] : (CrewHandbookConfig.Page?)null;

        void ShowSpread()
        {
            leftPage.SetPage(PageAt(HandbookSpreads.Left(spread, PageCount)));
            rightPage.SetPage(PageAt(HandbookSpreads.Right(spread, PageCount)));
            rightPage.Rebuild(rightSheet);
            leftPage.Rebuild(leftSheet);
        }

        void BendLeaf()
        {
            leafSheet.Turn(Mathf.Clamp01(turnProgress), turnStep < 0, config.curlLag, config.curlSkew);
            leafFront.Rebuild(leafSheet);
            leafBack.Rebuild(leafSheet);
        }

        /// <summary>Cover, spine, which pages and arrows show: from the open amount and the turn.</summary>
        void Pose()
        {
            float k = Mathf.SmoothStep(0f, 1f, openAmount);
            coverHinge.localRotation = Quaternion.Euler(0f, 0f, 180f * k);
            if (spine != null)
                spine.localScale = new Vector3(1f, Mathf.Lerp(1f, spineOpenScale, k), 1f);
            bool open = openAmount > 0f;
            leftPage.SetVisible(open);
            rightPage.SetVisible(open);
            leafFront.SetVisible(turnStep != 0);
            leafBack.SetVisible(turnStep != 0);
            // While a page is in the air the arrows already show what the coming pages offer.
            int shown = spread + turnStep;
            previous.Show(FullyOpen && HandbookSpreads.CanTurn(shown, -1, PageCount));
            next.Show(FullyOpen && HandbookSpreads.CanTurn(shown, 1, PageCount));
        }

        void FitAimBox() => AimTriggerBox.Fit(transform, body, 0.02f);

        void OnDestroy()
        {
            leftPage?.Dispose();
            rightPage?.Dispose();
            leafFront?.Dispose();
            leafBack?.Dispose();
        }

        // ------------------------------------------------------------------ IAimTarget (the book itself)

        public bool CanAim => enabled && config != null;
        public float Reach => config != null ? config.reach : 0f;
        /// <summary>Named while closed; nothing over the pages while it is read.</summary>
        public string Label => wantOpen || config == null ? null : config.bookLabel;
        public string Hint => null;
        public void SetHovered(bool on) => hovered = on;
        public void Click() { }
    }
}
