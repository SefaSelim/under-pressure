using System;
using System.Linq;
using Mirror;
using Mirror.FizzySteam;
using UnityEngine;

namespace UnderPressure.Multiplayer
{
    /// <summary>
    /// The game's Mirror manager. Two players, one scene (the cabin), no online/offline scenes.
    /// </summary>
    /// <remarks>
    /// The game opens straight into the cabin and hosts at once: over Steam (FizzySteamworks + a Steam lobby a
    /// friend is invited to) when Steam runs, otherwise over IP (KCP). Accepting a friend's invite closes this host
    /// and joins theirs (<see cref="SteamLobby"/>). A client that loses its host, or a join that fails, hosts again
    /// after <see cref="RehostDelay"/> so nobody is left without a cabin.
    /// Dev switch: <c>-connect &lt;ip&gt;</c> joins that address over KCP instead of hosting (local two-instance tests,
    /// together with <c>-nosteam</c>).
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class UPNetworkManager : NetworkManager
    {
        public const string ConnectArgument = "-connect";
        public const float RehostDelay = 1f;

        /// <summary>The manager in the scene.</summary>
        public static UPNetworkManager Instance => singleton as UPNetworkManager;

        [Tooltip("Host as soon as the scene starts (the game has no menu).")]
        public bool autoHost = true;

        Transport ipTransport;
        FizzySteamworks steamTransport;
        float rehostAt = -1f;

        public override void Awake()
        {
            maxConnections = 2;
            base.Awake();
        }

        public override void Start()
        {
            base.Start();
            if (singleton != this)
                return; // the copy in a reloaded scene (restart): the kept manager already runs
            string ip = ArgumentValue(ConnectArgument);
            if (!string.IsNullOrEmpty(ip))
            {
                UseSteamTransport(false);
                networkAddress = ip;
                Debug.Log($"[Net] {ConnectArgument} {ip}: joining over IP");
                StartClient();
                return;
            }
            // Started by Steam from an invite: SteamLobby joins the friend; hosting first would only race it.
            if (SteamBootstrap.Ready && SteamLobby.LaunchedFromInvite && !Menu.GameFlow.CameFromMenu)
                return;
            // A friend's invite accepted on the main menu: join it instead of hosting (MAIN_GDD › Ana menü).
            if (Menu.GameFlow.PendingInviteLobby != 0 && SteamLobby.Instance != null)
            {
                var lobby = new Steamworks.CSteamID(Menu.GameFlow.PendingInviteLobby);
                Menu.GameFlow.PendingInviteLobby = 0;
                SteamLobby.Instance.JoinFromInvite(lobby);
                return;
            }
            // The opening intro plays first (MAIN_GDD › Açılış introsu); the cabin goes live when it ends.
            if (autoHost && !Intro.IntroDirector.DeferHost(HostNow))
                HostNow();
        }

        public override void Update()
        {
            base.Update();
            if (singleton != this)
                return;
            if (rehostAt > 0f && Time.unscaledTime >= rehostAt)
            {
                rehostAt = -1f;
                HostNow();
            }
        }

        /// <summary>Hosts over Steam when it runs, else over IP. Does nothing while already hosting or connected.</summary>
        public void HostNow()
        {
            if (NetworkServer.active || NetworkClient.active)
                return;
            if (SteamBootstrap.Ready && SteamLobby.Instance != null)
            {
                if (SteamLobby.Host(out string error))
                {
                    Debug.Log("[Net] hosting over Steam");
                    return;
                }
                Debug.LogWarning("[Net] Steam host failed, hosting over IP: " + error);
            }
            UseSteamTransport(false);
            try
            {
                StartHost();
            }
            catch (Exception e)
            {
                // A busy port is expected when two copies run on one PC: a warning, not an error (no Error Pause).
                Debug.LogWarning("[Net] host over IP failed: " + e.Message);
            }
            if (NetworkServer.active)
            {
                Debug.Log("[Net] hosting over IP");
                return;
            }
            // A failed StartHost (port in use: another copy on this PC) can leave the server half initialised;
            // reset the static state so a later StartClient / StartHost starts clean. (StopHost would throw here:
            // there is no local connection.)
            Debug.Log("[Net] could not host over IP (port in use?)");
            NetworkServer.Shutdown();
            if (NetworkClient.active)
                NetworkClient.Shutdown();
        }

        /// <summary>Hosts again shortly (a join failed or the host was lost).</summary>
        public void ScheduleRehost()
        {
            if (autoHost)
                rehostAt = Time.unscaledTime + RehostDelay;
        }

        /// <summary>Closes this peer's host or connection so it can join a friend's room.</summary>
        public void StopForJoin()
        {
            rehostAt = -1f;
            if (NetworkServer.active && NetworkClient.isConnected)
                StopHost();
            else if (NetworkServer.active)
                StopServer();
            else if (NetworkClient.active)
                ForceStopClient();
        }

        /// <summary>
        /// Stops a client, also one still connecting: if the transport has not reported the disconnect yet, the
        /// client is shut down here so a new StartClient or StartHost is not refused as "already started".
        /// </summary>
        public void ForceStopClient()
        {
            if (!NetworkClient.active || NetworkServer.active)
                return;
            StopClient();
            if (NetworkClient.active)
            {
                Debug.Log("[Net] client still connecting, shutting it down");
                NetworkClient.Shutdown();
            }
        }

        /// <summary>Switches between the IP transport (KCP) and FizzySteamworks. Only while nothing is running.</summary>
        public void UseSteamTransport(bool steam)
        {
            if (NetworkServer.active || NetworkClient.active)
                return;
            if (ipTransport == null && !(transport is FizzySteamworks))
                ipTransport = transport;
            if (steam)
            {
                if (steamTransport == null)
                {
                    steamTransport = GetComponent<FizzySteamworks>();
                    // Added only now that Steam runs: it asks Steam for relay access as soon as it is enabled.
                    if (steamTransport == null)
                        steamTransport = gameObject.AddComponent<FizzySteamworks>();
                }
                steamTransport.enabled = true;
                transport = steamTransport;
            }
            else
            {
                if (steamTransport != null)
                    steamTransport.enabled = false;
                if (ipTransport != null)
                    transport = ipTransport;
            }
            Transport.active = transport;
        }

        // ServerChangeScene (the oxygen burst restarts the game by reloading the cabin) leaves the static
        // networkSceneName set; a client joining later would then be told to load the scene again after it already
        // spawned, and get a second player. There is only one scene: forget the name once the reload is done.
        public override void OnServerSceneChanged(string sceneName)
        {
            base.OnServerSceneChanged(sceneName);
            networkSceneName = "";
        }

        // The host takes the first start position (by name), the friend the second.
        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            Transform start = SpawnFor(conn);
            GameObject player = start != null
                ? Instantiate(playerPrefab, start.position, start.rotation)
                : Instantiate(playerPrefab);
            player.name = $"{playerPrefab.name} [connId={conn.connectionId}]";
            NetworkServer.AddPlayerForConnection(conn, player);
        }

        static Transform SpawnFor(NetworkConnectionToClient conn)
        {
            var starts = startPositions.Where(t => t != null).OrderBy(t => t.name, StringComparer.Ordinal).ToList();
            if (starts.Count == 0)
                return null;
            int index = conn is LocalConnectionToClient ? 0 : 1;
            return starts[Mathf.Min(index, starts.Count - 1)];
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            Menu.GameFlow.RegisterClient();   // the server's "the game is over" message
        }

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            if (Menu.GameFlow.Returning)
                return;   // we are leaving for the menu ourselves
            // A pure client lost its host (or never reached it): back to the main menu (MAIN_GDD › Ana menü; it used to
            // host alone). A join from an invite that failed rehosts as before (SteamLobby).
            if (!NetworkServer.active && !SteamLobby.Joining)
            {
                Debug.Log("[Net] disconnected from host: back to the main menu");
                Menu.GameFlow.ReturnToMenu(Menu.ReturnReason.ConnectionLost);
            }
        }

        public override void OnStopHost()
        {
            base.OnStopHost();
            if (!SteamLobby.Joining)
                SteamLobby.Leave();
        }

        static string ArgumentValue(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
                    return args[i + 1];
            return null;
        }
    }
}
