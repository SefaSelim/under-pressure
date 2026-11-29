using System;
using System.Collections.Generic;

namespace UnderPressure.Torpedo.Logic
{
    /// <summary>A 2D point or direction on the sea plane (x = east, y = north, i.e. world x / world z), metres.</summary>
    [Serializable]
    public struct Vec2
    {
        public float x, y;
        public Vec2(float x, float y) { this.x = x; this.y = y; }
        public static Vec2 operator +(Vec2 a, Vec2 b) => new Vec2(a.x + b.x, a.y + b.y);
        public static Vec2 operator -(Vec2 a, Vec2 b) => new Vec2(a.x - b.x, a.y - b.y);
        public static Vec2 operator *(Vec2 a, float k) => new Vec2(a.x * k, a.y * k);
        public float Length => (float)Math.Sqrt(x * x + y * y);
        public float SqrLength => x * x + y * y;
        public static readonly Vec2 Zero = new Vec2(0f, 0f);
        public override string ToString() => $"({x:F1}, {y:F1})";
    }

    public enum ContactKind : byte { EnemySub = 0, EnemyTorpedo = 1, OwnTorpedo = 2 }

    /// <summary>One thing on the sonar: an American submarine, an American torpedo, or one of ours in flight.</summary>
    public sealed class Contact
    {
        public ushort id;
        public ContactKind kind;
        public Vec2 pos;
        /// <summary>Course in degrees, clockwise from north (the same convention as the submarine's heading).</summary>
        public float heading;
        public float speed;
        public float age;
        // enemy sub
        public float nextFire;
        // enemy torpedo
        public float closest = float.MaxValue;
        // own torpedo
        public Vec2 target;

        public Vec2 Velocity => TorpedoMath.Dir(heading) * speed;
    }

    public enum BattleEventKind : byte
    {
        WaveStarted, WaveEnded, Fired, DryFire, Detonated, Killed, EnemyLaunched, TorpedoMissed, HullHit, Sunk
    }

    public struct BattleEvent
    {
        public BattleEventKind kind;
        public Vec2 pos;
        public int value;      // kills on Detonated, hull hits so far on HullHit, wave number on WaveStarted
        public ushort id;
        public ContactKind contactKind;
        public override string ToString() => $"{kind} {pos} v={value} id={id}";
    }

    /// <summary>Numbers of the counter-torpedo battle (MAIN_GDD › Karşı torpido). Starting values; tune by playing.</summary>
    [Serializable]
    public sealed class TorpedoSettings
    {
        // the screen and the crosshair
        public float screenRange = 120f;          // m from the centre to the scope's rim
        public float blastRadius = 14f;           // m; the crosshair ring is drawn this size
        public float aimMaxSpeed = 0.45f;          // scope radii per second at full tilt
        public float aimExponent = 2f;          // small tilt = slow, fine aiming
        public float aimResponse = 12f;            // 1/s, how fast the crosshair's speed follows the stick
        public float stickDeadZone = 0.1f;

        // our tube
        public float reloadSeconds = 4f;
        public float ownSpeed = 8.1f;              // m/s; user: three times the American torpedo (2.7)
        public float ownFuseRadius = 6f;           // m: it also blows up when it passes this close to an American contact

        // American torpedo
        public float enemyTorpedoSpeed = 2.7f;       // user: 70 % slower than the first 9 m/s
        public float enemyTorpedoTurn = 12f;       // deg/s
        public float hitRadius = 4f;
        public float missRunout = 40f;             // m past its closest point → it is gone
        public float enemyTorpedoLife = 100f;        // long enough to cross the scope at the slow speed
        public float spawnRangeMin = 104f;
        public float spawnRangeMax = 114f;

        // American submarine
        public float subSpeed = 2f;
        public float subHoldRange = 95f;           // stops closing in here (its torpedo then needs ~35 s to arrive)
        public float subFirstFire = 8f;
        public float subFireInterval = 45f;         // user: 15 s, then doubled to 30, then ×1.5 to 45 (2026-11-29)

        // waves
        public float firstWaveDelay = 30f;         // seconds of open sonar before the first wave
        public float waveGapMin = 60f;
        public float waveGapMax = 75f;
        public float secondSpawnDelay = 6f;        // the second submarine of a wave comes this much later
        public float minBearingApart = 90f;        // deg between two submarines of one wave

        public int hullMax = 4;
    }

    /// <summary>
    /// The counter-torpedo battle (MAIN_GDD › Karşı torpido), pure rules with no Unity: American contacts come in waves,
    /// the crosshair moves by the joystick's tilt, our torpedo flies to where the crosshair was and blows up everything
    /// within the blast radius; an American torpedo that reaches the hull is a hit and four hits sink the boat.
    /// </summary>
    /// <remarks>
    /// The crosshair lives in scope coordinates: a unit disc, +x to the right of the bow, +y towards the bow ("burun
    /// yukarı", user decision 2026-11-28). Contacts live on the sea plane (world x, world z), so a turning or moving
    /// submarine changes where they are on the scope; this is what lets a hard turn make a torpedo miss (the rule the user
    /// kept). The threats only advance while the sonar is live (unlocked and powered); our tube reloads regardless.
    /// </remarks>
    public sealed class TorpedoBattle
    {
        public readonly TorpedoSettings s;
        readonly Random rng;
        readonly List<Contact> contacts = new List<Contact>();
        readonly List<BattleEvent> events = new List<BattleEvent>();
        readonly List<PendingSpawn> pending = new List<PendingSpawn>();
        ushort nextId = 1;
        Vec2 aimVelocity;

        struct PendingSpawn { public ContactKind kind; public float bearing; public float at; }

        public TorpedoBattle(TorpedoSettings settings, int seed = 0)
        {
            s = settings ?? new TorpedoSettings();
            rng = new Random(seed);
            waveTimer = s.firstWaveDelay;
        }

        public IReadOnlyList<Contact> Contacts => contacts;
        /// <summary>What happened since the last <see cref="ClearEvents"/>.</summary>
        public IReadOnlyList<BattleEvent> Events => events;
        public void ClearEvents() => events.Clear();

        public Vec2 Aim { get; private set; }
        public Vec2 Stick { get; private set; }
        public float ReloadLeft { get; private set; }
        public bool TubeReady => ReloadLeft <= 0f;
        public int Hits { get; private set; }
        public bool Sunk { get; private set; }

        /// <summary>
        /// While true an American torpedo reaching the hull still makes a hit event (shake, sound) but does not count:
        /// no damage, no sinking. Set during the start-of-game tutorial's torpedo lesson (user, 2026-11-29).
        /// </summary>
        public bool NoHullDamage { get; set; }

        /// <summary>
        /// Once armed, the American submarines and torpedoes keep moving, firing and starting waves while the sonar is
        /// closed (locked by a code change or dark in a power cut), unseen (user, 2026-11-29). Off: they freeze.
        /// </summary>
        public bool ThreatsWhileSonarClosed { get; set; }
        public bool WaveActive { get; private set; }
        public int WaveNumber { get; private set; }
        /// <summary>True once the sonar has been live at least once (the first wave counts from then).</summary>
        public bool Armed { get; private set; }
        float waveTimer;
        float waveClock;
        public float WaveTimer => waveTimer;

        /// <summary>A wave may start now: the caller checks the mandatory-event gap and then calls <see cref="BeginWave"/>.</summary>
        public bool WaveDue => Armed && !WaveActive && !Sunk && waveTimer <= 0f;

        public bool AnyEnemyTorpedo
        {
            get { foreach (Contact c in contacts) if (c.kind == ContactKind.EnemyTorpedo) return true; return false; }
        }

        public bool AnyEnemy
        {
            get { foreach (Contact c in contacts) if (c.kind != ContactKind.OwnTorpedo) return true; return false; }
        }

        // ------------------------------------------------------------ input

        /// <summary>Joystick tilt, x right, y forward; the length is clamped to 1.</summary>
        public void SetStick(Vec2 tilt)
        {
            float l = tilt.Length;
            Stick = l > 1f ? tilt * (1f / l) : tilt;
        }

        /// <summary>Puts the crosshair somewhere (tests, a late reset). Clamped to the scope.</summary>
        public void SetAim(Vec2 aim)
        {
            float l = aim.Length;
            Aim = l > 1f ? aim * (1f / l) : aim;
        }

        /// <summary>The button: fires at the crosshair if the tube is loaded and the ship has power.</summary>
        public bool TryFire(Vec2 subPos, float subHeading, bool powered)
        {
            if (Sunk || !powered || !TubeReady)
            {
                Add(BattleEventKind.DryFire, subPos);
                return false;
            }
            Vec2 target = ScopeToWorld(Aim, subPos, subHeading);
            var c = new Contact
            {
                id = nextId++, kind = ContactKind.OwnTorpedo, pos = subPos, target = target, speed = s.ownSpeed,
                heading = TorpedoMath.HeadingOf(target - subPos)
            };
            contacts.Add(c);
            ReloadLeft = s.reloadSeconds;
            Add(BattleEventKind.Fired, target, 0, c.id, c.kind);
            return true;
        }

        /// <summary>Starts the next wave now (also the dev key and the forced start).</summary>
        public void BeginWave(Vec2 subPos, float subHeading)
        {
            if (Sunk || WaveActive)
                return;
            WaveActive = true;
            waveClock = 0f;
            // Only American submarines come in a wave; every American torpedo is one a submarine on the scope fired
            // (user decision 2026-11-28: no torpedo without a submarine). 1 sub → 1 sub → 2 subs, then again.
            int kind = WaveNumber % 3;
            WaveNumber++;
            float b0 = (float)(rng.NextDouble() * 360.0);
            float apart = s.minBearingApart + (float)(rng.NextDouble() * (360.0 - 2.0 * s.minBearingApart));
            float b1 = TorpedoMath.Wrap360(b0 + apart);
            Queue(ContactKind.EnemySub, b0, 0f);
            if (kind == 2)
                Queue(ContactKind.EnemySub, b1, s.secondSpawnDelay);
            Add(BattleEventKind.WaveStarted, subPos, WaveNumber);
            SpawnDue(subPos, subHeading);
        }

        /// <summary>Dev/test hook: a hull hit as if a torpedo had arrived from <paramref name="from"/>.</summary>
        public void ForceHullHit(Vec2 from)
        {
            if (Sunk)
                return;
            Hits++;
            Add(BattleEventKind.HullHit, from, Hits, 0, ContactKind.EnemyTorpedo);
            if (Hits >= s.hullMax)
            {
                Sunk = true;
                Add(BattleEventKind.Sunk, from, Hits);
            }
        }

        void Queue(ContactKind kind, float relBearing, float at) =>
            pending.Add(new PendingSpawn { kind = kind, bearing = relBearing, at = at });

        // ------------------------------------------------------------ time

        /// <param name="dt">seconds</param>
        /// <param name="subPos">the submarine on the sea plane (world x, z)</param>
        /// <param name="subHeading">degrees clockwise from north</param>
        /// <param name="sonarLive">sonar unlocked and powered: only then do the threats move and waves count down</param>
        public void Tick(float dt, Vec2 subPos, float subHeading, bool sonarLive)
        {
            if (dt <= 0f)
                return;
            TickAim(dt);
            if (ReloadLeft > 0f)
                ReloadLeft = Math.Max(0f, ReloadLeft - dt);
            if (Sunk)
                return;

            TickOwnTorpedoes(dt);
            if (sonarLive)
                Armed = true;   // the American side only starts once the sonar has been opened the first time
            // Old rule (2026-11-28): the threats froze while the sonar was closed. New (user, 2026-11-29): once armed
            // they keep coming even when the sonar is locked or dark (ThreatsWhileSonarClosed, set by the game).
            if (!sonarLive && !(ThreatsWhileSonarClosed && Armed))
                return;

            if (WaveActive)
            {
                waveClock += dt;
                SpawnDue(subPos, subHeading);
            }
            else if (waveTimer > 0f)
                waveTimer = Math.Max(0f, waveTimer - dt);

            TickEnemies(dt, subPos);

            if (WaveActive && pending.Count == 0 && !AnyEnemy)
            {
                WaveActive = false;
                waveTimer = s.waveGapMin + (float)(rng.NextDouble() * (s.waveGapMax - s.waveGapMin));
                Add(BattleEventKind.WaveEnded, subPos, WaveNumber);
            }
        }

        void TickAim(float dt)
        {
            Vec2 st = Stick;
            float l = st.Length;
            Vec2 want = Vec2.Zero;
            if (l > s.stickDeadZone)
            {
                float k = (l - s.stickDeadZone) / (1f - s.stickDeadZone);
                float speed = s.aimMaxSpeed * (float)Math.Pow(Math.Min(1f, k), s.aimExponent);
                want = st * (speed / l);
            }
            float a = 1f - (float)Math.Exp(-s.aimResponse * dt);
            aimVelocity = aimVelocity + (want - aimVelocity) * a;
            Vec2 next = Aim + aimVelocity * dt;
            float nl = next.Length;
            if (nl > 1f)
            {
                next = next * (1f / nl);
                aimVelocity = Vec2.Zero;
            }
            Aim = next;
        }

        readonly List<Vec2> blasts = new List<Vec2>();

        void TickOwnTorpedoes(float dt)
        {
            blasts.Clear();
            for (int i = contacts.Count - 1; i >= 0; i--)
            {
                Contact c = contacts[i];
                if (c.kind != ContactKind.OwnTorpedo)
                    continue;
                c.age += dt;
                Vec2 to = c.target - c.pos;
                float step = c.speed * dt;
                if (to.Length <= step)
                {
                    contacts.RemoveAt(i);
                    blasts.Add(c.target);   // blow up after the loop: a blast removes contacts the loop still walks
                    continue;
                }
                c.pos = c.pos + to * (step / to.Length);
                // a contact fuse: on the way it blows up next to an American contact (head-on meets with a torpedo
                // coming at us happen before the aim point)
                if (NearEnemy(c.pos, s.ownFuseRadius))
                {
                    contacts.RemoveAt(i);
                    blasts.Add(c.pos);
                }
            }
            foreach (Vec2 at in blasts)
                Detonate(at);
        }

        bool NearEnemy(Vec2 at, float radius)
        {
            float r2 = radius * radius;
            foreach (Contact e in contacts)
                if (e.kind != ContactKind.OwnTorpedo && (e.pos - at).SqrLength <= r2)
                    return true;
            return false;
        }

        void Detonate(Vec2 at)
        {
            int kills = 0;
            float r2 = s.blastRadius * s.blastRadius;
            for (int i = contacts.Count - 1; i >= 0; i--)
            {
                Contact c = contacts[i];
                if (c.kind == ContactKind.OwnTorpedo || (c.pos - at).SqrLength > r2)
                    continue;
                contacts.RemoveAt(i);
                kills++;
                Add(BattleEventKind.Killed, c.pos, 0, c.id, c.kind);
            }
            Add(BattleEventKind.Detonated, at, kills);
        }

        void SpawnDue(Vec2 subPos, float subHeading)
        {
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (pending[i].at > waveClock)
                    continue;
                PendingSpawn p = pending[i];
                pending.RemoveAt(i);
                float range = s.spawnRangeMin + (float)(rng.NextDouble() * (s.spawnRangeMax - s.spawnRangeMin));
                Vec2 pos = subPos + TorpedoMath.Dir(subHeading + p.bearing) * range;
                var c = new Contact { id = nextId++, kind = p.kind, pos = pos, heading = TorpedoMath.HeadingOf(subPos - pos) };
                if (p.kind == ContactKind.EnemyTorpedo)
                    c.speed = s.enemyTorpedoSpeed;
                else
                {
                    c.speed = s.subSpeed;
                    c.nextFire = s.subFirstFire;
                }
                contacts.Add(c);
            }
        }

        void TickEnemies(float dt, Vec2 subPos)
        {
            for (int i = contacts.Count - 1; i >= 0; i--)
            {
                Contact c = contacts[i];
                if (c.kind == ContactKind.OwnTorpedo)
                    continue;
                c.age += dt;
                Vec2 to = subPos - c.pos;
                float dist = to.Length;
                if (c.kind == ContactKind.EnemySub)
                {
                    c.heading = TorpedoMath.HeadingOf(to);
                    c.speed = dist > s.subHoldRange ? s.subSpeed : 0f;
                    c.pos = c.pos + c.Velocity * dt;
                    if (c.age >= c.nextFire)
                    {
                        c.nextFire = c.age + s.subFireInterval;
                        var t = new Contact
                        {
                            id = nextId++, kind = ContactKind.EnemyTorpedo, pos = c.pos, heading = c.heading,
                            speed = s.enemyTorpedoSpeed
                        };
                        contacts.Add(t);
                        Add(BattleEventKind.EnemyLaunched, c.pos, 0, t.id, t.kind);
                    }
                    continue;
                }

                // American torpedo: turns towards the hull at a limited rate, so a hard turn can make it miss.
                float want = TorpedoMath.HeadingOf(to);
                float diff = TorpedoMath.DeltaAngle(c.heading, want);
                float maxTurn = s.enemyTorpedoTurn * dt;
                c.heading = TorpedoMath.Wrap360(c.heading + Math.Max(-maxTurn, Math.Min(maxTurn, diff)));
                c.pos = c.pos + c.Velocity * dt;
                dist = (subPos - c.pos).Length;
                if (dist <= s.hitRadius)
                {
                    contacts.RemoveAt(i);
                    if (NoHullDamage)
                    {
                        // Tutorial (user, 2026-11-29): the hit is felt and heard, but the hull takes no damage.
                        Add(BattleEventKind.HullHit, c.pos, Hits, c.id, c.kind);
                        continue;
                    }
                    Hits++;
                    Add(BattleEventKind.HullHit, c.pos, Hits, c.id, c.kind);
                    if (Hits >= s.hullMax)
                    {
                        Sunk = true;
                        Add(BattleEventKind.Sunk, subPos, Hits);
                        return;
                    }
                    continue;
                }
                c.closest = Math.Min(c.closest, dist);
                if (dist > c.closest + s.missRunout || c.age > s.enemyTorpedoLife)
                {
                    contacts.RemoveAt(i);
                    Add(BattleEventKind.TorpedoMissed, c.pos, 0, c.id, c.kind);
                }
            }
        }

        void Add(BattleEventKind kind, Vec2 pos, int value = 0, ushort id = 0, ContactKind ck = ContactKind.EnemySub) =>
            events.Add(new BattleEvent { kind = kind, pos = pos, value = value, id = id, contactKind = ck });

        // ------------------------------------------------------------ coordinates

        /// <summary>Scope (unit disc, bow up) → sea plane.</summary>
        public Vec2 ScopeToWorld(Vec2 scope, Vec2 subPos, float subHeading) =>
            TorpedoMath.ScopeToWorld(scope, subPos, subHeading, s.screenRange);

        /// <summary>Sea plane → scope (may be outside the unit disc).</summary>
        public Vec2 WorldToScope(Vec2 world, Vec2 subPos, float subHeading) =>
            TorpedoMath.WorldToScope(world, subPos, subHeading, s.screenRange);
    }

    public static class TorpedoMath
    {
        const float D2R = (float)(Math.PI / 180.0);

        /// <summary>Unit vector of a course, degrees clockwise from north (+y).</summary>
        public static Vec2 Dir(float headingDeg) =>
            new Vec2((float)Math.Sin(headingDeg * D2R), (float)Math.Cos(headingDeg * D2R));

        public static float HeadingOf(Vec2 v) => Wrap360((float)(Math.Atan2(v.x, v.y) / D2R));

        public static float Wrap360(float a)
        {
            a %= 360f;
            return a < 0f ? a + 360f : a;
        }

        /// <summary>Shortest signed turn from a to b, −180…180.</summary>
        public static float DeltaAngle(float a, float b)
        {
            float d = Wrap360(b - a);
            return d > 180f ? d - 360f : d;
        }

        public static Vec2 ScopeToWorld(Vec2 scope, Vec2 subPos, float subHeading, float range)
        {
            Vec2 fwd = Dir(subHeading), right = Dir(subHeading + 90f);
            return subPos + (right * scope.x + fwd * scope.y) * range;
        }

        public static Vec2 WorldToScope(Vec2 world, Vec2 subPos, float subHeading, float range)
        {
            Vec2 d = world - subPos;
            Vec2 fwd = Dir(subHeading), right = Dir(subHeading + 90f);
            float inv = range > 0f ? 1f / range : 0f;
            return new Vec2((d.x * right.x + d.y * right.y) * inv, (d.x * fwd.x + d.y * fwd.y) * inv);
        }
    }
}
