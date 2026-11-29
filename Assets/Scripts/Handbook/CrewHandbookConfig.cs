using System;
using UnityEngine;

namespace UnderPressure.Handbook
{
    /// <summary>
    /// Tuning and pages of the crew handbook (MAIN_GDD: Mürettebat el kitabı). The pages are filled from
    /// Source~/pages.json by BuildCrewManual (running it again overwrites the page list, not the tuning).
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Crew Handbook", fileName = "CrewHandbookConfig")]
    public sealed class CrewHandbookConfig : ScriptableObject
    {
        [Serializable]
        public struct Page
        {
            [Tooltip("The page art: paper, title, text and still pictures.")]
            public Texture2D image;
            [Tooltip("Sprite sheet of a GIF (frames left to right, top to bottom), or none.")]
            public Texture2D gifSheet;
            public int columns;
            public int rows;
            public int frames;
            public float framesPerSecond;
            [Tooltip("Where the GIF sits on the page, 0..1, origin bottom-left.")]
            public Rect gifRect;
        }

        public Page[] pages = Array.Empty<Page>();

        [Header("Use")]
        [Tooltip("Farthest the crosshair reaches the book and its arrows, metres.")]
        public float reach = 2.2f;
        [Tooltip("Name above the crosshair on the closed book.")]
        public string bookLabel = "EL KİTABI";
        public string previousLabel = "ÖNCEKİ SAYFA";
        public string nextLabel = "SONRAKİ SAYFA";

        [Header("Motion")]
        public float openSeconds = 0.7f;
        public float turnSeconds = 0.75f;
        [Tooltip("How far a turning page's outer edge trails its gutter side (0 = stiff).")]
        [Range(0f, 1f)] public float curlLag = 0.34f;
        [Tooltip("Extra trail of the far corner, so the near corner leads.")]
        [Range(0f, 0.5f)] public float curlSkew = 0.12f;

        [Header("Arrows")]
        [Tooltip("Faded red page arrows (MAIN_GDD).")]
        public Color arrowColor = new Color(0.64f, 0.38f, 0.37f, 1f);
        public Color arrowHoverColor = new Color(0.82f, 0.22f, 0.18f, 1f);
        [Tooltip("Arrow width and height on the page, metres.")]
        public Vector2 arrowSize = new Vector2(0.03f, 0.075f);
        [Tooltip("Arrow centre from the outer page edge, as a share of the page width (the strip the page art keeps free).")]
        [Range(0.02f, 0.2f)] public float arrowInset = 0.07f;
    }
}
