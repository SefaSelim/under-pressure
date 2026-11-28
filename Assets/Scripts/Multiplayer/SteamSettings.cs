using Steamworks;
using UnityEngine;

namespace UnderPressure.Multiplayer
{
    /// <summary>
    /// How the game talks to Steam (<c>Assets/Resources/SteamSettings.asset</c>; defaults when it is missing).
    /// Ported from the team's Solark-Pirate project.
    /// </summary>
    /// <remarks>
    /// App ID 480 is Valve's free test app (Spacewar): the game runs as a "non-Steam game" next to a
    /// <c>steam_appid.txt</c> with 480, friends see "Spacewar", and an invite can only be accepted with the game
    /// already open. Change <see cref="appId"/> (and <c>steam_appid.txt</c>) once the game has its own app.
    /// </remarks>
    [CreateAssetMenu(menuName = "Under Pressure/Steam Settings", fileName = "SteamSettings")]
    public sealed class SteamSettings : ScriptableObject
    {
        [Tooltip("The Steam app the game runs as. 480 = Spacewar, Valve's test app.")]
        public uint appId = 480;

        [Tooltip("Start Steam at launch. Off: the game hosts and joins over IP (KCP) only.")]
        public bool useSteam = true;

        [Tooltip("Who can join a Steam room: friends only (invite or friends list), or invite only.")]
        public ELobbyType lobbyType = ELobbyType.k_ELobbyTypeFriendsOnly;

        [Tooltip("Written into every room and checked on joining, so a stray lobby of another Spacewar game is never joined.")]
        public string gameKey = "UnderPressure";

        static SteamSettings active;

        /// <summary>The settings asset, or the defaults.</summary>
        public static SteamSettings Active
        {
            get
            {
                if (active == null)
                {
                    active = Resources.Load<SteamSettings>("SteamSettings");
                    if (active == null)
                        active = CreateInstance<SteamSettings>();
                }
                return active;
            }
        }
    }
}
