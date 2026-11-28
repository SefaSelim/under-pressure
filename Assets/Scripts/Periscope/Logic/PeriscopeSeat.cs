using System;

namespace UnderPressure.Periscope.Logic
{
    /// <summary>Why a request to look through the periscope was turned down (or that it was accepted).</summary>
    public enum PeriscopeUseResult
    {
        Accepted = 0,
        /// <summary>Someone else is looking through it (MAIN_GDD › Periskop: the other player sees "dolu").</summary>
        Busy = 1,
        /// <summary>No player id (0 is "nobody").</summary>
        NoPlayer = 2,
        /// <summary>This player is already using it (repeat request).</summary>
        AlreadyUsing = 3,
    }

    /// <summary>
    /// Who looks through the periscope and where it points (MAIN_GDD › Periskop). Only one player at a time: while
    /// one looks, the other is refused ("dolu", user decision 2026-11-28). The user turns it a full 360°; only the
    /// user may turn it. The ship's power does not matter here at all (user decision 2026-11-28: a power cut does not
    /// affect the view, the player keeps looking). Plain C#, no Unity, so it is unit-tested.
    /// </summary>
    public sealed class PeriscopeSeat
    {
        /// <summary>The player looking through it (a netId), 0 when free.</summary>
        public uint User { get; private set; }

        /// <summary>Where it points, degrees 0 ≤ yaw &lt; 360 (0 = the bow).</summary>
        public float Yaw { get; private set; }

        public bool Free => User == 0;

        public PeriscopeUseResult TryUse(uint player)
        {
            if (player == 0)
                return PeriscopeUseResult.NoPlayer;
            if (User == player)
                return PeriscopeUseResult.AlreadyUsing;
            if (User != 0)
                return PeriscopeUseResult.Busy;
            User = player;
            return PeriscopeUseResult.Accepted;
        }

        /// <summary>The user steps away (E / Esc). Anyone else asking is ignored. True when it was freed.</summary>
        public bool Leave(uint player)
        {
            if (player == 0 || player != User)
                return false;
            User = 0;
            return true;
        }

        /// <summary>The user left the game or walked out of range: free it whoever asks (server housekeeping).</summary>
        public void Release() => User = 0;

        /// <summary>Only the user turns the periscope. True when the yaw was taken.</summary>
        public bool SetYaw(uint player, float yaw)
        {
            if (player == 0 || player != User || float.IsNaN(yaw) || float.IsInfinity(yaw))
                return false;
            Yaw = Wrap(yaw);
            return true;
        }

        /// <summary>Any angle into 0 ≤ a &lt; 360.</summary>
        public static float Wrap(float degrees)
        {
            if (float.IsNaN(degrees) || float.IsInfinity(degrees))
                return 0f;
            float a = degrees % 360f;
            if (a < 0f)
                a += 360f;
            return a >= 360f ? 0f : a;
        }

        /// <summary>Signed shortest turn from <paramref name="from"/> to <paramref name="to"/>, −180 &lt; d ≤ 180.</summary>
        public static float Delta(float from, float to)
        {
            float d = Wrap(to - from);
            return d > 180f ? d - 360f : d;
        }

        /// <summary>
        /// Moves <paramref name="current"/> toward <paramref name="target"/> the short way round (359° → 1° is a 2°
        /// turn, never 358°), exponentially at <paramref name="rate"/> per second. Used to draw the other player's turn.
        /// </summary>
        public static float Follow(float current, float target, float rate, float dt)
        {
            if (rate <= 0f || dt <= 0f)
                return Wrap(current);
            float k = 1f - (float)Math.Exp(-rate * dt);
            return Wrap(current + Delta(current, target) * k);
        }
    }
}
