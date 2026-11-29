using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UnderPressure.Multiplayer
{
    /// <summary>
    /// A small status line (Steam name, host/connected, players) and the F2 friend invite list.
    /// </summary>
    /// <remarks>
    /// The in-game list (Solark's SteamInvitePanel idea) works even when the Steam overlay is not hooked into the
    /// game, which is common for a Spacewar (480) build started outside Steam. Drawn with IMGUI; local only.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class InviteOverlay : MonoBehaviour
    {
        const float RefreshSeconds = 2f;

        /// <summary>True while the invite list or the cabin's crew panel is open; the player takes no input then.</summary>
        public static bool IsOpen => listOpen || Menu.CrewPanel.IsOpen;
        static bool listOpen;

        List<SteamLobby.Friend> friends = new List<SteamLobby.Friend>();
        readonly HashSet<ulong> invited = new HashSet<ulong>();
        float nextRefresh;
        Vector2 scroll;
        GUIStyle small;

        void OnDisable() => listOpen = false;

        void Update()
        {
            Keyboard kb = Application.isFocused ? Keyboard.current : null;
            if (kb != null && kb.f2Key.wasPressedThisFrame)
            {
                // F2 opens the same themed invite panel as the button on the aft door (2026-11-29); the plain list is the
                // fallback when the panel has no look to build from.
                if (Menu.CrewPanel.CanOpen) { if (Menu.CrewPanel.IsOpen) Menu.CrewPanel.CloseAny(); else Menu.CrewPanel.Open(Menu.CrewPanel.Mode.Invite); }
                else SetOpen(!listOpen);
            }
            if (listOpen && kb != null && kb.escapeKey.wasPressedThisFrame)
                SetOpen(false);
            if (listOpen && Time.unscaledTime >= nextRefresh)
            {
                nextRefresh = Time.unscaledTime + RefreshSeconds;
                friends = SteamLobby.OnlineFriends();
            }
        }

        CursorLockMode lockBeforeOpen;
        bool cursorBeforeOpen;

        // Opening frees the cursor; closing puts back whatever it was (locked only if the player had it locked).
        void SetOpen(bool open)
        {
            if (open == listOpen)
                return;
            listOpen = open;
            nextRefresh = 0f;
            if (open)
            {
                lockBeforeOpen = Cursor.lockState;
                cursorBeforeOpen = Cursor.visible;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = lockBeforeOpen;
                Cursor.visible = cursorBeforeOpen;
            }
        }

        static string NetState()
        {
            if (SteamLobby.Joining) return "Arkadaşa katılınıyor...";
            if (NetworkServer.active && NetworkClient.active) return $"Host · {NetworkServer.connections.Count}/2 oyuncu";
            if (NetworkClient.isConnected) return "Arkadaşın denizaltısına bağlı";
            if (NetworkClient.active) return "Bağlanıyor...";
            return "Bağlantı yok";
        }

        void OnGUI()
        {
            small ??= new GUIStyle(GUI.skin.label) { fontSize = 13 };
            string line = $"{SteamBootstrap.Status} · {NetState()}";
            if (SteamBootstrap.Ready)
                line += " · F2: arkadaş davet et";
            if (!string.IsNullOrEmpty(SteamLobby.LastError))
                line += " · " + SteamLobby.LastError;
            GUI.Label(new Rect(10, 6, Screen.width - 20, 22), line, small);

            if (!listOpen)
                return;
            var area = new Rect(Screen.width / 2f - 220f, Screen.height / 2f - 240f, 440f, 480f);
            GUILayout.BeginArea(area, "Arkadaş davet et", GUI.skin.window);
            if (!SteamBootstrap.Ready)
            {
                GUILayout.Label("Steam çalışmıyor. Steam'i açıp oyunu yeniden başlat.");
            }
            else if (!SteamLobby.InLobby)
            {
                GUILayout.Label(NetworkServer.active ? "Steam lobisi hazırlanıyor..." : "Davet için host olman gerekiyor.");
            }
            else
            {
                if (SteamBootstrap.OverlayAvailable && GUILayout.Button("Steam davet penceresini aç"))
                    SteamLobby.OpenInviteOverlay();
                scroll = GUILayout.BeginScrollView(scroll);
                if (friends.Count == 0)
                    GUILayout.Label("Çevrimiçi arkadaş yok.");
                foreach (SteamLobby.Friend f in friends)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(f.name + (f.inThisGame ? "  (oyunda)" : ""), GUILayout.Width(260));
                    if (f.inRoom)
                        GUILayout.Label("odada");
                    else if (invited.Contains(f.id.m_SteamID))
                        GUILayout.Label("davet edildi");
                    else if (GUILayout.Button("DAVET") && SteamLobby.Invite(f.id))
                        invited.Add(f.id.m_SteamID);
                    GUILayout.EndHorizontal();
                }
                GUILayout.EndScrollView();
                GUILayout.Label("Not: Spacewar (480) ile arkadaşın daveti kabul etmeden önce oyunu açmış olmalı.");
            }
            if (GUILayout.Button("Kapat (F2)"))
                SetOpen(false);
            GUILayout.EndArea();
        }
    }
}
