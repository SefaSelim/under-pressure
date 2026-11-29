using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnderPressure.Menu
{
    /// <summary>Why the game sent the player back to the main menu (shown as a short line on the menu).</summary>
    public enum ReturnReason : byte { None = 0, Left = 1, Sunk = 2, OxygenBurst = 3, ConnectionLost = 4, Victory = 5 }

    /// <summary>
    /// Moves between the main menu and the cabin (MAIN_GDD › Ana menü): OYNA loads the cabin (the intro plays, then the
    /// game hosts), the aft hatch's exit wheel and every ending come back to the menu. Coming back shuts the network
    /// down the way Mirror does on quit (client, server, statics), destroys the kept network manager and leaves the
    /// Steam room, so the next OYNA starts exactly like the first launch. An ending is sent by the server to every
    /// client (<see cref="EndGameMessage"/>) before the host stops; a client that loses its host goes back too.
    /// </summary>
    public static class GameFlow
    {
        public const string MenuScene = "MainMenu";
        public const string GameScene = "SampleScene";

        /// <summary>The reason of the last return, read (and cleared) by the menu for its toast.</summary>
        public static ReturnReason LastReturn { get; private set; }

        /// <summary>True while going back to the menu (a disconnect then is expected, not a lost host).</summary>
        public static bool Returning { get; private set; }

        /// <summary>Set when a Steam invite was accepted on the menu: the cabin loads and joins it instead of hosting.</summary>
        public static ulong PendingInviteLobby { get; set; }

        /// <summary>True when the cabin was loaded from the menu in this launch (false: started straight in the cabin, e.g. the Editor).</summary>
        public static bool CameFromMenu { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            LastReturn = ReturnReason.None;
            Returning = false;
            PendingInviteLobby = 0;
            CameFromMenu = false;
            registered = false;
        }

        public static bool InMenu => SceneManager.GetActiveScene().name == MenuScene;

        /// <summary>
        /// OYNA: loads the cabin. The intro plays every time the game is started from the menu (it is skippable); a
        /// join from an invite skips it (the friend's boat is already under way).
        /// </summary>
        public static void StartGame(bool joining = false)
        {
            Prepare(joining);
            SceneManager.LoadScene(GameScene);
        }

        static void Prepare(bool joining)
        {
            Returning = false;
            CameFromMenu = true;
            Intro.IntroDirector.AllowReplay(!joining);
            GameSettings.Save();
            Settings.AudioLevels.Save();
        }

        /// <summary>Takes this player back to the menu (the exit wheel, a lost host, an ending).</summary>
        public static void ReturnToMenu(ReturnReason reason)
        {
            if (Returning)
                return;
            Returning = true;
            LastReturn = reason;
            Debug.Log($"[Flow] back to the menu ({reason})");
            Multiplayer.SteamLobby.Leave();
            NetworkManager nm = NetworkManager.singleton;
            if (NetworkClient.isConnected || NetworkClient.active)
                NetworkClient.Disconnect();
            if (nm != null)
            {
                if (NetworkClient.active) nm.StopClient();
                if (NetworkServer.active) nm.StopServer();
            }
            NetworkManager.ResetStatics();
            if (nm != null)
                Object.Destroy(nm.gameObject);
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(MenuScene);
        }

        /// <summary>Reads (and clears) the reason of the last return.</summary>
        public static ReturnReason TakeReturnReason()
        {
            ReturnReason r = LastReturn;
            LastReturn = ReturnReason.None;
            Returning = false;
            return r;
        }

        // ------------------------------------------------------------------ endings (server)

        /// <summary>The game ended for everybody (MAIN_GDD: endings go to the menu): every client is told why, then the host follows.</summary>
        public struct EndGameMessage : NetworkMessage
        {
            public byte reason;
        }

        static bool registered;

        /// <summary>Registers the client handler (called when a client starts).</summary>
        public static void RegisterClient()
        {
            NetworkClient.ReplaceHandler<EndGameMessage>(OnEndGame, false);
            registered = true;
        }

        /// <summary>Server: ends the game for both players and sends everybody to the menu (replaces the old restart).</summary>
        public static void ServerEndGame(ReturnReason reason)
        {
            if (!NetworkServer.active)
                return;
            if (!registered)
                RegisterClient();
            Debug.Log($"[Flow] the game ended ({reason}): everybody goes back to the menu");
            NetworkServer.SendToAll(new EndGameMessage { reason = (byte)reason });
            // The host's own client receives the message too; a short delay lets the remote clients get it first.
            var go = new GameObject("EndGameDelay");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<EndGameDelay>().Begin(reason, 0.4f);
        }

        static void OnEndGame(EndGameMessage msg)
        {
            if (NetworkServer.active)
                return;   // the host leaves on its own timer (after the message has gone out)
            ReturnToMenu((ReturnReason)msg.reason);
        }

        sealed class EndGameDelay : MonoBehaviour
        {
            ReturnReason reason;
            float at;

            public void Begin(ReturnReason r, float delay)
            {
                reason = r;
                at = Time.unscaledTime + delay;
            }

            void Update()
            {
                if (Time.unscaledTime < at)
                    return;
                Destroy(gameObject);
                ReturnToMenu(reason);
            }
        }
    }
}
