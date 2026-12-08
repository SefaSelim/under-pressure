using Mirror;

namespace UnderPressure.Multiplayer
{
    // The menu lobby's messages (MAIN_GDD › Steam sürümü › Lobi ve bağlantı). The server owns the roster, the ready
    // flags, the countdown and the chat; clients only ask (join, ready, chat line, spawn) and draw what the server sends.
    // Adapted from Solark-Pirate's LobbyMessages (character select dropped).

    /// <summary>One entry of the lobby roster as the server sends it to every client.</summary>
    public struct LobbyMember
    {
        public int connectionId;
        public string playerName;
        public bool isHost;
        /// <summary>Set by the member itself (HAZIR); always false for the host, who starts instead.</summary>
        public bool isReady;
        /// <summary>Round trip to the server in milliseconds as the server measured it (the host's own is 0).</summary>
        public int pingMs;
    }

    /// <summary>Sent by a client right after it connects: its display name (and the lobby protocol it speaks).</summary>
    public struct JoinLobbyMessage : NetworkMessage
    {
        public string playerName;
        /// <summary><see cref="UPNetworkManager.LobbyProtocol"/> of the sender; another value is refused.</summary>
        public int protocol;
    }

    /// <summary>A member's HAZIR toggle. Ignored for the host and once the dive has started.</summary>
    public struct SetReadyMessage : NetworkMessage
    {
        public bool ready;
    }

    /// <summary>The full roster, sent to each connection apart whenever it changes (and once a second for the ping).</summary>
    public struct LobbyStateMessage : NetworkMessage
    {
        public LobbyMember[] members;
        public bool gameStarted;
        /// <summary>The receiving client's own connection id on the server (which member is "me").</summary>
        public int yourConnectionId;
        /// <summary>The operation the host picked (OperationCatalog index).</summary>
        public int operation;
        /// <summary>The host's finished-operations count; the lobby draws the locks from it.</summary>
        public int hostCompleted;
    }

    /// <summary>Server → everyone: the crew finished this operation; each player records it in their own save.</summary>
    public struct OperationCompletedMessage : NetworkMessage
    {
        public int operation;
    }

    /// <summary>
    /// The host's start countdown: on (with the shared <see cref="NetworkTime.time"/> it began at) or cancelled. Every
    /// client's lobby shows the same count from <c>startTime</c>; the host's UI starts the dive when its count ends.
    /// </summary>
    public struct LobbyCountdownMessage : NetworkMessage
    {
        public bool active;
        public double startTime;
    }

    /// <summary>Sent by a client once it has loaded the game scene and needs a player.</summary>
    public struct RequestSpawnMessage : NetworkMessage { }

    /// <summary>A chat line a client typed (the server cleans it, rate-limits it and sends it on).</summary>
    public struct ChatSendMessage : NetworkMessage
    {
        public string text;
    }

    /// <summary>A chat line for everyone: a member's line, or a system line (joined, left, ready, the dive begins).</summary>
    public struct ChatLineMessage : NetworkMessage
    {
        /// <summary>The writer's connection id; -1 for a system line.</summary>
        public int connectionId;
        public string playerName;
        /// <summary>Already cleaned by the server: no rich-text tags can come through.</summary>
        public string text;
        public bool isSystem;
    }
}
