using System;
using System.Linq;
using System.Runtime.InteropServices;
using Mirror;
using Mirror.FizzySteam;
using Steamworks;
using UnityEngine;

namespace UnderPressure.Multiplayer
{
    /// <summary>
    /// Starts Steam when the game starts, runs its callbacks every frame and shuts it down at the end. Without a
    /// Steam client (or with <see cref="SteamSettings.useSteam"/> off, or the <c>-nosteam</c> switch) it stays off
    /// and the game hosts and joins over IP (KCP). Ported from Solark-Pirate.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    public sealed class SteamBootstrap : MonoBehaviour
    {
        /// <summary>Command-line switch that keeps Steam off (local two-instance tests over KCP).</summary>
        public const string NoSteamArgument = "-nosteam";

        /// <summary>True while Steam is running for this game.</summary>
        public static bool Ready { get; private set; }

        /// <summary>One line for the overlay: who is signed in, or why Steam is off.</summary>
        public static string Status { get; private set; } = "Steam kapalı";

        /// <summary>True while the Steam overlay (Shift+Tab) is open; the game takes no input then.</summary>
        public static bool OverlayOpen { get; private set; }

        /// <summary>True when Steam can draw its overlay over this game.</summary>
        public static bool OverlayAvailable => Ready && SteamUtils.IsOverlayEnabled();

        static SteamBootstrap instance;

        Callback<GameOverlayActivated_t> overlay;
        CursorLockMode lockBeforeOverlay;
        bool cursorBeforeOverlay;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            if (instance != null)
                return;
            Ready = false;
            OverlayOpen = false;
            if (!SteamSettings.Active.useSteam)
            {
                Status = "Steam kapalı (ayarlar)";
                return;
            }
            if (Environment.GetCommandLineArgs().Any(a => string.Equals(a, NoSteamArgument, StringComparison.OrdinalIgnoreCase)))
            {
                Status = "Steam kapalı (-nosteam)";
                return;
            }

            var go = new GameObject("Steam (runtime)");
            DontDestroyOnLoad(go);
            go.AddComponent<SteamBootstrap>();
            go.AddComponent<SteamLobby>();
        }

        void Awake()
        {
            instance = this;
            try
            {
                if (!Packsize.Test())
                    Debug.LogError("[Steam] Steamworks.NET was built for another platform (Packsize test failed).");
                if (!DllCheck.Test())
                    Debug.LogError("[Steam] The steam_api DLL is not the version Steamworks.NET expects.");

                uint appId = SteamSettings.Active.appId;
                // With a real app, a build started outside Steam is relaunched through it. Not with the test app:
                // Steam would start Spacewar itself instead of this game.
                if (!Application.isEditor && appId != 480 && SteamAPI.RestartAppIfNecessary(new AppId_t(appId)))
                {
                    Application.Quit();
                    return;
                }

                Ready = SteamAPI.Init();
            }
            catch (DllNotFoundException e)
            {
                Debug.LogWarning("[Steam] steam_api64.dll was not found, Steam stays off: " + e.Message);
                Ready = false;
            }

            if (Ready)
            {
                TuneNetworking();
                overlay = Callback<GameOverlayActivated_t>.Create(OnOverlay);
            }
            Status = Ready ? "Steam: " + SteamFriends.GetPersonaName() : "Steam çalışmıyor (IP modu)";
            Debug.Log("[Steam] " + (Ready
                ? $"started as {SteamFriends.GetPersonaName()} ({SteamUser.GetSteamID()}), app {SteamUtils.GetAppID()}"
                : "not started: no Steam client, or no steam_appid.txt"));
        }

        // While the overlay is open the cursor is free and the game takes no input; closed, it goes back as it was.
        void OnOverlay(GameOverlayActivated_t state)
        {
            bool open = state.m_bActive != 0;
            if (open == OverlayOpen)
                return;
            OverlayOpen = open;
            if (open)
            {
                lockBeforeOverlay = Cursor.lockState;
                cursorBeforeOverlay = Cursor.visible;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = lockBeforeOverlay;
                Cursor.visible = cursorBeforeOverlay;
            }
        }

        void Update()
        {
            if (!Ready)
                return;
            SteamAPI.RunCallbacks();
            LogConnections();
        }

        /// <summary>The most Steam sends on a connection (both ends), bytes a second.</summary>
        public const int SendRate = 1024 * 1024;

        /// <summary>The least Steam assumes it may send, bytes a second (its default).</summary>
        public const int SendRateMin = 256 * 1024;

        /// <summary>How many bytes may wait to go on a connection before a send is refused.</summary>
        public const int SendBuffer = 4 * 1024 * 1024;

        // Steam's defaults (256 KB/s, 512 KB queue) made joins queue for seconds in Solark; past the queue a
        // reliable send is refused and lost. 1 MB/s is only used while there is that much to send.
        static void TuneNetworking()
        {
            bool rate = SetGlobal(ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_SendRateMin, SendRateMin)
                        & SetGlobal(ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_SendRateMax, SendRate);
            bool buffer = SetGlobal(ESteamNetworkingConfigValue.k_ESteamNetworkingConfig_SendBufferSize, SendBuffer);
            Debug.Log($"[SteamNet] send rate {SendRateMin / 1024}-{SendRate / 1024} KB/s {(rate ? "set" : "NOT set")}, send buffer {SendBuffer / 1024} KB {(buffer ? "set" : "NOT set")}");
        }

        static bool SetGlobal(ESteamNetworkingConfigValue key, int value)
        {
            GCHandle pinned = GCHandle.Alloc(value, GCHandleType.Pinned);
            try
            {
                return SteamNetworkingUtils.SetConfigValue(key, ESteamNetworkingConfigScope.k_ESteamNetworkingConfig_Global, IntPtr.Zero,
                    ESteamNetworkingConfigDataType.k_ESteamNetworkingConfig_Int32, pinned.AddrOfPinnedObject());
            }
            finally
            {
                pinned.Free();
            }
        }

        const float StatusEvery = 2f;
        float nextStatus;

        // Every 2 s while playing over Steam: each connection's ping and quality in Player.log ([SteamNet]).
        void LogConnections()
        {
            if (Time.unscaledTime < nextStatus || !(Transport.active is FizzySteamworks) || !(NetworkServer.active || NetworkClient.active))
                return;
            nextStatus = Time.unscaledTime + StatusEvery;
            string status = FizzySteamworks.ConnectionStatus();
            if (status != null)
                Debug.Log("[SteamNet] " + status);
        }

        void OnDestroy()
        {
            if (instance != this)
                return;
            overlay?.Dispose();
            OverlayOpen = false;
            if (Ready)
                SteamAPI.Shutdown();
            Ready = false;
            instance = null;
        }
    }
}
