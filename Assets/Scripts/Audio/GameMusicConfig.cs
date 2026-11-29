using UnityEngine;

namespace UnderPressure.Audio
{
    /// <summary>
    /// The in-game background music (MAIN_GDD › Ses ve ortam): the track's head, played once, and its loop body, cut on
    /// the beat so the seam cannot be heard (the body's last beat is crossfaded into the beat before the loop start).
    /// Lives at <c>Resources/Audio/UP_GameMusic.asset</c> (clips from <c>Assets/Audio/Game/</c>; tune it in its Inspector).
    /// </summary>
    [CreateAssetMenu(menuName = "Under Pressure/Game Music Config", fileName = "UP_GameMusic")]
    public sealed class GameMusicConfig : ScriptableObject
    {
        public const string ResourcePath = "Audio/UP_GameMusic";

        [Tooltip("The track from its start up to the loop point (plays once when the game starts).")]
        public AudioClip intro;
        [Tooltip("The loop body (loop start → loop end, the seam already crossfaded). Loops sample-accurately.")]
        public AudioClip loop;

        [Tooltip("Level on the Music channel: a calm bed under the cabin sounds, not in front of them.")]
        [Range(0f, 1f)] public float volume = 0.3f;
        [Tooltip("Seconds to rise when the game starts (after the opening).")]
        public float fadeIn = 6f;
        [Tooltip("Seconds to go away when an ending film begins.")]
        public float fadeOut = 2.5f;

        public static GameMusicConfig Load() => Resources.Load<GameMusicConfig>(ResourcePath);
    }
}
