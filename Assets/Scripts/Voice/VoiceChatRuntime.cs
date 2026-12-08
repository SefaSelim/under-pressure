using System;
using System.Collections.Generic;
using Mirror;
using UnderPressure.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

namespace UnderPressure.Voice
{
    /// <summary>
    /// Voice chat for as long as this computer is connected to a room (MAIN_GDD › Ses iletişimi — yakın ses): made by
    /// the network manager when the client starts, gone when it stops. Sends the local microphone's chunks to the
    /// server every <see cref="VoiceChatConfig.sendInterval"/> with this player's mic level. Incoming voice: in the
    /// lobby (nobody has a body yet) it plays flat, one voice per crew member, so the crew can hear and set each
    /// other's levels; in the game it plays from the speaker's head (<see cref="VoicePlayback.For"/>), by distance.
    /// Each voice is scaled by the speaker's mic level × this player's level for that speaker. Draws the speaking
    /// marker in the game (bottom left). Local presentation; the network part is <see cref="VoiceRelay"/>.
    /// </summary>
    public sealed class VoiceChatRuntime : MonoBehaviour
    {
        VoiceChatConfig cfg;
        byte[] payload = new byte[1024];
        int payloadLength;
        VoiceCodecId payloadCodec;
        ushort seq;
        float nextSend;

        // Diagnostics: one log line every few seconds while voice moves (sent / received packets).
        int sentPackets, receivedPackets, chunksIn;
        float nextStatsLog;

        // Speaking marker
        readonly Dictionary<int, float> heard = new Dictionary<int, float>();   // connection id → last packet time
        readonly List<Text> lines = new List<Text>();
        RectTransform panel;
        Font font;
        float nextHudRefresh;

        // Lobby voices, by speaker connection id (flat; dropped once this player is in the game).
        readonly Dictionary<int, VoicePlayback> flat = new Dictionary<int, VoicePlayback>();
        static VoiceChatRuntime instance;
        static readonly Dictionary<int, float> lastHeard = new Dictionary<int, float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            lastHeard.Clear();
        }

        /// <summary>The client started (lobby or game): voice chat runs until <see cref="End"/>.</summary>
        public static void Begin()
        {
            if (instance != null)
                return;
            var go = new GameObject("VoiceChat (runtime)");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<VoiceChatRuntime>();
        }

        public static void End()
        {
            lastHeard.Clear();
            if (instance != null)
                Destroy(instance.gameObject);
            instance = null;
        }

        /// <summary>Did this crew member's voice arrive just now (the lobby's speaking mark)?</summary>
        public static bool IsSpeaking(int connectionId)
        {
            if (connectionId == UPNetworkManager.LocalConnectionId)
                return VoiceInput.IsTransmitting;
            return lastHeard.TryGetValue(connectionId, out float t) && Time.unscaledTime - t <= VoiceChatConfig.Get().speakingHold;
        }

        void OnEnable()
        {
            cfg = VoiceChatConfig.Get();
            VoiceInput.AcquireSender();
            VoiceInput.Chunk += OnChunk;
            VoiceRelay.Received += OnReceived;
            BuildHud();
            Debug.Log($"[Voice] voice chat on (steam {VoiceInput.UsesSteam}, mode {VoiceChatSettings.Mode}, " +
                      $"mics: {string.Join(", ", Microphone.devices ?? new string[0])})");
        }

        void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        void OnDisable()
        {
            VoiceInput.Chunk -= OnChunk;
            VoiceRelay.Received -= OnReceived;
            VoiceInput.ReleaseSender();
        }

        // ------------------------------------------------------------------ sending

        void OnChunk(VoiceCodecId codec, byte[] data, int length)
        {
            if (!NetworkClient.isConnected)
                return;
            int max = VoiceRelay.MaxPayload;
            if (max <= 0 || length + 2 > max)
                return;   // cannot fit one packet: drop (only after a long hitch)
            if (payload.Length < max)
                Array.Resize(ref payload, max);
            if (payloadLength > 0 && (codec != payloadCodec || payloadLength + 2 + length > max))
                Flush();
            chunksIn++;
            payloadCodec = codec;
            payloadLength = VoiceCodec.WriteChunk(payload, payloadLength, data, 0, length);
        }

        void Flush()
        {
            if (payloadLength <= 0)
                return;
            if (!NetworkClient.isConnected)
            {
                payloadLength = 0;
                return;
            }
            NetworkClient.Send(new VoiceUpMessage
            {
                seq = seq++,
                codec = (byte)payloadCodec,
                gain = (byte)Mathf.Clamp(Mathf.RoundToInt(VoiceChatSettings.ToGain(VoiceChatSettings.MicVolume) * 50f), 0, 150),
                data = new ArraySegment<byte>(payload, 0, payloadLength),
            }, Channels.Unreliable);
            sentPackets++;
            payloadLength = 0;
        }

        void LateUpdate()
        {
            // VoiceInput reads the mic in Update; gathered chunks go out on a fixed beat, not every frame.
            if (Time.unscaledTime >= nextSend)
            {
                nextSend = Time.unscaledTime + Mathf.Max(0.01f, cfg.sendInterval);
                Flush();
            }
            if (Time.unscaledTime >= nextStatsLog)
            {
                nextStatsLog = Time.unscaledTime + 3f;
                if (sentPackets > 0 || receivedPackets > 0 || chunksIn > 0 || VoiceInput.IsTransmitting)
                    Debug.Log($"[Voice] last 3 s: mic chunks {chunksIn}, sent {sentPackets}, received {receivedPackets}, " +
                              $"transmitting {VoiceInput.IsTransmitting}, level {VoiceInput.Level:0.00}, steam {VoiceInput.UsesSteam}; playback: {VoicePlayback.TakeStats()}");
                sentPackets = receivedPackets = chunksIn = 0;
            }
            if (flat.Count > 0 && NetworkClient.localPlayer != null)
                DropFlat();   // in the game now: voices come from the bodies
            if (Time.unscaledTime >= nextHudRefresh)
            {
                nextHudRefresh = Time.unscaledTime + 0.1f;
                RefreshHud();
            }
        }

        // ------------------------------------------------------------------ receiving

        void OnReceived(VoiceDownMessage msg)
        {
            receivedPackets++;
            if (msg.speakerConnectionId == UPNetworkManager.LocalConnectionId)
                return;
            string name = NameOf(UPNetworkManager.Members, msg.speakerConnectionId, null);
            float gain = msg.gain / 50f * VoiceChatSettings.ToGain(VoiceChatSettings.PlayerVolume(name));
            VoicePlayback target;
            if (NetworkClient.localPlayer != null)
            {
                // in the game: only from a body (a speaker not spawned here yet is skipped, never heard flat)
                if (msg.speakerNetId == 0 || !NetworkClient.spawned.TryGetValue(msg.speakerNetId, out NetworkIdentity speaker)
                    || speaker == null || speaker.isLocalPlayer)
                    return;
                target = VoicePlayback.For(speaker.gameObject);
            }
            else if (!flat.TryGetValue(msg.speakerConnectionId, out target) || target == null)
            {
                target = VoicePlayback.Flat(transform, "LobbyVoice " + msg.speakerConnectionId);
                flat[msg.speakerConnectionId] = target;
            }
            target.Receive(msg.seq, msg.codec, gain, msg.data);
            heard[msg.speakerConnectionId] = Time.unscaledTime;
            lastHeard[msg.speakerConnectionId] = Time.unscaledTime;
        }

        void DropFlat()
        {
            foreach (VoicePlayback v in flat.Values)
                if (v != null)
                    Destroy(v.gameObject);
            flat.Clear();
        }

        // ------------------------------------------------------------------ speaking marker

        void BuildHud()
        {
            if (panel != null)
                return;
            var canvasGo = new GameObject("VoiceHud");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 49;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var p = new GameObject("Speakers", typeof(RectTransform));
            panel = (RectTransform)p.transform;
            panel.SetParent(canvasGo.transform, false);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0f, 0f);
            panel.anchoredPosition = new Vector2(28f, 28f);
            panel.sizeDelta = new Vector2(420f, 200f);
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        Text Line(int i)
        {
            while (lines.Count <= i)
            {
                var go = new GameObject("Speaker" + lines.Count, typeof(RectTransform));
                var rt = (RectTransform)go.transform;
                rt.SetParent(panel, false);
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(0f, lines.Count * 34f);
                rt.sizeDelta = new Vector2(420f, 32f);
                var t = go.AddComponent<Text>();
                t.font = font;
                t.fontSize = 24;
                t.fontStyle = FontStyle.Bold;
                t.alignment = TextAnchor.MiddleLeft;
                t.raycastTarget = false;
                var shadow = go.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
                lines.Add(t);
            }
            return lines[i];
        }

        void RefreshHud()
        {
            if (panel == null)
                return;
            // flat lobby voices whose speaker left
            if (flat.Count > 0)
                foreach (int id in new List<int>(flat.Keys))
                    if (!IsMemberId(id))
                    {
                        if (flat[id] != null)
                            Destroy(flat[id].gameObject);
                        flat.Remove(id);
                    }
            // the lobby shows who talks in its own roster; this marker is for the game
            panel.gameObject.SetActive(NetworkClient.localPlayer != null);
            if (NetworkClient.localPlayer == null)
                return;
            int n = 0;
            float hold = cfg.speakingHold;
            if (VoiceInput.IsTransmitting)
                Show(n++, LocalName(), true);
            IReadOnlyList<LobbyMember> members = UPNetworkManager.Members;
            foreach (KeyValuePair<int, float> kv in heard)
            {
                if (Time.unscaledTime - kv.Value > hold)
                    continue;
                Show(n++, NameOf(members, kv.Key, "Denizci"), false);
            }
            for (int i = n; i < lines.Count; i++)
                lines[i].enabled = false;
        }

        void Show(int i, string who, bool self)
        {
            Text t = Line(i);
            t.enabled = true;
            t.text = "● " + who;
            t.color = self ? new Color(1f, 0.55f, 0.35f, 0.95f) : new Color(0.75f, 1f, 0.75f, 0.95f);
        }

        static string LocalName() => UPNetworkManager.TryGetLocalMember(out LobbyMember m) && !string.IsNullOrEmpty(m.playerName) ? m.playerName : "Sen";

        static bool IsMemberId(int connectionId)
        {
            foreach (LobbyMember m in UPNetworkManager.Members)
                if (m.connectionId == connectionId)
                    return true;
            return false;
        }

        static string NameOf(IReadOnlyList<LobbyMember> members, int connectionId, string fallback)
        {
            if (members != null)
                for (int i = 0; i < members.Count; i++)
                    if (members[i].connectionId == connectionId && !string.IsNullOrEmpty(members[i].playerName))
                        return members[i].playerName;
            return fallback;
        }
    }
}
