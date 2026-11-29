using NUnit.Framework;
using UnderPressure.Torpedo.Logic;

namespace UnderPressure.Torpedo.Tests
{
    public sealed class TorpedoBattleTests
    {
        static readonly Vec2 Origin = Vec2.Zero;

        static TorpedoBattle New(TorpedoSettings s = null) => new TorpedoBattle(s ?? new TorpedoSettings(), 7);

        static void Run(TorpedoBattle b, float seconds, bool live = true, float dt = 0.02f, Vec2 sub = default, float heading = 0f)
        {
            for (float t = 0f; t < seconds; t += dt)
                b.Tick(dt, sub, heading, live);
        }

        static bool Has(TorpedoBattle b, BattleEventKind k)
        {
            foreach (BattleEvent e in b.Events) if (e.kind == k) return true;
            return false;
        }

        [Test]
        public void Aim_StaysInsideTheScope()
        {
            TorpedoBattle b = New();
            b.SetStick(new Vec2(1f, 1f));
            Run(b, 10f);
            Assert.LessOrEqual(b.Aim.Length, 1.0001f);
            Assert.Greater(b.Aim.Length, 0.99f);
        }

        [Test]
        public void Aim_SmallTiltIsSlowerThanFullTilt()
        {
            TorpedoBattle slow = New(), fast = New();
            slow.SetStick(new Vec2(0f, 0.4f));
            fast.SetStick(new Vec2(0f, 1f));
            Run(slow, 0.5f);
            Run(fast, 0.5f);
            Assert.Greater(slow.Aim.y, 0f);
            Assert.Greater(fast.Aim.y, slow.Aim.y * 3f);
        }

        [Test]
        public void Aim_DeadZoneDoesNotMove()
        {
            TorpedoBattle b = New();
            b.SetStick(new Vec2(0.05f, 0f));
            Run(b, 2f);
            Assert.AreEqual(0f, b.Aim.Length, 1e-4f);
        }

        [Test]
        public void Fire_StartsFourSecondReload_AndDryFiresMeanwhile()
        {
            TorpedoBattle b = New();
            Assert.IsTrue(b.TryFire(Origin, 0f, true));
            Assert.IsFalse(b.TubeReady);
            Assert.IsFalse(b.TryFire(Origin, 0f, true));
            Assert.IsTrue(Has(b, BattleEventKind.DryFire));
            Run(b, 3.9f, live: false);
            Assert.IsFalse(b.TubeReady);
            Run(b, 0.2f, live: false);
            Assert.IsTrue(b.TubeReady, "the tube reloads even while the sonar is closed");
        }

        [Test]
        public void Fire_RefusedWithoutPower()
        {
            TorpedoBattle b = New();
            Assert.IsFalse(b.TryFire(Origin, 0f, false));
            Assert.IsTrue(b.TubeReady);
        }

        [Test]
        public void Fire_AtTheCentreIsAllowed()
        {
            TorpedoBattle b = New();
            Assert.IsTrue(b.TryFire(Origin, 0f, true));
            Run(b, 0.2f);
            Assert.IsTrue(Has(b, BattleEventKind.Detonated));
        }

        [Test]
        public void Detonation_KillsInsideTheRadius_NotOutside()
        {
            TorpedoBattle b = New();
            Run(b, 31f);   // first wave: one submarine
            Assert.IsTrue(b.WaveDue);
            b.BeginWave(Origin, 0f);
            Assert.AreEqual(1, b.Contacts.Count);
            Contact enemy = b.Contacts[0];
            // aim exactly at it
            b.SetAim(b.WorldToScope(enemy.pos, Origin, 0f));
            b.ClearEvents();
            Assert.IsTrue(b.TryFire(Origin, 0f, true));
            Run(b, 20f, live: false);   // our torpedo runs at 8.1 m/s; the target is held still
            Assert.IsTrue(Has(b, BattleEventKind.Killed));
            Assert.IsFalse(b.AnyEnemy);
            Run(b, 0.1f);   // the wave closes on the next live tick
            Assert.IsFalse(b.WaveActive, "the wave ends when nothing is left");
        }

        [Test]
        public void Detonation_FarAwayMisses()
        {
            TorpedoBattle b = New();
            Run(b, 31f);
            b.BeginWave(Origin, 0f);
            Contact enemy = b.Contacts[0];
            Vec2 sc = b.WorldToScope(enemy.pos, Origin, 0f);
            b.SetAim(new Vec2(-sc.x, -sc.y));   // the opposite side
            b.TryFire(Origin, 0f, true);
            b.ClearEvents();
            Run(b, 20f, live: false);   // our torpedo runs at 8.1 m/s; the target is held still
            Assert.IsTrue(Has(b, BattleEventKind.Detonated));
            Assert.IsFalse(Has(b, BattleEventKind.Killed));
            Assert.IsTrue(b.AnyEnemy);
        }

        [Test]
        public void OwnTorpedo_LeavesFromOurBoat_AtThreeTimesTheirSpeed()
        {
            var s = new TorpedoSettings();
            TorpedoBattle b = New(s);
            b.SetAim(new Vec2(0f, 0.5f));   // 60 m ahead
            b.TryFire(Origin, 0f, true);
            Contact own = b.Contacts[0];
            Assert.AreEqual(0f, own.pos.Length, 1e-4f, "it starts at our boat");
            Run(b, 1f, live: false);
            Assert.AreEqual(s.ownSpeed, own.pos.y, 0.25f);   // ~1 s of 0.02 s steps
            Assert.AreEqual(3f * s.enemyTorpedoSpeed, s.ownSpeed, 0.01f);
        }

        [Test]
        public void OwnTorpedo_BlowsUpOnTheWay_NextToAnAmericanTorpedo()
        {
            TorpedoBattle b = New();
            b.BeginWave(Origin, 0f);
            Contact enemySub = b.Contacts[0];
            enemySub.pos = new Vec2(0f, 90f);
            enemySub.nextFire = 0f;
            b.Tick(0.02f, Origin, 0f, true);     // the sub fires straight at us
            enemySub.nextFire = 999f;
            b.SetAim(new Vec2(0f, 0.9f));        // aim at the sub, far behind the incoming torpedo
            b.ClearEvents();
            b.TryFire(Origin, 0f, true);
            bool killedTorpedo = false;
            for (float t = 0f; t < 20f && !killedTorpedo; t += 0.02f)
            {
                b.Tick(0.02f, Origin, 0f, true);
                foreach (BattleEvent e in b.Events)
                    if (e.kind == BattleEventKind.Killed && e.contactKind == ContactKind.EnemyTorpedo) killedTorpedo = true;
                b.ClearEvents();
            }
            Assert.IsTrue(killedTorpedo, "the head-on torpedo is met on the way");
            Assert.AreEqual(0, b.Hits);
        }

        [Test]
        public void FourHits_SinkTheBoat()
        {
            var s = new TorpedoSettings { firstWaveDelay = 0f, waveGapMin = 0f, waveGapMax = 0f };
            TorpedoBattle b = New(s);
            int guard = 0;
            while (!b.Sunk && guard++ < 20)
            {
                b.Tick(0.02f, Origin, 0f, true);
                if (b.WaveDue) b.BeginWave(Origin, 0f);
                Run(b, 60f);
            }
            Assert.IsTrue(b.Sunk);
            Assert.AreEqual(4, b.Hits);
        }

        [Test]
        public void ClosedSonar_FreezesThreats_AndTheWaveClock()
        {
            TorpedoBattle b = New();
            Run(b, 100f, live: false);
            Assert.IsFalse(b.Armed);
            Assert.IsFalse(b.WaveDue, "no wave before the sonar was ever open");
            Run(b, 31f);
            b.BeginWave(Origin, 0f);
            Vec2 before = b.Contacts[0].pos;
            Run(b, 10f, live: false);
            Assert.AreEqual(before.x, b.Contacts[0].pos.x, 1e-4f);
            Assert.AreEqual(before.y, b.Contacts[0].pos.y, 1e-4f);
            Assert.AreEqual(0, b.Hits);
        }

        [Test]
        public void ThreatsWhileSonarClosed_KeepComingOnceArmed()
        {
            // User, 2026-11-29: with the sonar locked or dark the Americans can still attack (unseen).
            TorpedoBattle b = New();
            b.ThreatsWhileSonarClosed = true;
            Run(b, 100f, live: false);
            Assert.IsFalse(b.Armed, "still nothing before the sonar was ever open");
            Run(b, 31f);
            b.BeginWave(Origin, 0f);
            Vec2 before = b.Contacts[0].pos;
            Run(b, 50f, live: false);
            Assert.Greater((b.Contacts[0].pos - before).Length, 1f, "the submarine moves with the sonar closed");
            Assert.AreEqual(1, b.Hits, "and its torpedo still reaches us");
        }

        [Test]
        public void FirstWaveWaitsThirtySecondsOfOpenSonar()
        {
            TorpedoBattle b = New();
            Run(b, 29f);
            Assert.IsFalse(b.WaveDue);
            Run(b, 1.5f);
            Assert.IsTrue(b.WaveDue);
        }

        [Test]
        public void Waves_AreOnlySubmarines_OneOneTwo()
        {
            var s = new TorpedoSettings();
            TorpedoBattle b = New(s);
            int[] expectSubs = { 1, 1, 2, 1 };
            for (int w = 0; w < 4; w++)
            {
                b.BeginWave(Origin, 0f);
                Run(b, s.secondSpawnDelay + 0.1f);   // 6 s: no submarine has fired yet (first shot at 8 s)
                int subs = 0, torps = 0;
                foreach (Contact c in b.Contacts)
                {
                    if (c.kind == ContactKind.EnemySub) subs++;
                    if (c.kind == ContactKind.EnemyTorpedo) torps++;
                }
                Assert.AreEqual(expectSubs[w], subs, $"wave {w} subs");
                Assert.AreEqual(0, torps, $"wave {w}: no torpedo comes on its own");
                ClearAll(b);
            }
        }

        [Test]
        public void EveryAmericanTorpedo_IsLaunchedByASubmarine()
        {
            var s = new TorpedoSettings { firstWaveDelay = 0f, waveGapMin = 1f, waveGapMax = 1f };
            TorpedoBattle b = New(s);
            int launched = 0, seenTorpedoes = 0;
            var ids = new System.Collections.Generic.HashSet<ushort>();
            for (float t = 0f; t < 200f && !b.Sunk; t += 0.02f)
            {
                b.Tick(0.02f, Origin, 0f, true);
                if (b.WaveDue) b.BeginWave(Origin, 0f);
                foreach (BattleEvent e in b.Events) if (e.kind == BattleEventKind.EnemyLaunched) launched++;
                foreach (Contact c in b.Contacts) if (c.kind == ContactKind.EnemyTorpedo && ids.Add(c.id)) seenTorpedoes++;
                b.ClearEvents();
            }
            Assert.Greater(launched, 0);
            Assert.AreEqual(launched, seenTorpedoes);
        }

        static void ClearAll(TorpedoBattle b)
        {
            // Detonate on every contact until none is left.
            int guard = 0;
            while (b.AnyEnemy && guard++ < 10)
            {
                foreach (Contact c in b.Contacts)
                {
                    if (c.kind == ContactKind.OwnTorpedo) continue;
                    Run(b, 4.1f, live: false);
                    b.SetAim(b.WorldToScope(c.pos, Origin, 0f));
                    b.TryFire(Origin, 0f, true);
                    break;
                }
                Run(b, 20f, live: false);
            }
            Run(b, 0.1f);
            Assert.IsFalse(b.WaveActive);
        }

        [Test]
        public void SubKeepsFiringUntilKilled()
        {
            TorpedoBattle b = New();
            b.BeginWave(Origin, 0f);   // wave 1: a submarine
            b.ClearEvents();
            Run(b, 9f);
            Assert.IsTrue(Has(b, BattleEventKind.EnemyLaunched));
        }

        [Test]
        public void HardTurnAtSpeed_CanMakeATorpedoMiss()
        {
            // A torpedo from astern (MAIN_GDD: those are dodged by manoeuvring); at full speed the sub turns hard once it
            // is 40 m away and keeps turning: the torpedo's wider turning circle carries it past.
            var s = new TorpedoSettings();
            TorpedoBattle b = New(s);
            b.BeginWave(Origin, 0f);
            Contact enemySub = b.Contacts[0];
            enemySub.pos = new Vec2(0f, -70f);   // a submarine dead astern fires at once
            enemySub.nextFire = 0f;
            b.Tick(0.02f, Origin, 0f, true);
            b.Contacts[0].nextFire = 999f;        // one torpedo only (it stays the only one)
            Assert.AreEqual(2, b.Contacts.Count);
            Vec2 sub = Origin;
            float heading = 0f;
            const float speed = 5f, turnRate = 16.7f, dt = 0.02f;
            bool turning = false;
            for (float time = 0f; time < 130f && !b.Sunk && b.AnyEnemyTorpedo; time += dt)
            {
                Contact torp = null;
                foreach (Contact c in b.Contacts) if (c.kind == ContactKind.EnemyTorpedo) torp = c;
                float dist = (torp != null ? torp.pos - sub : new Vec2(999f, 0f)).Length;
                if (dist < 40f) turning = true;
                if (turning) heading += turnRate * dt;   // hard to starboard, held
                sub = sub + TorpedoMath.Dir(heading) * (speed * dt);
                b.Tick(dt, sub, heading, true);
            }
            Assert.AreEqual(0, b.Hits, "a hard turn at full speed should beat a 12°/s torpedo from astern");
            Assert.IsFalse(b.AnyEnemyTorpedo, "the torpedo ran out after missing");
        }

        [Test]
        public void StraightCourse_IsHit()
        {
            TorpedoBattle b = New();
            b.BeginWave(Origin, 0f);   // a submarine: first shot at 8 s, ~35 s to arrive at 2.7 m/s
            Run(b, 50f);
            Assert.AreEqual(1, b.Hits);
        }

        [Test]
        public void NoHullDamage_HitIsFeltButNotCounted()
        {
            // Tutorial torpedo lesson (user, 2026-11-29): the American torpedo still hits (event for shake and sound),
            // but the hull takes no damage and the boat cannot sink.
            TorpedoBattle b = New();
            b.NoHullDamage = true;
            b.BeginWave(Origin, 0f);
            bool hitEvent = false;
            for (float t = 0f; t < 50f; t += 0.02f)
            {
                b.Tick(0.02f, Origin, 0f, true);
                if (Has(b, BattleEventKind.HullHit)) hitEvent = true;
            }
            Assert.IsTrue(hitEvent, "the hit is still raised for the effects");
            Assert.AreEqual(0, b.Hits);
            Assert.IsFalse(b.Sunk);
        }

        [Test]
        public void ScopeAndWorld_RoundTrip_BowUp()
        {
            Vec2 sub = new Vec2(10f, -5f);
            // heading 90 = east: the bow (scope up) points to +x
            Vec2 w = TorpedoMath.ScopeToWorld(new Vec2(0f, 0.5f), sub, 90f, 120f);
            Assert.AreEqual(70f, w.x, 1e-3f);
            Assert.AreEqual(-5f, w.y, 1e-3f);
            // scope right at heading 90 = south
            Vec2 r = TorpedoMath.ScopeToWorld(new Vec2(0.5f, 0f), sub, 90f, 120f);
            Assert.AreEqual(10f, r.x, 1e-3f);
            Assert.AreEqual(-65f, r.y, 1e-3f);
            Vec2 back = TorpedoMath.WorldToScope(r, sub, 90f, 120f);
            Assert.AreEqual(0.5f, back.x, 1e-4f);
            Assert.AreEqual(0f, back.y, 1e-4f);
        }
    }
}
