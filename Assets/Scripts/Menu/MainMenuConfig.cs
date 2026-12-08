using TMPro;
using UnityEngine;

namespace UnderPressure.Menu
{
    /// <summary>
    /// Look, fonts and sounds of the main menu (MAIN_GDD › Ana menü). Made and filled by the setup menu
    /// (Under Pressure/Setup/Main Menu); the menu builds everything else in code.
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Main Menu Config", fileName = "MainMenuConfig")]
    public sealed class MainMenuConfig : ScriptableObject
    {
        [Header("Key art")]
        public Texture2D keyArt;
        [Tooltip("Warm lights in the key art (UV, origin bottom-left): the sail windows and the lamp.")]
        public Vector2[] windowLights = { new Vector2(0.694f, 0.684f), new Vector2(0.717f, 0.684f), new Vector2(0.740f, 0.684f), new Vector2(0.761f, 0.677f) };
        public Vector2 lampLight = new Vector2(0.574f, 0.481f);
        [Tooltip("Where bubbles rise from (UV): hull vents, keel.")]
        public Vector2[] bubbleSources = { new Vector2(0.664f, 0.31f), new Vector2(0.62f, 0.30f), new Vector2(0.44f, 0.18f) };
        public Material additive;

        [Header("Operation dossier (lobby)")]
        [Tooltip("A real recon photo per operation (KAÇIŞ, AV, BUZ ALTI). Empty = a sepia crop of the key art.")]
        public Texture2D[] operationPhotos = new Texture2D[3];

        [Header("Fonts")]
        public TMP_FontAsset titleFont;      // Black Ops One
        public TMP_FontAsset itemFont;       // Barlow Semi Condensed SemiBold
        public TMP_FontAsset boldFont;       // Barlow Semi Condensed Bold
        public TMP_FontAsset bodyFont;       // Barlow Semi Condensed Medium
        public TMP_FontAsset monoFont;       // PT Mono (Cyrillic)
        public TMP_FontAsset crtFont;        // VT323
        public TMP_FontAsset handFont;       // Caveat Brush

        [Header("Ambient bed (Music channel)")]
        public AudioClip bedLoop;
        public AudioClip waterLoop;
        public AudioClip[] creaks = new AudioClip[0];
        public AudioClip groan;

        [Header("Music (Music channel)")]
        [Tooltip("The main menu theme. Plays over the ambient bed, loops with a short breath between plays.")]
        public AudioClip music;
        [Range(0f, 1f)] public float musicVolume = 0.85f;
        [Tooltip("Seconds of silence at the head of the file that are skipped (the track starts at 3.5 s).")]
        public float musicStart = 3.3f;
        [Tooltip("Pause between the end of one play and the next (the bed carries the room).")]
        public float musicGap = 2.5f;
        [Tooltip("The ambient bed is lowered to this share while the music plays.")]
        [Range(0f, 1f)] public float bedUnderMusic = 0.6f;

        [Header("Credits")]
        public string[] team = { "Sefa Selim Tura", "Turan Akgün", "Mahmut Berk Yaman", "Serhat Can Bakır" };
        public string[] specialThanks = { "Alperen Türk" };   // shown under ÖZEL TEŞEKKÜRLER (replaced the third-party list, user 2026-11-29)
        public string[] fonts = { "Black Ops One", "Barlow Semi Condensed", "PT Mono", "VT323", "Caveat Brush" };
    }

    /// <summary>The menu's colours (UX spec: Soviet naval document in a dark control room).</summary>
    public static class MenuColors
    {
        public static readonly Color Ink = Hex(0x06161A);
        public static readonly Color Bone = Hex(0xE6DCC3);
        public static readonly Color BoneDim = Hex(0x8E9C95);
        public static readonly Color Disabled = Hex(0x4A5753);
        public static readonly Color Red = Hex(0xB8281E);
        public static readonly Color RedHot = Hex(0xE0412F);
        public static readonly Color Phosphor = Hex(0x7DE39A);
        public static readonly Color Brass = Hex(0xE3A24A);
        public static readonly Color Paper = Hex(0x16130E);

        public static Color Hex(int rgb, float a = 1f) =>
            new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);

        public static Color A(this Color c, float a) { c.a = a; return c; }
    }
}
