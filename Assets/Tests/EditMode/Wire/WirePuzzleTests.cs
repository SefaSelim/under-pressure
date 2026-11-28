using System;
using NUnit.Framework;
using UnderPressure.Wire.Logic;

namespace UnderPressure.Wire.Tests
{
    /// <summary>Helm wire cabinet fault rules. MAIN_GDD › Dümen kablo dolabı.</summary>
    public class WirePuzzleTests
    {
        const int N = WireSolution.Count;

        static WirePuzzle Make(int seed = 1) => new WirePuzzle(new System.Random(seed));

        static WirePuzzle MakeInFault(int seed = 1)
        {
            WirePuzzle p = Make(seed);
            Assert.IsTrue(p.StartFault());
            return p;
        }

        static WireCable Right(WirePuzzle p, WireSocket s) => WireSolution.CableFor(p.Led, s);

        /// <summary>A cable that is not plugged yet and does not belong in <paramref name="s"/>.</summary>
        static WireCable Wrong(WirePuzzle p, WireSocket s)
        {
            WireCable right = Right(p, s);
            for (int c = 0; c < N; c++)
                if ((WireCable)c != right && p.SocketOf((WireCable)c) < 0)
                    return (WireCable)c;
            Assert.Fail("no free wrong cable");
            return right;
        }

        static void AssertAllUnplugged(WirePuzzle p)
        {
            for (int i = 0; i < N; i++)
            {
                Assert.AreEqual(-1, p.SocketOf((WireCable)i), $"cable {(WireCable)i}");
                Assert.AreEqual(-1, p.CableIn((WireSocket)i), $"socket {(WireSocket)i}");
            }
            Assert.AreEqual(0, p.PlugMask);
        }

        [Test]
        public void New_IsIdleAndEmpty()
        {
            WirePuzzle p = Make();

            Assert.IsFalse(p.FaultActive);
            Assert.IsFalse(p.PendingReset);
            Assert.AreEqual(0, p.PuzzleId);
            Assert.AreEqual(0, p.Mistakes);
            Assert.AreEqual(-1, p.WrongSocket);
            AssertAllUnplugged(p);
        }

        [Test]
        public void Constructor_NullRng_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new WirePuzzle(null));
        }

        [Test]
        public void StartFault_ActivatesAndIncrementsPuzzleId()
        {
            WirePuzzle p = MakeInFault(3);

            Assert.IsTrue(p.FaultActive);
            Assert.IsFalse(p.PendingReset);
            Assert.AreEqual(1, p.PuzzleId);
            Assert.AreEqual(0, p.Mistakes);
            Assert.AreEqual(-1, p.WrongSocket);
            Assert.That((int)p.Led, Is.InRange(0, N - 1));
            AssertAllUnplugged(p);
        }

        [Test]
        public void StartFault_WhileActive_ReturnsFalseAndChangesNothing()
        {
            WirePuzzle p = MakeInFault(4);
            WireLed led = p.Led;
            p.TryInsert(Right(p, WireSocket.Star), WireSocket.Star);
            int mask = p.PlugMask;

            Assert.IsFalse(p.StartFault());

            Assert.AreEqual(led, p.Led);
            Assert.AreEqual(mask, p.PlugMask);
            Assert.AreEqual(1, p.PuzzleId);
        }

        [Test]
        public void StartFault_EveryLedOccursAcrossSeeds()
        {
            int seen = 0;
            for (int seed = 0; seed < 200; seed++)
                seen |= 1 << (int)MakeInFault(seed).Led;
            Assert.AreEqual((1 << N) - 1, seen);
        }

        [Test]
        public void TryInsert_AllCorrect_CorrectThenSolved()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                WirePuzzle p = MakeInFault(seed);
                WireLed led = p.Led;
                for (int s = 0; s < N; s++)
                {
                    WireCable c = Right(p, (WireSocket)s);
                    InsertResult expected = s == N - 1 ? InsertResult.Solved : InsertResult.Correct;
                    Assert.AreEqual(expected, p.TryInsert(c, (WireSocket)s), $"seed {seed} socket {s}");
                    Assert.AreEqual(s, p.SocketOf(c));
                    Assert.AreEqual((int)c, p.CableIn((WireSocket)s));
                }

                Assert.IsFalse(p.FaultActive);
                Assert.IsFalse(p.PendingReset);
                Assert.AreEqual(led, p.Led, "LED kept after solve");
                Assert.AreEqual(0, p.Mistakes);
                Assert.AreEqual(1, p.PuzzleId);
                for (int s = 0; s < N; s++)
                    Assert.AreEqual((int)WireSolution.CableFor(led, (WireSocket)s), p.CableIn((WireSocket)s), "plugs stay");
            }
        }

        [Test]
        public void TryInsert_ReverseOrder_SolvedOnFourth()
        {
            WirePuzzle p = MakeInFault(11);
            for (int s = N - 1; s >= 0; s--)
            {
                InsertResult r = p.TryInsert(Right(p, (WireSocket)s), (WireSocket)s);
                Assert.AreEqual(s == 0 ? InsertResult.Solved : InsertResult.Correct, r);
            }
        }

        [Test]
        public void TryInsert_AfterSolved_IgnoredAndUnplugFalse()
        {
            WirePuzzle p = MakeInFault(2);
            for (int s = 0; s < N; s++)
                p.TryInsert(Right(p, (WireSocket)s), (WireSocket)s);
            int mask = p.PlugMask;

            Assert.AreEqual(InsertResult.Ignored, p.TryInsert(WireCable.Orange, WireSocket.Triangle));
            Assert.IsFalse(p.Unplug(WireCable.Orange));
            Assert.AreEqual(mask, p.PlugMask);
            Assert.IsFalse(p.FaultActive);
        }

        [Test]
        public void StartFault_AfterSolved_UnplugsAllAndIncrementsId()
        {
            WirePuzzle p = MakeInFault(6);
            for (int s = 0; s < N; s++)
                p.TryInsert(Right(p, (WireSocket)s), (WireSocket)s);

            Assert.IsTrue(p.StartFault());

            Assert.IsTrue(p.FaultActive);
            Assert.AreEqual(2, p.PuzzleId);
            AssertAllUnplugged(p);
        }

        [Test]
        public void TryInsert_WhileIdle_Ignored()
        {
            WirePuzzle p = Make();
            Assert.AreEqual(InsertResult.Ignored, p.TryInsert(WireCable.Orange, WireSocket.Triangle));
            AssertAllUnplugged(p);
        }

        [Test]
        public void TryInsert_CableAlreadyPlugged_Ignored()
        {
            WirePuzzle p = MakeInFault(5);
            WireCable c = Right(p, WireSocket.Triangle);
            Assert.AreEqual(InsertResult.Correct, p.TryInsert(c, WireSocket.Triangle));
            int mask = p.PlugMask;

            Assert.AreEqual(InsertResult.Ignored, p.TryInsert(c, WireSocket.Square));

            Assert.AreEqual(mask, p.PlugMask);
            Assert.AreEqual(0, p.Mistakes);
            Assert.IsFalse(p.PendingReset);
        }

        [Test]
        public void TryInsert_SocketOccupied_Ignored()
        {
            WirePuzzle p = MakeInFault(5);
            Assert.AreEqual(InsertResult.Correct, p.TryInsert(Right(p, WireSocket.Star), WireSocket.Star));
            int mask = p.PlugMask;

            Assert.AreEqual(InsertResult.Ignored, p.TryInsert(Wrong(p, WireSocket.Star), WireSocket.Star));

            Assert.AreEqual(mask, p.PlugMask);
            Assert.AreEqual(0, p.Mistakes);
            Assert.IsFalse(p.PendingReset);
        }

        [Test]
        public void TryInsert_BadEnumValues_Ignored()
        {
            WirePuzzle p = MakeInFault(8);

            Assert.AreEqual(InsertResult.Ignored, p.TryInsert((WireCable)4, WireSocket.Triangle));
            Assert.AreEqual(InsertResult.Ignored, p.TryInsert(WireCable.Orange, (WireSocket)4));
            Assert.AreEqual(InsertResult.Ignored, p.TryInsert((WireCable)255, (WireSocket)255));

            AssertAllUnplugged(p);
            Assert.AreEqual(0, p.Mistakes);
            Assert.AreEqual(-1, p.SocketOf((WireCable)4));
            Assert.AreEqual(-1, p.CableIn((WireSocket)7));
        }

        [Test]
        public void TryInsert_Wrong_PlugsAndPendsReset()
        {
            WirePuzzle p = MakeInFault(9);
            WireCable wrong = Wrong(p, WireSocket.Square);

            Assert.AreEqual(InsertResult.Wrong, p.TryInsert(wrong, WireSocket.Square));

            Assert.IsTrue(p.FaultActive);
            Assert.IsTrue(p.PendingReset);
            Assert.AreEqual(1, p.Mistakes);
            Assert.AreEqual((int)WireSocket.Square, p.WrongSocket);
            Assert.AreEqual((int)WireSocket.Square, p.SocketOf(wrong), "wrong cable shows in the socket");
            Assert.AreEqual((int)wrong, p.CableIn(WireSocket.Square));
            Assert.AreEqual(1, p.PuzzleId);
        }

        [Test]
        public void PendingReset_InsertsIgnoredAndUnplugFalse()
        {
            WirePuzzle p = MakeInFault(10);
            Assert.AreEqual(InsertResult.Correct, p.TryInsert(Right(p, WireSocket.Triangle), WireSocket.Triangle));
            WireCable plugged = Right(p, WireSocket.Triangle);
            Assert.AreEqual(InsertResult.Wrong, p.TryInsert(Wrong(p, WireSocket.Star), WireSocket.Star));
            int mask = p.PlugMask;

            Assert.AreEqual(InsertResult.Ignored, p.TryInsert(Right(p, WireSocket.Square), WireSocket.Square));
            Assert.AreEqual(InsertResult.Ignored, p.TryInsert(Right(p, WireSocket.Pentagon), WireSocket.Pentagon));
            Assert.IsFalse(p.Unplug(plugged));

            Assert.AreEqual(mask, p.PlugMask);
            Assert.AreEqual(1, p.Mistakes);
            Assert.AreEqual((int)WireSocket.Star, p.WrongSocket);
        }

        [Test]
        public void ResetAfterWrong_UnplugsAllAndLightsDifferentLed()
        {
            for (int seed = 0; seed < 300; seed++)
            {
                WirePuzzle p = MakeInFault(seed);
                for (int i = 0; i < 10; i++)
                {
                    WireLed before = p.Led;
                    int idBefore = p.PuzzleId;
                    InsertResult r = p.TryInsert(Wrong(p, WireSocket.Triangle), WireSocket.Triangle);
                    Assert.That(r, Is.EqualTo(InsertResult.Wrong).Or.EqualTo(InsertResult.ShortCircuit));

                    Assert.IsTrue(p.ResetAfterWrong(), $"seed {seed} reset {i}");

                    Assert.AreNotEqual(before, p.Led, $"seed {seed} reset {i}");
                    Assert.That((int)p.Led, Is.InRange(0, N - 1));
                    Assert.AreEqual(idBefore + 1, p.PuzzleId);
                    Assert.IsFalse(p.PendingReset);
                    Assert.AreEqual(-1, p.WrongSocket);
                    Assert.IsTrue(p.FaultActive);
                    AssertAllUnplugged(p);
                }
            }
        }

        [Test]
        public void ResetAfterWrong_EveryOtherLedOccurs()
        {
            for (int led = 0; led < N; led++)
            {
                int seen = 0;
                for (int seed = 0; seed < 500; seed++)
                {
                    WirePuzzle p = MakeInFault(seed);
                    if ((int)p.Led != led)
                        continue;
                    p.TryInsert(Wrong(p, WireSocket.Star), WireSocket.Star);
                    p.ResetAfterWrong();
                    seen |= 1 << (int)p.Led;
                }
                Assert.AreEqual(((1 << N) - 1) & ~(1 << led), seen, $"from {(WireLed)led}");
            }
        }

        [Test]
        public void ResetAfterWrong_NotPending_ReturnsFalse()
        {
            WirePuzzle idle = Make();
            Assert.IsFalse(idle.ResetAfterWrong());
            Assert.AreEqual(0, idle.PuzzleId);

            WirePuzzle p = MakeInFault(12);
            WireLed led = p.Led;
            p.TryInsert(Right(p, WireSocket.Square), WireSocket.Square);
            int mask = p.PlugMask;

            Assert.IsFalse(p.ResetAfterWrong());

            Assert.AreEqual(led, p.Led);
            Assert.AreEqual(mask, p.PlugMask);
            Assert.AreEqual(1, p.PuzzleId);
        }

        [Test]
        public void SecondWrong_ShortCircuitsAndCounterRestarts()
        {
            WirePuzzle p = MakeInFault(13);

            Assert.AreEqual(InsertResult.Wrong, p.TryInsert(Wrong(p, WireSocket.Triangle), WireSocket.Triangle));
            Assert.AreEqual(1, p.Mistakes);
            Assert.IsTrue(p.ResetAfterWrong());
            Assert.AreEqual(1, p.Mistakes, "reset does not clear the counter");

            Assert.AreEqual(InsertResult.ShortCircuit, p.TryInsert(Wrong(p, WireSocket.Pentagon), WireSocket.Pentagon));
            Assert.AreEqual(0, p.Mistakes);
            Assert.IsTrue(p.PendingReset);
            Assert.IsTrue(p.FaultActive, "fault stays active after a short circuit");
            Assert.AreEqual((int)WireSocket.Pentagon, p.WrongSocket);
            Assert.IsTrue(p.ResetAfterWrong());

            Assert.AreEqual(InsertResult.Wrong, p.TryInsert(Wrong(p, WireSocket.Star), WireSocket.Star), "counter starts again");
            Assert.AreEqual(1, p.Mistakes);
            Assert.IsTrue(p.ResetAfterWrong());
            Assert.AreEqual(InsertResult.ShortCircuit, p.TryInsert(Wrong(p, WireSocket.Square), WireSocket.Square));
            Assert.AreEqual(0, p.Mistakes);
        }

        [Test]
        public void SolveAfterReset_UsesNewLed()
        {
            WirePuzzle p = MakeInFault(14);
            p.TryInsert(Wrong(p, WireSocket.Triangle), WireSocket.Triangle);
            p.ResetAfterWrong();

            for (int s = 0; s < N; s++)
                Assert.AreEqual(s == N - 1 ? InsertResult.Solved : InsertResult.Correct, p.TryInsert(Right(p, (WireSocket)s), (WireSocket)s));
            Assert.IsFalse(p.FaultActive);
            Assert.AreEqual(1, p.Mistakes, "mistake before solving stays counted");
        }

        [Test]
        public void StartFault_ResetsMistakes()
        {
            WirePuzzle p = MakeInFault(15);
            p.TryInsert(Wrong(p, WireSocket.Triangle), WireSocket.Triangle);
            p.ResetAfterWrong();
            for (int s = 0; s < N; s++)
                p.TryInsert(Right(p, (WireSocket)s), (WireSocket)s);
            Assert.AreEqual(1, p.Mistakes);

            Assert.IsTrue(p.StartFault());

            Assert.AreEqual(0, p.Mistakes);
            Assert.AreEqual(InsertResult.Wrong, p.TryInsert(Wrong(p, WireSocket.Star), WireSocket.Star));
        }

        [Test]
        public void Unplug_PluggedCable_FreesCableAndSocket()
        {
            WirePuzzle p = MakeInFault(16);
            WireCable c = Right(p, WireSocket.Pentagon);
            p.TryInsert(c, WireSocket.Pentagon);

            Assert.IsTrue(p.Unplug(c));

            Assert.AreEqual(-1, p.SocketOf(c));
            Assert.AreEqual(-1, p.CableIn(WireSocket.Pentagon));
            Assert.AreEqual(0, p.PlugMask);
            Assert.AreEqual(InsertResult.Correct, p.TryInsert(c, WireSocket.Pentagon), "can be plugged again");
        }

        [Test]
        public void Unplug_NotPluggedOrIdleOrBad_ReturnsFalse()
        {
            Assert.IsFalse(Make().Unplug(WireCable.Black));

            WirePuzzle p = MakeInFault(17);
            Assert.IsFalse(p.Unplug(WireCable.Black));
            Assert.IsFalse(p.Unplug((WireCable)4));
        }

        [Test]
        public void PlugMask_EncodesSocketPlusOnePerCable()
        {
            WirePuzzle p = MakeInFault(18);
            int expected = 0;
            for (int s = 0; s < N - 1; s++)
            {
                WireCable c = Right(p, (WireSocket)s);
                p.TryInsert(c, (WireSocket)s);
                expected |= (s + 1) << (3 * (int)c);
                Assert.AreEqual(expected, p.PlugMask, $"after socket {s}");
            }

            for (int c = 0; c < N; c++)
            {
                int field = (p.PlugMask >> (3 * c)) & 0x7;
                Assert.AreEqual(p.SocketOf((WireCable)c) + 1, field, $"cable {(WireCable)c}");
            }
            Assert.AreEqual(0, p.PlugMask & ~0xFFF, "only the low 12 bits are used");
        }

        [Test]
        public void PlugMask_IncludesWrongCable()
        {
            WirePuzzle p = MakeInFault(19);
            WireCable wrong = Wrong(p, WireSocket.Star);
            p.TryInsert(wrong, WireSocket.Star);

            Assert.AreEqual(((int)WireSocket.Star + 1) << (3 * (int)wrong), p.PlugMask);
        }

        [Test]
        public void PuzzleId_IncrementsOnStartAndEveryReset()
        {
            WirePuzzle p = Make(20);
            Assert.AreEqual(0, p.PuzzleId);
            p.StartFault();
            Assert.AreEqual(1, p.PuzzleId);
            p.TryInsert(Right(p, WireSocket.Triangle), WireSocket.Triangle);
            Assert.AreEqual(1, p.PuzzleId, "correct insert keeps id");
            p.TryInsert(Wrong(p, WireSocket.Square), WireSocket.Square);
            Assert.AreEqual(1, p.PuzzleId, "wrong insert alone keeps id");
            p.ResetAfterWrong();
            Assert.AreEqual(2, p.PuzzleId);
            p.TryInsert(Wrong(p, WireSocket.Square), WireSocket.Square);
            p.ResetAfterWrong();
            Assert.AreEqual(3, p.PuzzleId);
            for (int s = 0; s < N; s++)
                p.TryInsert(Right(p, (WireSocket)s), (WireSocket)s);
            Assert.AreEqual(3, p.PuzzleId, "solve keeps id");
            p.StartFault();
            Assert.AreEqual(4, p.PuzzleId);
        }
    }
}
