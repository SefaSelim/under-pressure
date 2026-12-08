using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mirror;
using Mirror.FizzySteam;
using UnderPressure.Menu.Logic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace UnderPressure.Multiplayer
{
    /// <summary>
    /// The game's Mirror manager: a lobby of up to four players on the main menu, then a server-driven scene change
    /// into the game scene where every connection gets a player at its own start position
    /// (MAIN_GDD › Steam sürümü › Lobi ve bağlantı).
    /// </summary>
    /// <remarks>
    /// <para>The manager lives in the menu scene and is kept (DontDestroyOnLoad). OYNA hosts a lobby
    /// (<see cref="HostLobby"/>: over Steam with a Steam lobby friends are invited to, else over IP / KCP) without
    /// loading a scene. The server owns the roster (names, ready flags, ping), the start countdown and the chat, and
    /// sends them as messages (<see cref="LobbyStateMessage"/>, <see cref="LobbyCountdownMessage"/>,
    /// <see cref="ChatLineMessage"/>); clients only ask. The host's DALIŞ BAŞLAT (<see cref="ServerStartGame"/>)
    /// loads <see cref="Menu.GameFlow.GameScene"/> for everybody.</para>
    /// <para>Players are never auto-created: a client that has loaded the game scene asks with
    /// <see cref="RequestSpawnMessage"/>, so the first batch and a late joiner (allowed while the game runs; Mirror
    /// sends it the game scene on connect) take the same path. Each connection takes the lowest free start position
    /// (by name: Spawn_0..Spawn_3), freed when it leaves. A client leaving keeps the game going; the host leaving sends
    /// every client back to the menu (no host migration).</para>
    /// <para>Play pressed straight in a game scene (no menu, the Editor) hosts at once as before, with the game already
    /// running, so a scene can still be tested alone; only that case hosts again after a lost host or a failed join.
    /// Dev switch: <c>-connect &lt;ip&gt;</c> joins that address over KCP (local multi-instance tests, with
    /// <c>-nosteam</c>).</para>
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class UPNetworkManager : NetworkManager
    {
        public const string ConnectArgument = "-connect";
        public const float RehostDelay = 1f;

        /// <summary>Most players in a room, host included (MAIN_GDD: lobi en fazla 4 kişilik).</summary>
        public const int MaxPlayers = 4;

        /// <summary>Lobby message protocol; a client sending another value is refused. Raise it when a lobby message changes.</summary>
        public const int LobbyProtocol = 3;   // 2: operation pick + host progress in the lobby state; 3: voice carries the mic level, lobby voice

        public const int MaxNameLength = 24;
        public const int MaxChatLength = 120;
        public const int ChatHistoryLines = 30;

        // Chat and ready toggles: a token bucket per connection (3 at once, one more each second); the rest is dropped.
        const float BucketBurst = 3f;
        const float BucketRefillPerSecond = 1f;
        const float PingInterval = 1f;
        const float LogInterval = 2f;

        /// <summary>The manager in the scene.</summary>
        public static UPNetworkManager Instance => singleton as UPNetworkManager;

        [Tooltip("Host at once when a game scene is started straight (Play in the Editor without the menu). Never on the menu.")]
        public bool autoHost = true;

        Transport ipTransport;
        FizzySteamworks steamTransport;
        float rehostAt = -1f;
        bool leaving;   // this peer left the lobby on purpose: its disconnect is not a lost host

        /// <summary>True when this launch's manager started in a game scene without the menu (Play pressed straight in it).</summary>
        public static bool DirectPlay { get; private set; }

        public override void Awake()
        {
            ApplyLobbyConfig();
            base.Awake();
        }

        public override void OnValidate()
        {
            ApplyLobbyConfig();
            base.OnValidate();
        }

        // Fixed by code so the scene / prefab value cannot drift: four players, players only on RequestSpawnMessage.
        void ApplyLobbyConfig()
        {
            maxConnections = MaxPlayers;
            autoCreatePlayer = false;
        }

        public override void Start()
        {
            base.Start();
            if (singleton != this)
                return; // the copy in a loaded scene: the kept manager already runs
            bool inMenu = Menu.GameFlow.InMenu;
            DirectPlay = !inMenu && !Menu.GameFlow.CameFromMenu;

            string ip = ArgumentValue(ConnectArgument);
            if (!string.IsNullOrEmpty(ip))
            {
                Debug.Log($"[Net] {ConnectArgument} {ip}: joining over IP");
                JoinAddress(ip);
                return;
            }
            // An invite accepted before this manager existed, or during a game (it came back to the menu for it).
            if (Menu.GameFlow.PendingInviteLobby != 0 && SteamLobby.Instance != null && inMenu)
            {
                var lobby = new Steamworks.CSteamID(Menu.GameFlow.PendingInviteLobby);
                Menu.GameFlow.PendingInviteLobby = 0;
                SteamLobby.Instance.JoinFromInvite(lobby);
                return;
            }
            // The menu waits for OYNA (HostLobby) or an invite (SteamLobby joins a "+connect_lobby" launch itself).
            if (inMenu)
                return;
            // Started by Steam from an invite straight into a scene: SteamLobby joins; hosting first would race it.
            if (SteamBootstrap.Ready && SteamLobby.LaunchedFromInvite && !Menu.GameFlow.CameFromMenu)
                return;
            // Direct play: host now with the game already running (the jam's intro, if the scene has one, plays first).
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
            if (NetworkServer.active)
                ServerTickPing();
            if (diveLoadAt > 0f && Time.unscaledTime >= diveLoadAt)
            {
                diveLoadAt = -1f;
                if (NetworkServer.active && gameInProgress && !NetworkServer.isLoadingScene)
                    ServerChangeScene(serverGameScene);
            }
            TickSyncLoad();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // Dev only, until operations can be won: F11 on the host marks the running operation finished for the crew.
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.f11Key.wasPressedThisFrame && NetworkServer.active && gameInProgress && !DirectPlay)
                ServerOperationCompleted();
#endif
        }

        // ---------------------------------------------------------------- operations (MAIN_GDD › Operasyon seçimi)

        /// <summary>
        /// Host: picks the operation for the next dive. Only open ones (by the host's own save), only in the lobby. A
        /// change clears every crew member's HAZIR (they agreed to the old one) and stops a running countdown.
        /// </summary>
        public static bool ServerSelectOperation(int index)
        {
            UPNetworkManager manager = Instance;
            if (!NetworkServer.active || manager == null || manager.gameInProgress)
                return false;
            if (!OperationCatalog.IsUnlocked(manager.serverHostCompleted, index))
                return false;
            if (manager.serverOperation == index)
                return true;
            manager.serverOperation = index;
            for (int i = 0; i < manager.serverMembers.Count; i++)
            {
                LobbyMember m = manager.serverMembers[i];
                if (m.isHost || !m.isReady)
                    continue;
                m.isReady = false;
                manager.serverMembers[i] = m;
            }
            if (manager.serverCountdown)
            {
                manager.serverCountdown = false;
                manager.serverCountdownStart = 0d;
                manager.BroadcastCountdown();
            }
            manager.ServerSystemLine("Operasyon: " + OperationCatalog.Get(index).Name + " · herkes yeniden HAZIR olmalı");
            manager.BroadcastLobbyState();
            return true;
        }

        /// <summary>
        /// Server: the crew finished the running operation. Every connected player records it in their own save (user
        /// decision 2026-12-08), the host included. To be called by the operation's win when maps can be won.
        /// </summary>
        public static void ServerOperationCompleted()
        {
            UPNetworkManager manager = Instance;
            if (!NetworkServer.active || manager == null)
                return;
            int op = manager.serverOperation;
            Debug.Log($"[Net] operation {OperationCatalog.Get(op).Name} finished: recorded for the crew");
            NetworkServer.SendToAll(new OperationCompletedMessage { operation = op });
        }

        // The host's save changed (a finish, or an Editor command in the lobby): new locks; an unopened pick falls back.
        void OnHostProgressChanged()
        {
            if (!NetworkServer.active)
                return;
            serverHostCompleted = Menu.OperationProgress.Completed;
            if (!gameInProgress && !OperationCatalog.IsUnlocked(serverHostCompleted, serverOperation))
                serverOperation = OperationCatalog.DefaultPick(serverHostCompleted);
            BroadcastLobbyState();
        }

        void OnClientOperationCompleted(OperationCompletedMessage msg)
        {
            if (OperationCatalog.IsValid(msg.operation))
                Menu.OperationProgress.MarkCompleted(msg.operation);
        }

        // ---------------------------------------------------------------- scene loads (synchronous)
        // Mirror loads scenes with LoadSceneAsync. Going from the menu into SubmarineV2_Test that way crashed the
        // Editor twice (2026-12-08: a native crash in Unity's instance-change job used by the GPU Resident Drawer,
        // while the menu unloaded); playing the boat scene directly never crashed, and the old menu flow loaded the
        // game with a plain LoadScene. So every network scene change here is a plain LoadScene, on the server and on
        // clients, and Mirror's FinishLoadScene runs once the new scene is active.

        /// <summary>The dive animation on the menu is ~1.2 s; the boat loads when it has gone black.</summary>
        const float DiveLoadDelay = 1.35f;
        float diveLoadAt = -1f;
        string syncLoadScene;
        int syncLoadFrame;

        public override void ServerChangeScene(string newSceneName)
        {
            if (string.IsNullOrWhiteSpace(newSceneName) || !NetworkServer.active || NetworkServer.isLoadingScene)
            {
                base.ServerChangeScene(newSceneName);   // its own checks and errors (also the offline-scene case)
                return;
            }
            // Mirror's ServerChangeScene, with LoadScene in place of LoadSceneAsync
            NetworkServer.SetAllClientsNotReady();
            networkSceneName = newSceneName;
            OnServerChangeScene(newSceneName);
            NetworkServer.isLoadingScene = true;
            BeginSyncLoad(newSceneName);
            NetworkServer.SendToAll(new SceneMessage { sceneName = newSceneName });
            startPositionIndex = 0;
            startPositions.Clear();
        }

        // Replaces Mirror's SceneMessage handler on clients (Mirror's ClientChangeScene with LoadScene).
        void OnClientSceneMessage(SceneMessage msg)
        {
            if (!NetworkClient.isConnected)
                return;
            if (NetworkServer.active)
            {
                // the host's client: the server already loads the scene
                OnClientChangeScene(msg.sceneName, msg.sceneOperation, msg.customHandling);
                return;
            }
            if (msg.sceneOperation != SceneOperation.Normal || msg.customHandling || string.IsNullOrWhiteSpace(msg.sceneName))
            {
                Debug.LogWarning($"[Net] scene message not supported here: {msg.sceneName} ({msg.sceneOperation})");
                return;
            }
            OnClientChangeScene(msg.sceneName, msg.sceneOperation, true);
            NetworkClient.isLoadingScene = true;
            networkSceneName = msg.sceneName;
            BeginSyncLoad(msg.sceneName);
        }

        void BeginSyncLoad(string scene)
        {
            loadingSceneAsync = null;
            syncLoadScene = scene;
            syncLoadFrame = Time.frameCount;
            SceneManager.LoadScene(scene);   // becomes active at the end of this frame
        }

        // One frame after the new scene is active (its Awake/Start have run), finish like Mirror's UpdateScene does.
        void TickSyncLoad()
        {
            if (syncLoadScene == null || Time.frameCount <= syncLoadFrame + 1)
                return;
            Scene active = SceneManager.GetActiveScene();
            if (active.name != syncLoadScene && active.path != syncLoadScene)
                return;
            syncLoadScene = null;
            FinishLoadScene();
        }

        // ------------------------------------------------------------------ host, join, leave

        /// <summary>
        /// OYNA on the menu: hosts a lobby (over Steam when it runs, else over IP) and stays on the menu. True when this
        /// peer is hosting afterwards (also when it already was).
        /// </summary>
        public bool HostLobby()
        {
            if (NetworkServer.active)
                return true;
            if (NetworkClient.active)
            {
                Debug.LogWarning("[Net] already connected to a room: leave it before opening a lobby");
                return false;
            }
            leaving = false;
            rehostAt = -1f;
            return TryHost();
        }

        /// <summary>Hosts over Steam when it runs, else over IP. Does nothing while already hosting or connected.</summary>
        public void HostNow() => TryHost();

        bool TryHost()
        {
            if (NetworkServer.active || NetworkClient.active)
                return NetworkServer.active;
            if (SteamBootstrap.Ready && SteamLobby.Instance != null)
            {
                if (SteamLobby.Host(out string error))
                {
                    Debug.Log("[Net] hosting over Steam");
                    return true;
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
                return true;
            }
            // A failed StartHost (port in use: another copy on this PC) can leave the server half initialised;
            // reset the static state so a later StartClient / StartHost starts clean. (StopHost would throw here:
            // there is no local connection.)
            Debug.Log("[Net] could not host over IP (port in use?)");
            NetworkServer.Shutdown();
            if (NetworkClient.active)
                NetworkClient.Shutdown();
            return false;
        }

        /// <summary>Joins a room at an IP address over KCP (the <c>-connect</c> dev switch; local tests).</summary>
        public void JoinAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return;
            StopForJoin();
            ClearLeaveFlag();
            Menu.GameFlow.PrepareSession(joining: true);
            UseSteamTransport(false);
            networkAddress = address.Trim();
            StartClient();
        }

        /// <summary>Hosts again shortly (a join failed or the host was lost). Only when the scene was played straight, never on the menu.</summary>
        public void ScheduleRehost()
        {
            if (autoHost && DirectPlay)
                rehostAt = Time.unscaledTime + RehostDelay;
        }

        /// <summary>
        /// AYRIL on the menu: this peer leaves the room and stays on the menu. The host closing its lobby disconnects
        /// everybody (they go back to the menu with "bağlantı koptu"); a member leaving only leaves.
        /// </summary>
        public static void LeaveLobby()
        {
            UPNetworkManager manager = Instance;
            if (manager == null)
                return;
            manager.leaving = true;
            manager.StopForJoin();
            SteamLobby.Leave();
        }

        /// <summary>A new host or join starts: a disconnect from now on is a real one again.</summary>
        public void ClearLeaveFlag() => leaving = false;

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

        // ------------------------------------------------------------------ server state

        struct Bucket
        {
            public float tokens;
            public float at;

            public bool Take()
            {
                float now = Time.unscaledTime;
                tokens = Mathf.Min(BucketBurst, tokens + (now - at) * BucketRefillPerSecond);
                at = now;
                if (tokens < 1f)
                    return false;
                tokens -= 1f;
                return true;
            }

            public static Bucket Full => new Bucket { tokens = BucketBurst, at = Time.unscaledTime };
        }

        readonly List<LobbyMember> serverMembers = new List<LobbyMember>();
        readonly Dictionary<int, int> spawnSlots = new Dictionary<int, int>();          // connectionId → start index
        readonly Dictionary<int, Bucket> chatBuckets = new Dictionary<int, Bucket>();
        readonly Dictionary<int, Bucket> readyBuckets = new Dictionary<int, Bucket>();
        readonly List<ChatLineMessage> serverChat = new List<ChatLineMessage>();
        bool gameInProgress;
        string serverGameScene = string.Empty;
        int serverOperation;        // the host's pick (OperationCatalog index)
        int serverHostCompleted;    // the host's saved finished count
        bool serverCountdown;
        double serverCountdownStart;
        float nextPingAt;
        float nextLogAt;
        int droppedLogs;

        public override void OnStartServer()
        {
            base.OnStartServer();
            serverMembers.Clear();
            spawnSlots.Clear();
            chatBuckets.Clear();
            readyBuckets.Clear();
            serverChat.Clear();
            serverCountdown = false;
            nextPingAt = Time.unscaledTime + PingInterval;
            serverHostCompleted = Menu.OperationProgress.Completed;
            serverOperation = OperationCatalog.DefaultPick(serverHostCompleted);
            Menu.OperationProgress.Changed -= OnHostProgressChanged;
            Menu.OperationProgress.Changed += OnHostProgressChanged;
            // Played straight in a game scene: the game runs at once, here, and a joiner is sent this scene.
            gameInProgress = DirectPlay;
            serverGameScene = DirectPlay ? SceneManager.GetActiveScene().name : OperationCatalog.Get(serverOperation).Scene;
            if (DirectPlay)
                networkSceneName = serverGameScene;

            NetworkServer.ReplaceHandler<JoinLobbyMessage>(OnServerJoinLobby);
            NetworkServer.ReplaceHandler<SetReadyMessage>(OnServerSetReady);
            NetworkServer.ReplaceHandler<ChatSendMessage>(OnServerChat);
            NetworkServer.ReplaceHandler<RequestSpawnMessage>(OnServerRequestSpawn);
            Voice.VoiceRelay.RegisterServer();   // proximity voice chat (unreliable, checked and passed on)
            // voice is taken from crew members only: in the lobby (no player object yet) and in the game
            Voice.VoiceRelay.IsMember = conn => serverMembers.Exists(m => m.connectionId == conn.connectionId);
        }

        public override void OnStopServer()
        {
            serverMembers.Clear();
            spawnSlots.Clear();
            chatBuckets.Clear();
            readyBuckets.Clear();
            serverChat.Clear();
            serverCountdown = false;
            gameInProgress = false;
            diveLoadAt = -1f;
            syncLoadScene = null;
            Menu.OperationProgress.Changed -= OnHostProgressChanged;
            Voice.VoiceRelay.UnregisterServer();
            base.OnStopServer();
        }

        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            base.OnServerConnect(conn);
            // Mirror already refuses above maxConnections; kept explicit in case the field is changed at runtime.
            if (NetworkServer.connections.Count > MaxPlayers)
            {
                Debug.Log($"[Net] room is full, refusing connection {conn.connectionId}");
                conn.Disconnect();
            }
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            // StopHost calls this with the host's local connection, which is null when StartHost failed.
            if (conn == null)
                return;
            int at = serverMembers.FindIndex(m => m.connectionId == conn.connectionId);
            string name = at >= 0 ? serverMembers[at].playerName : null;
            if (at >= 0)
                serverMembers.RemoveAt(at);
            spawnSlots.Remove(conn.connectionId);   // the start position is free for the next one
            chatBuckets.Remove(conn.connectionId);
            readyBuckets.Remove(conn.connectionId);
            Voice.VoiceRelay.ServerForget(conn.connectionId);

            base.OnServerDisconnect(conn);   // destroys this connection's player, if it had one

            // The host's own leave closes the room: no line, nobody left to tell.
            if (name == null || conn is LocalConnectionToClient || !NetworkServer.active)
                return;
            ServerSystemLine($"{name} ayrıldı");
            ServerCheckCountdown();
            BroadcastLobbyState();
        }

        void OnServerJoinLobby(NetworkConnectionToClient conn, JoinLobbyMessage msg)
        {
            if (msg.protocol != LobbyProtocol)
            {
                RateLog($"[Net] connection {conn.connectionId} speaks lobby protocol {msg.protocol} (ours {LobbyProtocol}): refused");
                conn.Disconnect();
                return;
            }
            // A name is given once per connection; a second join message is ignored (no rename spam).
            if (serverMembers.Exists(m => m.connectionId == conn.connectionId))
                return;
            if (serverMembers.Count >= MaxPlayers)
            {
                conn.Disconnect();
                return;
            }

            var member = new LobbyMember
            {
                connectionId = conn.connectionId,
                playerName = ResolveName(msg.playerName, serverMembers.Count + 1),
                isHost = conn is LocalConnectionToClient,
                isReady = false,
                pingMs = PingOf(conn),
            };
            serverMembers.Add(member);
            chatBuckets[conn.connectionId] = Bucket.Full;
            readyBuckets[conn.connectionId] = Bucket.Full;

            // What was said before they came, then the countdown as it stands.
            foreach (ChatLineMessage line in serverChat)
                conn.Send(line);
            conn.Send(new LobbyCountdownMessage { active = serverCountdown, startTime = serverCountdownStart });

            ServerSystemLine($"{member.playerName} katıldı");
            ServerCheckCountdown();   // a new member is not ready yet: a running countdown stops
            BroadcastLobbyState();
        }

        void OnServerSetReady(NetworkConnectionToClient conn, SetReadyMessage msg)
        {
            int at = serverMembers.FindIndex(m => m.connectionId == conn.connectionId);
            if (at < 0 || gameInProgress)
                return;
            LobbyMember member = serverMembers[at];
            if (member.isHost || member.isReady == msg.ready)
                return;
            if (!readyBuckets.TryGetValue(conn.connectionId, out Bucket bucket))
                bucket = Bucket.Full;
            bool allowed = bucket.Take();
            readyBuckets[conn.connectionId] = bucket;
            if (!allowed)
            {
                RateLog($"[Net] connection {conn.connectionId} toggles ready too fast: dropped");
                return;
            }

            member.isReady = msg.ready;
            serverMembers[at] = member;
            if (msg.ready)
                ServerSystemLine($"{member.playerName} hazır");
            ServerCheckCountdown();
            BroadcastLobbyState();
        }

        void OnServerChat(NetworkConnectionToClient conn, ChatSendMessage msg)
        {
            int at = serverMembers.FindIndex(m => m.connectionId == conn.connectionId);
            if (at < 0)
                return;
            string text = SanitizeChat(msg.text);
            if (text.Length == 0)
                return;
            if (!chatBuckets.TryGetValue(conn.connectionId, out Bucket bucket))
                bucket = Bucket.Full;
            bool allowed = bucket.Take();
            chatBuckets[conn.connectionId] = bucket;
            if (!allowed)
            {
                RateLog($"[Net] connection {conn.connectionId} chats too fast: line dropped");
                return;
            }
            ServerChatLine(new ChatLineMessage
            {
                connectionId = conn.connectionId,
                playerName = serverMembers[at].playerName,
                text = text,
                isSystem = false,
            });
        }

        void OnServerRequestSpawn(NetworkConnectionToClient conn, RequestSpawnMessage msg) => ServerTrySpawn(conn);

        // Not the normal path (autoCreatePlayer is off); a stray AddPlayerMessage takes the same checks as a spawn request.
        public override void OnServerAddPlayer(NetworkConnectionToClient conn) => ServerTrySpawn(conn);

        void ServerTrySpawn(NetworkConnectionToClient conn)
        {
            if (conn == null || conn.identity != null)
                return;   // already has a player (asked twice)
            if (!gameInProgress || NetworkServer.isLoadingScene)
                return;
            if (SceneManager.GetActiveScene().name != serverGameScene)
                return;
            if (!serverMembers.Exists(m => m.connectionId == conn.connectionId))
                return;   // joined the lobby first (JoinLobbyMessage always comes before)
            if (!conn.isReady)
                NetworkServer.SetClientReady(conn);
            SpawnPlayer(conn);
        }

        /// <summary>Server: creates the connection's player at its start position (the lowest free one).</summary>
        void SpawnPlayer(NetworkConnectionToClient conn)
        {
            if (playerPrefab == null)
            {
                Debug.LogError("[Net] Player Prefab is not assigned on the network manager.");
                return;
            }
            Transform start = StartFor(SlotOf(conn.connectionId));
            GameObject player = start != null
                ? Instantiate(playerPrefab, start.position, start.rotation)
                : Instantiate(playerPrefab);
            player.name = $"{playerPrefab.name} [connId={conn.connectionId}]";
            NetworkServer.AddPlayerForConnection(conn, player);
        }

        int SlotOf(int connectionId)
        {
            if (spawnSlots.TryGetValue(connectionId, out int slot))
                return slot;
            slot = 0;
            while (spawnSlots.ContainsValue(slot))
                slot++;
            spawnSlots[connectionId] = slot;
            return slot;
        }

        // Start positions by name (Spawn_0..Spawn_3); fewer than slots: the last one; none: the prefab's own place.
        static Transform StartFor(int slot)
        {
            var starts = startPositions.Where(t => t != null).OrderBy(t => t.name, StringComparer.Ordinal).ToList();
            if (starts.Count == 0)
                return null;
            return starts[Mathf.Clamp(slot, 0, starts.Count - 1)];
        }

        // ------------------------------------------------------------------ server: countdown, start

        /// <summary>
        /// Why the dive cannot start now (empty when it can): every member but the host must be ready. The host alone
        /// may start (tests). Read on the host from the server's roster, elsewhere from the last roster received.
        /// </summary>
        public static string StartBlocker()
        {
            UPNetworkManager manager = Instance;
            if (NetworkServer.active && manager != null)
                return StartBlocker(manager.serverMembers, manager.gameInProgress);
            return StartBlocker(members, GameStarted);
        }

        static string StartBlocker(IReadOnlyList<LobbyMember> list, bool started)
        {
            if (started)
                return "Dalış başladı";
            if (list == null || list.Count == 0)
                return "Lobi boş";
            int waiting = 0;
            string who = string.Empty;
            foreach (LobbyMember m in list)
                if (!m.isHost && !m.isReady)
                {
                    waiting++;
                    who = m.playerName;
                }
            return waiting == 0 ? string.Empty : waiting == 1 ? $"{who} hazır değil" : $"{waiting} denizci hazır değil";
        }

        /// <summary>
        /// Host: starts (true) or cancels (false) the start countdown every lobby shows from the same shared time.
        /// Starting needs <see cref="StartBlocker()"/> to be empty. True when the countdown is in the asked state afterwards.
        /// </summary>
        public static bool ServerSetCountdown(bool active)
        {
            UPNetworkManager manager = Instance;
            if (!NetworkServer.active || manager == null)
                return false;
            if (manager.serverCountdown == active)
                return true;
            if (active && (manager.gameInProgress || StartBlocker(manager.serverMembers, false).Length > 0))
                return false;
            manager.serverCountdown = active;
            manager.serverCountdownStart = active ? NetworkTime.time : 0d;
            manager.BroadcastCountdown();
            return true;
        }

        /// <summary>
        /// Host: the dive begins (call it when the host's countdown ends): everybody loads the game scene and gets a
        /// player there. Checked again here: every member ready, not started yet, no scene loading. False when refused.
        /// </summary>
        public static bool ServerStartGame()
        {
            UPNetworkManager manager = Instance;
            if (!NetworkServer.active || manager == null)
            {
                Debug.LogWarning("[Net] only the host can start the dive");
                return false;
            }
            return manager.StartGameOnServer();
        }

        bool StartGameOnServer()
        {
            if (gameInProgress || NetworkServer.isLoadingScene)
                return false;
            string blocker = StartBlocker(serverMembers, false);
            if (blocker.Length > 0)
            {
                Debug.Log("[Net] the dive does not start yet: " + blocker);
                return false;
            }
            if (serverCountdown)
            {
                serverCountdown = false;
                BroadcastCountdown();
            }
            gameInProgress = true;
            serverGameScene = OperationCatalog.Get(serverOperation).Scene;
            ServerSystemLine("Dalış başlıyor");
            BroadcastLobbyState();
            Debug.Log($"[Net] the dive begins: loading {serverGameScene} for {serverMembers.Count} player(s) in {DiveLoadDelay} s");
            diveLoadAt = Time.unscaledTime + DiveLoadDelay;   // after the menu's dive animation (Update)
            return true;
        }

        // A running countdown stops as soon as the start is no longer allowed (someone unready, a new member).
        void ServerCheckCountdown()
        {
            if (!serverCountdown || StartBlocker(serverMembers, gameInProgress).Length == 0)
                return;
            serverCountdown = false;
            serverCountdownStart = 0d;
            BroadcastCountdown();
        }

        void BroadcastCountdown() =>
            NetworkServer.SendToAll(new LobbyCountdownMessage { active = serverCountdown, startTime = serverCountdownStart });

        void BroadcastLobbyState()
        {
            if (!NetworkServer.active)
                return;
            // To each client apart, so it can tell which member it is.
            LobbyMember[] list = serverMembers.ToArray();
            foreach (NetworkConnectionToClient conn in NetworkServer.connections.Values)
                if (conn != null)
                    conn.Send(new LobbyStateMessage
                    {
                        members = list,
                        gameStarted = gameInProgress,
                        yourConnectionId = conn.connectionId,
                        operation = serverOperation,
                        hostCompleted = serverHostCompleted,
                    });
        }

        // Once a second: each member's ping from Mirror's per-connection round trip; sent on only when a value changed.
        void ServerTickPing()
        {
            if (Time.unscaledTime < nextPingAt)
                return;
            nextPingAt = Time.unscaledTime + PingInterval;
            bool changed = false;
            for (int i = 0; i < serverMembers.Count; i++)
            {
                LobbyMember m = serverMembers[i];
                if (!NetworkServer.connections.TryGetValue(m.connectionId, out NetworkConnectionToClient conn))
                    continue;
                int ping = PingOf(conn);
                if (ping == m.pingMs)
                    continue;
                m.pingMs = ping;
                serverMembers[i] = m;
                changed = true;
            }
            if (changed)
                BroadcastLobbyState();
        }

        static int PingOf(NetworkConnectionToClient conn) =>
            conn is LocalConnectionToClient ? 0 : Mathf.Clamp((int)Math.Round(conn.rtt * 1000.0), 0, 9999);

        // ------------------------------------------------------------------ server: chat

        void ServerSystemLine(string text) =>
            ServerChatLine(new ChatLineMessage { connectionId = -1, playerName = string.Empty, text = SanitizeChat(text), isSystem = true });

        void ServerChatLine(ChatLineMessage line)
        {
            serverChat.Add(line);
            if (serverChat.Count > ChatHistoryLines)
                serverChat.RemoveRange(0, serverChat.Count - ChatHistoryLines);
            NetworkServer.SendToAll(line);
        }

        static string ResolveName(string raw, int number)
        {
            string name = Clean(raw, MaxNameLength, stripAngles: true);
            return name.Length > 0 ? name : $"Denizci {number}";
        }

        /// <summary>A chat line as the server keeps it: trimmed, one line, at most <see cref="MaxChatLength"/>, no rich-text tags.</summary>
        public static string SanitizeChat(string raw) => Clean(raw, MaxChatLength, stripAngles: false);

        // Trims, drops control characters, keeps at most `max` characters (a surrogate pair is not cut). Angle brackets
        // are dropped (names) or swapped for look-alikes (chat) so TMP never reads a tag.
        static string Clean(string raw, int max, bool stripAngles)
        {
            if (string.IsNullOrEmpty(raw))
                return string.Empty;
            var sb = new StringBuilder(Math.Min(raw.Length, max + 8));
            foreach (char c in raw)
            {
                if (char.IsControl(c))
                    continue;
                if (c == '<' || c == '>')
                {
                    if (!stripAngles)
                        sb.Append(c == '<' ? '‹' : '›');
                    continue;
                }
                sb.Append(c);
                if (sb.Length > max * 2)
                    break;   // the rest is cut anyway
            }
            string s = sb.ToString().Trim();
            if (s.Length > max)
            {
                int cut = max;
                if (char.IsHighSurrogate(s[cut - 1]))
                    cut--;
                s = s.Substring(0, cut).TrimEnd();
            }
            return s;
        }

        // At most one network warning per LogInterval; the ones in between are counted.
        void RateLog(string message)
        {
            if (Time.unscaledTime < nextLogAt)
            {
                droppedLogs++;
                return;
            }
            nextLogAt = Time.unscaledTime + LogInterval;
            Debug.LogWarning(droppedLogs > 0 ? $"{message} (+{droppedLogs} more)" : message);
            droppedLogs = 0;
        }

        // ------------------------------------------------------------------ client state (read by the lobby UI)

        static readonly List<LobbyMember> members = new List<LobbyMember>();
        static readonly List<ChatLineMessage> chatLog = new List<ChatLineMessage>();
        static bool spawnRequested;

        /// <summary>The lobby roster as last received from the server (empty when not in a room).</summary>
        public static IReadOnlyList<LobbyMember> Members => members;

        /// <summary>True once the host started the dive (also for a late joiner).</summary>
        public static bool GameStarted { get; private set; }

        /// <summary>The operation the host picked, from the last roster.</summary>
        public static int SelectedOperation { get; private set; }

        /// <summary>The host's finished-operations count, from the last roster (locks and TAMAMLANDI stamps).</summary>
        public static int HostCompleted { get; private set; }

        /// <summary>This client's connection id on the server, from the last roster; -1 before one.</summary>
        public static int LocalConnectionId { get; private set; } = -1;

        /// <summary>True while the host's start countdown runs.</summary>
        public static bool CountdownActive { get; private set; }

        /// <summary>The shared <see cref="NetworkTime.time"/> the countdown began at (elapsed = NetworkTime.time - this).</summary>
        public static double CountdownStartTime { get; private set; }

        /// <summary>The last <see cref="ChatHistoryLines"/> chat lines received, oldest first.</summary>
        public static IReadOnlyList<ChatLineMessage> ChatLog => chatLog;

        /// <summary>True on the host (server and local client).</summary>
        public static bool IsHost => NetworkServer.active && NetworkClient.active;

        /// <summary>True while connected to a room (hosting or joined).</summary>
        public static bool InRoom => NetworkClient.isConnected;

        /// <summary>True while a join is under way (Steam lobby join, or a client connecting) and not connected yet.</summary>
        /// <summary>True when the game was started with <c>-connect &lt;ip&gt;</c> (the menu then opens the lobby in its joining state).</summary>
        public static bool ConnectArgumentGiven => !string.IsNullOrEmpty(ArgumentValue(ConnectArgument));

        public static bool Connecting =>SteamLobby.Joining || (NetworkClient.active && !NetworkClient.isConnected && !NetworkServer.active);

        /// <summary>Raised on clients when a new roster arrives (and when the room is left: the roster is then empty).</summary>
        public static event Action LobbyUpdated;

        /// <summary>Raised on clients for every chat line received (members' and system lines).</summary>
        public static event Action<ChatLineMessage> ChatReceived;

        /// <summary>Raised on clients when the countdown starts or stops.</summary>
        public static event Action CountdownChanged;

        /// <summary>This client's own roster entry, once the server has sent one.</summary>
        public static bool TryGetLocalMember(out LobbyMember member)
        {
            foreach (LobbyMember m in members)
                if (m.connectionId == LocalConnectionId)
                {
                    member = m;
                    return true;
                }
            member = default;
            return false;
        }

        /// <summary>Asks the server to set this member's HAZIR flag. False when not connected.</summary>
        public static bool SetReady(bool ready)
        {
            if (!NetworkClient.isConnected)
                return false;
            NetworkClient.Send(new SetReadyMessage { ready = ready });
            return true;
        }

        /// <summary>Sends a chat line (the server cleans and rate-limits it). False when empty or not connected.</summary>
        public static bool SendChat(string text)
        {
            if (!NetworkClient.isConnected)
                return false;
            string clean = SanitizeChat(text);
            if (clean.Length == 0)
                return false;
            NetworkClient.Send(new ChatSendMessage { text = clean });
            return true;
        }

        // Play Mode may start without a domain reload: clear the last session's lobby state and listeners.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetLobbyStatics()
        {
            ClearClientState();
            DirectPlay = false;
            LobbyUpdated = null;
            ChatReceived = null;
            CountdownChanged = null;
        }

        static void ClearClientState()
        {
            members.Clear();
            chatLog.Clear();
            GameStarted = false;
            SelectedOperation = 0;
            HostCompleted = 0;
            LocalConnectionId = -1;
            CountdownActive = false;
            CountdownStartTime = 0d;
            spawnRequested = false;
        }

        public override void OnStartClient()
        {
            base.OnStartClient();
            ClearClientState();
            Menu.GameFlow.RegisterClient();   // the server's "the game is over" message
            NetworkClient.ReplaceHandler<LobbyStateMessage>(OnClientLobbyState);
            NetworkClient.ReplaceHandler<LobbyCountdownMessage>(OnClientCountdown);
            NetworkClient.ReplaceHandler<ChatLineMessage>(OnClientChatLine);
            NetworkClient.ReplaceHandler<SceneMessage>(OnClientSceneMessage, false);
            NetworkClient.ReplaceHandler<OperationCompletedMessage>(OnClientOperationCompleted);
            Voice.VoiceRelay.RegisterClient();
            Voice.VoiceChatRuntime.Begin();   // voice chat for the whole stay: flat in the lobby, by distance in the game
        }

        public override void OnStopClient()
        {
            base.OnStopClient();
            Voice.VoiceRelay.UnregisterClient();
            Voice.VoiceChatRuntime.End();
            syncLoadScene = null;
            ClearClientState();
            LobbyUpdated?.Invoke();
            CountdownChanged?.Invoke();
        }

        public override void OnClientConnect()
        {
            // With autoCreatePlayer off, the base only marks this client ready when no scene load is expected (no
            // online scene here); it never adds a player. Then tell the server who we are, before any spawn request.
            base.OnClientConnect();
            NetworkClient.Send(new JoinLobbyMessage { playerName = LocalPlayerName(), protocol = LobbyProtocol });
        }

        // Steam persona name when Steam runs; empty otherwise (the server names the member "Denizci N").
        static string LocalPlayerName()
        {
            if (!SteamBootstrap.Ready)
                return string.Empty;
            try
            {
                return Steamworks.SteamFriends.GetPersonaName() ?? string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public override void OnClientChangeScene(string newSceneName, SceneOperation sceneOperation, bool customHandling)
        {
            base.OnClientChangeScene(newSceneName, sceneOperation, customHandling);
            spawnRequested = false;   // a new scene: ask for a player again once it has loaded
        }

        public override void OnClientSceneChanged()
        {
            base.OnClientSceneChanged();   // marks the client ready (never adds a player: autoCreatePlayer is off)
            TryRequestSpawn();
        }

        void OnClientLobbyState(LobbyStateMessage msg)
        {
            members.Clear();
            if (msg.members != null)
                members.AddRange(msg.members);
            GameStarted = msg.gameStarted;
            SelectedOperation = OperationCatalog.IsValid(msg.operation) ? msg.operation : 0;
            HostCompleted = OperationCatalog.ClampCompleted(msg.hostCompleted);
            LocalConnectionId = msg.yourConnectionId;
            LobbyUpdated?.Invoke();
            // A late joiner (or the direct-play host) can get this after its game scene is already loaded.
            if (GameStarted)
                TryRequestSpawn();
        }

        static void OnClientCountdown(LobbyCountdownMessage msg)
        {
            CountdownActive = msg.active;
            CountdownStartTime = msg.startTime;
            CountdownChanged?.Invoke();
        }

        static void OnClientChatLine(ChatLineMessage msg)
        {
            chatLog.Add(msg);
            if (chatLog.Count > ChatHistoryLines)
                chatLog.RemoveRange(0, chatLog.Count - ChatHistoryLines);
            ChatReceived?.Invoke(msg);
        }

        // Once per loaded game scene: connected, ready, out of the menu, nothing loading, no player yet. The server
        // checks again (game running, its game scene, a member, no player).
        static void TryRequestSpawn()
        {
            if (spawnRequested || !NetworkClient.isConnected || !NetworkClient.ready)
                return;
            // (Not loadingSceneAsync: Mirror clears it only after OnClientSceneChanged has run. Both loading flags are
            // already false there; while the host's async load runs, the active scene is still the menu.)
            if (NetworkClient.localPlayer != null || NetworkClient.isLoadingScene || NetworkServer.isLoadingScene)
                return;
            if (Menu.GameFlow.InMenu)
                return;
            spawnRequested = true;
            NetworkClient.Send(new RequestSpawnMessage());
        }

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            if (Menu.GameFlow.Returning || leaving)
                return;   // we are leaving for the menu, or left the lobby, ourselves
            // A pure client lost its host (or never reached it): back to the main menu with "bağlantı koptu"
            // (MAIN_GDD › Lobi ve bağlantı). A Steam join still in progress handles its own failure (SteamLobby).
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
