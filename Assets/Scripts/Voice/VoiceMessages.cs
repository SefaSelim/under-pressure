using System;
using Mirror;

namespace UnderPressure.Voice
{
    /// <summary>
    /// A speaker's voice, client → server, on <see cref="Channels.Unreliable"/> about every 40 ms while they talk.
    /// <see cref="data"/> is a run of chunks (<see cref="VoiceCodec.WriteChunk"/>). The server never trusts who the
    /// speaker is: it takes that from the connection.
    /// </summary>
    public struct VoiceUpMessage : NetworkMessage
    {
        public ushort seq;
        public byte codec;
        /// <summary>The speaker's own mic level ×50 (50 = normal, 150 = ×3), applied by each listener.</summary>
        public byte gain;
        public ArraySegment<byte> data;
    }

    /// <summary>
    /// The same voice, server → every other player, on <see cref="Channels.Unreliable"/>. In the lobby (no player
    /// objects yet) <see cref="speakerNetId"/> is 0 and the voice is heard flat, without distance.
    /// </summary>
    public struct VoiceDownMessage : NetworkMessage
    {
        /// <summary>The speaker's player object.</summary>
        public uint speakerNetId;
        /// <summary>The speaker's connection id (names them in the speaking marker, from the lobby roster).</summary>
        public int speakerConnectionId;
        public ushort seq;
        public byte codec;
        /// <summary>The speaker's mic level ×50 (checked by the server: at most 150).</summary>
        public byte gain;
        public ArraySegment<byte> data;
    }
}
