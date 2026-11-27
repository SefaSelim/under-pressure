#if !DISABLESTEAMWORKS
using System;
using System.Runtime.InteropServices;
using Steamworks;
using UnityEngine;

namespace Mirror.FizzySteam
{
    public abstract class NextCommon : IDisposable
    {
        private const int MAX_PACKET_SIZE = Constants.k_cbMaxSteamNetworkingSocketsMessageSizeSend;

        protected const int MAX_MESSAGES = 256;

        private readonly byte[] buffer;
        private readonly GCHandle pinnedBuffer;
        private readonly IntPtr bufferPtr;

        private bool disposed = false;

        public NextCommon()
        {
            buffer = new byte[MAX_PACKET_SIZE];
            pinnedBuffer = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            bufferPtr = pinnedBuffer.AddrOfPinnedObject();
        }

        protected EResult SendSocket(HSteamNetConnection conn, ArraySegment<byte> segment, int channelId)
        {
            int packetSize = segment.Count + 1;

            if (packetSize > MAX_PACKET_SIZE)
            {
                Debug.LogError($"Attempted to send oversize packet with {packetSize} bytes on channel with ID {channelId}.");
                return EResult.k_EResultFail;
            }

            Array.Copy(segment.Array, segment.Offset, buffer, 0, segment.Count);
            buffer[segment.Count] = (byte)channelId;

            // Solark: no Nagle delay. Mirror already gathers each frame's messages into batches, so Steam's own wait
            // (up to NagleTime, 5 ms) only added latency.
            int sendFlag = channelId == Channels.Unreliable ? Constants.k_nSteamNetworkingSend_UnreliableNoNagle : Constants.k_nSteamNetworkingSend_ReliableNoNagle;

#if UNITY_SERVER
            EResult res = SteamGameServerNetworkingSockets.SendMessageToConnection(conn, pData, (uint)data.Length, sendFlag, out long _);
#else
            EResult res = SteamNetworkingSockets.SendMessageToConnection(conn, bufferPtr, (uint)packetSize, sendFlag, out long _);
#endif

            if (res != EResult.k_EResultOK)
            {
                Debug.LogWarning($"Send issue: {res}");
            }

            return res;
        }

        protected (ArraySegment<byte>, int) ProcessMessage(IntPtr ptrs)
        {
            SteamNetworkingMessage_t data = Marshal.PtrToStructure<SteamNetworkingMessage_t>(ptrs);
            int packetSize = data.m_cbSize;

            // Not sure if this is a good way to handle oversize packets
            //if (packetSize > MAX_PACKET_SIZE)
            //{
            //    Debug.LogWarning($"Attempted to process oversize packet with {packetSize} bytes. Receiving an unreliable packet of size zero.");
            //    return (ArraySegment<byte>.Empty, Channels.Unreliable);
            //}

            Marshal.Copy(data.m_pData, buffer, 0, data.m_cbSize);
            SteamNetworkingMessage_t.Release(ptrs);

            var segment = new ArraySegment<byte>(buffer, 0, packetSize - 1);
            int channelId = buffer[packetSize - 1];
            return (segment, channelId);
        }

        /// <summary>
        /// Solark: one line on a connection from Steam: ping, quality both ways (share of packets that arrive), send
        /// rate, bytes waiting to go and reliable bytes not yet acknowledged. For the log only.
        /// </summary>
        protected static string StatusLine(HSteamNetConnection conn)
        {
            var status = new SteamNetConnectionRealTimeStatus_t();
            var lanes = new SteamNetConnectionRealTimeLaneStatus_t();
#if UNITY_SERVER
            EResult res = SteamGameServerNetworkingSockets.GetConnectionRealTimeStatus(conn, ref status, 0, ref lanes);
#else
            EResult res = SteamNetworkingSockets.GetConnectionRealTimeStatus(conn, ref status, 0, ref lanes);
#endif
            if (res != EResult.k_EResultOK)
                return $"no status ({res})";
            return $"{status.m_eState} ping {status.m_nPing} ms, quality local {status.m_flConnectionQualityLocal:0.00} remote {status.m_flConnectionQualityRemote:0.00}, " +
                   $"out {status.m_flOutBytesPerSec / 1024f:0.0} KB/s in {status.m_flInBytesPerSec / 1024f:0.0} KB/s, rate {status.m_nSendRateBytesPerSecond / 1024} KB/s, " +
                   $"pending unreliable {status.m_cbPendingUnreliable} reliable {status.m_cbPendingReliable}, unacked reliable {status.m_cbSentUnackedReliable}, " +
                   $"queue {status.m_usecQueueTime.m_SteamNetworkingMicroseconds / 1000} ms";
        }

        public virtual void Dispose()
        {
            if (disposed)
            {
                return;
            }

            pinnedBuffer.Free();
            disposed = true;
        }
    }
}
#endif // !DISABLESTEAMWORKS