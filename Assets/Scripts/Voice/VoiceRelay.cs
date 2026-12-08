using System;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace UnderPressure.Voice
{
    /// <summary>
    /// Carries proximity voice over Mirror (MAIN_GDD › Ses iletişimi — yakın ses). The server checks each packet
    /// (a spawned player, a known codec, size, a bytes-per-second cap) and passes it to every other ready player; the
    /// listener's 3D sound does the "near is loud, far is quiet" part. Registered by
    /// <see cref="Multiplayer.UPNetworkManager"/> next to its lobby handlers. Replication: unreliable, ~25 packets/s
    /// per speaker while talking, ~2-8 KB/s per speaker; nothing is sent in silence.
    /// </summary>
    public static class VoiceRelay
    {
        /// <summary>Space a voice message's own fields need besides the payload (ids, seq, codec, length prefix).</summary>
        const int FieldOverhead = 24;
        /// <summary>Hard cap so a packet never needs fragmenting (FizzySteamworks reports 512 KB but sends ≤ 1100 B unfragmented).</summary>
        const int PayloadCap = 1000;
        /// <summary>Most voice packets one speaker may send a second (the sender sends ~25).</summary>
        const int MaxPacketsPerSecond = 60;

        sealed class Bucket
        {
            public float tokens;
            public float packets;
            public float last;
        }

        static readonly Dictionary<int, Bucket> buckets = new Dictionary<int, Bucket>();
        static float nextDropLog;
        static int droppedSinceLog;

        /// <summary>
        /// Server: is this connection a crew member (in the lobby roster)? Set by the network manager. Voice is taken
        /// from members only, in the lobby (no player object yet) and in the game.
        /// </summary>
        public static Func<NetworkConnectionToClient, bool> IsMember;

        /// <summary>A voice packet from another player, on the client (main thread).</summary>
        public static event Action<VoiceDownMessage> Received;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            buckets.Clear();
            Received = null;
            IsMember = null;
            nextDropLog = 0f;
            droppedSinceLog = 0;
        }

        /// <summary>The largest voice payload one unreliable message can carry on the active transport.</summary>
        public static int MaxPayload
        {
            get
            {
                if (Transport.active == null)
                    return 0;
                int threshold = Transport.active.GetBatchThreshold(Channels.Unreliable);
                int max = Mathf.Min(NetworkMessages.MaxContentSize(Channels.Unreliable),
                    threshold - NetworkMessages.IdSize - Batcher.MaxMessageOverhead(threshold)) - FieldOverhead;
                return Mathf.Clamp(max, 0, PayloadCap);
            }
        }

        public static void RegisterServer()
        {
            buckets.Clear();
            NetworkServer.ReplaceHandler<VoiceUpMessage>(OnServerVoice, false);
        }

        public static void UnregisterServer()
        {
            buckets.Clear();
            IsMember = null;
            NetworkServer.UnregisterHandler<VoiceUpMessage>();
        }

        public static void ServerForget(int connectionId) => buckets.Remove(connectionId);

        public static void RegisterClient() => NetworkClient.ReplaceHandler<VoiceDownMessage>(OnClientVoice, false);

        public static void UnregisterClient() => NetworkClient.UnregisterHandler<VoiceDownMessage>();

        static void OnServerVoice(NetworkConnectionToClient conn, VoiceUpMessage msg)
        {
            // Only a crew member may speak (lobby or game); the speaker is this connection, whatever the packet says.
            if (conn == null || !conn.isAuthenticated || (IsMember != null ? !IsMember(conn) : conn.identity == null))
                return;
            int count = msg.data.Count;
            if (count <= 0 || count > MaxPayload || msg.codec > (byte)VoiceCodecId.Adpcm || msg.gain > 150)
            {
                Drop("bad size or codec");
                return;
            }
            VoiceChatConfig cfg = VoiceChatConfig.Get();
            if (!buckets.TryGetValue(conn.connectionId, out Bucket b))
            {
                b = new Bucket { tokens = cfg.maxBytesPerSecond, packets = MaxPacketsPerSecond, last = Time.unscaledTime };
                buckets[conn.connectionId] = b;
            }
            float now = Time.unscaledTime;
            b.tokens = Mathf.Min(cfg.maxBytesPerSecond, b.tokens + (now - b.last) * cfg.maxBytesPerSecond);
            b.packets = Mathf.Min(MaxPacketsPerSecond, b.packets + (now - b.last) * MaxPacketsPerSecond);
            b.last = now;
            // Charged with the header too, so a flood of tiny packets is capped as well.
            int cost = count + FieldOverhead;
            if (b.tokens < cost || b.packets < 1f)
            {
                Drop("over the rate cap");
                return;
            }
            b.tokens -= cost;
            b.packets -= 1f;

            var down = new VoiceDownMessage
            {
                speakerNetId = conn.identity != null ? conn.identity.netId : 0u,
                speakerConnectionId = conn.connectionId,
                seq = msg.seq,
                codec = msg.codec,
                gain = msg.gain,
                data = msg.data,
            };
            foreach (NetworkConnectionToClient other in NetworkServer.connections.Values)
            {
                if (other == null || other == conn || !other.isAuthenticated || (IsMember != null && !IsMember(other)))
                    continue;
                other.Send(down, Channels.Unreliable);
            }
        }

        static void OnClientVoice(VoiceDownMessage msg)
        {
            // The segment is only valid inside this handler: listeners decode/copy it at once.
            Received?.Invoke(msg);
        }

        static void Drop(string why)
        {
            droppedSinceLog++;
            if (Time.unscaledTime < nextDropLog)
                return;
            nextDropLog = Time.unscaledTime + 5f;
            Debug.LogWarning($"[Voice] dropped {droppedSinceLog} voice packet(s) on the server (last: {why}).");
            droppedSinceLog = 0;
        }
    }
}
