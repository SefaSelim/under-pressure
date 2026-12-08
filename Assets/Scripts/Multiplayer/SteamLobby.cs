using System;
using System.Collections;
using System.Collections.Generic;
using Mirror;
using Steamworks;
using UnityEngine;

namespace UnderPressure.Multiplayer
{
    /// <summary>
    /// A room over Steam: the host opens a Steam lobby next to its Mirror host, a friend is invited to it, and
    /// accepting an invite (or "Join game" in the friends list) joins the lobby and connects to the host's Steam ID
    /// through FizzySteamworks. Ported from Solark-Pirate.
    /// </summary>
    /// <remarks>
    /// The room is the menu lobby (MAIN_GDD › Steam sürümü › Lobi ve bağlantı): the network manager lives in the menu
    /// scene, so an invite accepted there just joins (closing this peer's own lobby first, if it opened one). An
    /// invite accepted during a game goes back to the menu first and joins from there. A join that fails shows
    /// <see cref="LastError"/> and leaves the player on the menu; only a scene started straight in the Editor (no menu)
    /// hosts again (<see cref="UPNetworkManager.ScheduleRehost"/>). The Steam lobby only carries who the host is
    /// (<c>host</c>), the game key and the version.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class SteamLobby : MonoBehaviour
    {
        const string HostKey = "host";
        const string GameKey = "game";
        const string VersionKey = "version";
        const string LaunchArgument = "+connect_lobby";
        const float JoinTimeout = 10f;

        /// <summary>
        /// True when the game was started by Steam from an invite: <see cref="Start"/> joins it as soon as the menu's
        /// network manager exists, so the menu should show the lobby (joining) instead of waiting for OYNA.
        /// </summary>
        public static bool LaunchedFromInvite => Array.IndexOf(Environment.GetCommandLineArgs(), LaunchArgument) >= 0;

        /// <summary>The one on the Steam object, or null when Steam is off.</summary>
        public static SteamLobby Instance { get; private set; }

        /// <summary>True while this peer is in a Steam lobby (hosting or joined).</summary>
        public static bool InLobby => Instance != null && Instance.lobby.IsValid() && Instance.lobby != CSteamID.Nil;

        /// <summary>True while a join from an invite is in progress (the host was closed for it).</summary>
        public static bool Joining => Instance != null && Instance.joining;

        /// <summary>The last thing that went wrong, for the overlay; empty when nothing did.</summary>
        public static string LastError { get; private set; } = string.Empty;

        /// <summary>Raised when the lobby is made, entered, left, a join starts, or something went wrong.</summary>
        public static event Action Changed;

        /// <summary>
        /// Raised on the menu when a join from an invite starts (the lobby panel can open in its "joining" state; it
        /// fills once <see cref="Mirror.NetworkClient.isConnected"/> and <see cref="UPNetworkManager.Members"/> arrive).
        /// </summary>
        public static event Action JoinStarted;

        CSteamID lobby = CSteamID.Nil;
        bool hosting;
        bool joining;
        CSteamID pendingJoin = CSteamID.Nil;   // the lobby a join is waiting on; other LobbyEnter callbacks are ignored
        float joinDeadline;

        Callback<LobbyCreated_t> created;
        Callback<LobbyEnter_t> entered;
        Callback<GameLobbyJoinRequested_t> joinRequested;
        Callback<GameRichPresenceJoinRequested_t> presenceJoin;

        void Awake()
        {
            Instance = this;
            if (!SteamBootstrap.Ready)
                return;
            created = Callback<LobbyCreated_t>.Create(OnCreated);
            entered = Callback<LobbyEnter_t>.Create(OnEntered);
            joinRequested = Callback<GameLobbyJoinRequested_t>.Create(r => JoinFromInvite(r.m_steamIDLobby));
            presenceJoin = Callback<GameRichPresenceJoinRequested_t>.Create(r => JoinFromConnectString(r.m_rgchConnect));
        }

        // A game started by Steam from an invite carries "+connect_lobby <id>".
        IEnumerator Start()
        {
            if (!SteamBootstrap.Ready)
                yield break;
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, LaunchArgument);
            if (at < 0 || at + 1 >= args.Length)
                yield break;
            while (UPNetworkManager.Instance == null)
                yield return null;
            yield return null;
            JoinFromConnectString(LaunchArgument + " " + args[at + 1]);
        }

        void Update()
        {
            if (joining && Time.unscaledTime > joinDeadline)
                Fail("Arkadaşın odasına katılma zaman aşımına uğradı");
        }

        void OnDestroy()
        {
            if (Instance != this)
                return;
            Leave();
            created?.Dispose();
            entered?.Dispose();
            joinRequested?.Dispose();
            presenceJoin?.Dispose();
            Instance = null;
        }

        // ------------------------------------------------------------------ host

        /// <summary>Hosts over Steam: the Mirror host on the Steam transport, then a Steam lobby for a friend to join.</summary>
        public static bool Host(out string error)
        {
            error = string.Empty;
            UPNetworkManager manager = UPNetworkManager.Instance;
            if (manager == null) { error = "NetworkManager yok"; return false; }
            if (Instance == null || !SteamBootstrap.Ready) { error = "Steam çalışmıyor"; return false; }

            LastError = string.Empty;
            manager.UseSteamTransport(true);
            try
            {
                manager.StartHost();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            if (!NetworkServer.active)
            {
                manager.StopHost();
                manager.UseSteamTransport(false);
                error = "Steam üzerinden host açılamadı";
                return false;
            }

            Instance.hosting = true;
            SteamMatchmaking.CreateLobby(SteamSettings.Active.lobbyType, manager.maxConnections);
            return true;
        }

        void OnCreated(LobbyCreated_t result)
        {
            var id = new CSteamID(result.m_ulSteamIDLobby);
            if (result.m_eResult != EResult.k_EResultOK)
            {
                // A join started meanwhile owns the state now; otherwise the game stays hosted without a lobby
                // (the friend just cannot be invited).
                if (!hosting)
                    return;
                hosting = false;
                LastError = $"Steam lobisi açılamadı ({result.m_eResult})";
                Debug.LogWarning("[Steam] " + LastError);
                Changed?.Invoke();
                return;
            }
            // The host was closed (or a join started) while Steam made the lobby.
            if (!hosting || !NetworkServer.active)
            {
                SteamMatchmaking.LeaveLobby(id);
                hosting = false;
                return;
            }

            lobby = id;
            SteamMatchmaking.SetLobbyData(id, HostKey, SteamUser.GetSteamID().m_SteamID.ToString());
            SteamMatchmaking.SetLobbyData(id, GameKey, SteamSettings.Active.gameKey);
            SteamMatchmaking.SetLobbyData(id, VersionKey, Application.version);
            // "Join game" in a friend's friends list.
            SteamFriends.SetRichPresence("connect", $"{LaunchArgument} {id.m_SteamID}");
            SteamFriends.SetRichPresence("status", "Denizaltıda");
            Debug.Log($"[Steam] lobby {id} made, {SteamSettings.Active.lobbyType}");
            Changed?.Invoke();
        }

        // ------------------------------------------------------------------ join

        void JoinFromConnectString(string connect)
        {
            if (string.IsNullOrEmpty(connect))
                return;
            string[] parts = connect.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int at = Array.IndexOf(parts, LaunchArgument);
            if (at >= 0 && at + 1 < parts.Length && ulong.TryParse(parts[at + 1], out ulong id))
                JoinFromInvite(new CSteamID(id));
        }

        /// <summary>Joins a friend's room from an invite or the friends list, closing this peer's own host first.</summary>
        public void JoinFromInvite(CSteamID id)
        {
            if (!SteamBootstrap.Ready || joining)
                return;
            if (id == lobby)
                return;   // our own room
            UPNetworkManager manager = UPNetworkManager.Instance;
            if (manager == null && Menu.GameFlow.InMenu)
            {
                // Safety: the menu's network manager is not up yet; it joins this lobby when it starts.
                Menu.GameFlow.PendingInviteLobby = id.m_SteamID;
                Debug.LogWarning("[Steam] invite accepted before the network manager started: it joins when it does");
                return;
            }
            if (manager == null)
            {
                Fail("NetworkManager yok", rehost: false);
                return;
            }
            if (!Menu.GameFlow.InMenu)
            {
                // Accepted during a game: the friend's room starts in its lobby (or loads its game scene for us), so go
                // back to the menu first; the menu's network manager joins this lobby when it starts.
                Debug.Log($"[Steam] invite to {id} during a game: back to the menu, then joining");
                Menu.GameFlow.PendingInviteLobby = id.m_SteamID;
                Menu.GameFlow.ReturnToMenu(Menu.ReturnReason.Left);
                return;
            }

            LastError = string.Empty;
            Menu.GameFlow.PrepareSession(joining: true);
            manager.ClearLeaveFlag();
            // Leave our own lobby (if OYNA opened one) before joining theirs.
            joining = true;
            pendingJoin = id;
            joinDeadline = Time.unscaledTime + JoinTimeout;
            LeaveLobbyOnly();
            manager.StopForJoin();
            SteamMatchmaking.JoinLobby(id);
            Debug.Log($"[Steam] joining lobby {id}");
            JoinStarted?.Invoke();
            Changed?.Invoke();
        }

        void OnEntered(LobbyEnter_t result)
        {
            var id = new CSteamID(result.m_ulSteamIDLobby);
            // Only the lobby we asked to join: the host's own LobbyEnter (also sent for a lobby made just before
            // a join started) is not the join's answer.
            if (!joining || id != pendingJoin)
                return;
            joining = false;
            pendingJoin = CSteamID.Nil;

            if (result.m_EChatRoomEnterResponse != (uint)EChatRoomEnterResponse.k_EChatRoomEnterResponseSuccess)
            {
                Fail("Oda kapanmış ya da dolu");
                return;
            }
            if (SteamMatchmaking.GetLobbyData(id, GameKey) != SteamSettings.Active.gameKey)
            {
                SteamMatchmaking.LeaveLobby(id);
                Fail("Bu lobi başka bir oyuna ait");
                return;
            }
            string version = SteamMatchmaking.GetLobbyData(id, VersionKey);
            if (!string.IsNullOrEmpty(version) && version != Application.version)
            {
                SteamMatchmaking.LeaveLobby(id);
                Fail($"Sürüm farklı (onun: {version}, senin: {Application.version})");
                return;
            }

            string host = SteamMatchmaking.GetLobbyData(id, HostKey);
            if (string.IsNullOrEmpty(host))
                host = SteamMatchmaking.GetLobbyOwner(id).m_SteamID.ToString();

            UPNetworkManager manager = UPNetworkManager.Instance;
            if (manager == null)
            {
                SteamMatchmaking.LeaveLobby(id);
                Fail("NetworkManager yok");
                return;
            }

            lobby = id;
            manager.ForceStopClient();
            manager.UseSteamTransport(true);
            manager.networkAddress = host;
            SteamFriends.SetRichPresence("connect", $"{LaunchArgument} {id.m_SteamID}");
            SteamFriends.SetRichPresence("status", "Denizaltıda");
            Debug.Log($"[Steam] in lobby {id}, connecting to host {host}");
            manager.StartClient();
            Changed?.Invoke();
        }

        // ------------------------------------------------------------------ leave, invite

        /// <summary>Leaves the Steam lobby, if any (the room was left or lost).</summary>
        public static void Leave()
        {
            if (Instance == null)
                return;
            Instance.joining = false;
            Instance.pendingJoin = CSteamID.Nil;
            Instance.LeaveLobbyOnly();
        }

        void LeaveLobbyOnly()
        {
            bool had = InLobby;
            if (had && SteamBootstrap.Ready)
                SteamMatchmaking.LeaveLobby(lobby);
            lobby = CSteamID.Nil;
            hosting = false;
            if (SteamBootstrap.Ready)
                SteamFriends.ClearRichPresence();
            if (had)
            {
                Debug.Log("[Steam] left the lobby");
                Changed?.Invoke();
            }
        }

        /// <summary>Sends a friend an invite to this room; false when Steam refused it.</summary>
        public static bool Invite(CSteamID friend) =>
            InLobby && SteamBootstrap.Ready && SteamMatchmaking.InviteUserToLobby(Instance.lobby, friend);

        /// <summary>Opens Steam's own invite window over the game (needs the Steam overlay).</summary>
        public static void OpenInviteOverlay()
        {
            if (InLobby && SteamBootstrap.Ready)
                SteamFriends.ActivateGameOverlayInviteDialog(Instance.lobby);
        }

        /// <summary>One friend for the invite list.</summary>
        public readonly struct Friend
        {
            public readonly CSteamID id;
            public readonly string name;
            public readonly bool inThisGame;
            public readonly bool inRoom;

            public Friend(CSteamID id, string name, bool inThisGame, bool inRoom)
            {
                this.id = id;
                this.name = name;
                this.inThisGame = inThisGame;
                this.inRoom = inRoom;
            }
        }

        /// <summary>Friends online now: playing this game first, then the rest, by name. Members of this room are marked.</summary>
        public static List<Friend> OnlineFriends()
        {
            var list = new List<Friend>();
            if (!SteamBootstrap.Ready)
                return list;
            var members = new HashSet<ulong>();
            if (InLobby)
            {
                int count = SteamMatchmaking.GetNumLobbyMembers(Instance.lobby);
                for (int i = 0; i < count; i++)
                    members.Add(SteamMatchmaking.GetLobbyMemberByIndex(Instance.lobby, i).m_SteamID);
            }
            AppId_t app = SteamUtils.GetAppID();
            int friends = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagImmediate);
            for (int i = 0; i < friends; i++)
            {
                CSteamID id = SteamFriends.GetFriendByIndex(i, EFriendFlags.k_EFriendFlagImmediate);
                if (SteamFriends.GetFriendPersonaState(id) == EPersonaState.k_EPersonaStateOffline)
                    continue;
                bool inThisGame = SteamFriends.GetFriendGamePlayed(id, out FriendGameInfo_t game) && game.m_gameID.AppID() == app;
                list.Add(new Friend(id, SteamFriends.GetFriendPersonaName(id), inThisGame, members.Contains(id.m_SteamID)));
            }
            list.Sort((a, b) => a.inThisGame != b.inThisGame ? (a.inThisGame ? -1 : 1) : string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return list;
        }

        /// <summary>A friend whose boat can be boarded: playing this game in a (friends-only) lobby that is not ours.</summary>
        public readonly struct JoinableFriend
        {
            public readonly CSteamID id;
            public readonly string name;
            public readonly CSteamID lobby;

            public JoinableFriend(CSteamID id, string name, CSteamID lobby)
            {
                this.id = id;
                this.name = name;
                this.lobby = lobby;
            }
        }

        /// <summary>Friends playing this game now, in a room this peer may join (the cabin's join list), by name.</summary>
        public static List<JoinableFriend> JoinableFriends()
        {
            var list = new List<JoinableFriend>();
            if (!SteamBootstrap.Ready)
                return list;
            AppId_t app = SteamUtils.GetAppID();
            CSteamID own = Instance != null ? Instance.lobby : CSteamID.Nil;
            int friends = SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagImmediate);
            for (int i = 0; i < friends; i++)
            {
                CSteamID id = SteamFriends.GetFriendByIndex(i, EFriendFlags.k_EFriendFlagImmediate);
                if (!SteamFriends.GetFriendGamePlayed(id, out FriendGameInfo_t game) || game.m_gameID.AppID() != app)
                    continue;
                if (!game.m_steamIDLobby.IsValid() || game.m_steamIDLobby == CSteamID.Nil || game.m_steamIDLobby == own)
                    continue;
                list.Add(new JoinableFriend(id, SteamFriends.GetFriendPersonaName(id), game.m_steamIDLobby));
            }
            list.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return list;
        }

        void Fail(string message, bool rehost = true)
        {
            if (joining && pendingJoin != CSteamID.Nil && SteamBootstrap.Ready)
                SteamMatchmaking.LeaveLobby(pendingJoin);
            joining = false;
            pendingJoin = CSteamID.Nil;
            LastError = message;
            Debug.LogWarning("[Steam] " + message);
            // Only a scene started straight in the Editor hosts again; on the menu the error is shown and nothing else.
            if (rehost && UPNetworkManager.Instance != null)
                UPNetworkManager.Instance.ScheduleRehost();
            Changed?.Invoke();
        }
    }
}
