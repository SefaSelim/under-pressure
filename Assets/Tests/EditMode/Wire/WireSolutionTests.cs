using System;
using NUnit.Framework;
using UnderPressure.Wire.Logic;

namespace UnderPressure.Wire.Tests
{
    /// <summary>Helm wire cabinet solution card. MAIN_GDD › Dümen kablo dolabı.</summary>
    public class WireSolutionTests
    {
        const int N = WireSolution.Count;

        [Test]
        public void Count_IsFour()
        {
            Assert.AreEqual(4, WireSolution.Count);
        }

        [Test]
        public void EveryRow_IsPermutationOfCables()
        {
            for (int led = 0; led < N; led++)
            {
                int seen = 0;
                for (int s = 0; s < N; s++)
                {
                    WireCable c = WireSolution.CableFor((WireLed)led, (WireSocket)s);
                    Assert.That((int)c, Is.InRange(0, N - 1));
                    Assert.AreEqual(0, seen & (1 << (int)c), $"LED {(WireLed)led}: cable {c} used twice");
                    seen |= 1 << (int)c;
                }
                Assert.AreEqual((1 << N) - 1, seen, $"LED {(WireLed)led}: every cable exactly once");
            }
        }

        [Test]
        public void SocketFor_IsInverseOfCableFor()
        {
            for (int led = 0; led < N; led++)
            {
                for (int s = 0; s < N; s++)
                {
                    WireCable c = WireSolution.CableFor((WireLed)led, (WireSocket)s);
                    Assert.AreEqual((WireSocket)s, WireSolution.SocketFor((WireLed)led, c));
                }
                for (int c = 0; c < N; c++)
                {
                    WireSocket s = WireSolution.SocketFor((WireLed)led, (WireCable)c);
                    Assert.AreEqual((WireCable)c, WireSolution.CableFor((WireLed)led, s));
                }
            }
        }

        [TestCase(WireLed.Red, WireCable.White, WireCable.Purple, WireCable.Orange, WireCable.Black)]
        [TestCase(WireLed.Green, WireCable.Orange, WireCable.Black, WireCable.White, WireCable.Purple)]
        [TestCase(WireLed.Blue, WireCable.Black, WireCable.Orange, WireCable.Purple, WireCable.White)]
        [TestCase(WireLed.Yellow, WireCable.Purple, WireCable.White, WireCable.Black, WireCable.Orange)]
        public void CableFor_MatchesCardTable(WireLed led, WireCable triangle, WireCable square, WireCable star, WireCable pentagon)
        {
            Assert.AreEqual(triangle, WireSolution.CableFor(led, WireSocket.Triangle));
            Assert.AreEqual(square, WireSolution.CableFor(led, WireSocket.Square));
            Assert.AreEqual(star, WireSolution.CableFor(led, WireSocket.Star));
            Assert.AreEqual(pentagon, WireSolution.CableFor(led, WireSocket.Pentagon));
        }

        [Test]
        public void Rows_AreAllDifferent()
        {
            for (int a = 0; a < N; a++)
                for (int b = a + 1; b < N; b++)
                {
                    bool differs = false;
                    for (int s = 0; s < N; s++)
                        if (WireSolution.CableFor((WireLed)a, (WireSocket)s) != WireSolution.CableFor((WireLed)b, (WireSocket)s))
                            differs = true;
                    Assert.IsTrue(differs, $"LEDs {(WireLed)a} and {(WireLed)b} share a row");
                }
        }

        [Test]
        public void CableFor_BadValues_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => WireSolution.CableFor((WireLed)4, WireSocket.Star));
            Assert.Throws<ArgumentOutOfRangeException>(() => WireSolution.CableFor(WireLed.Red, (WireSocket)4));
            Assert.Throws<ArgumentOutOfRangeException>(() => WireSolution.SocketFor((WireLed)9, WireCable.Black));
            Assert.Throws<ArgumentOutOfRangeException>(() => WireSolution.SocketFor(WireLed.Blue, (WireCable)255));
        }

        [Test]
        public void SocketName_IsTurkishLabel()
        {
            Assert.AreEqual("KÜNYE", WireSolution.SocketName(WireSocket.Triangle));
            Assert.AreEqual("MADALYA", WireSolution.SocketName(WireSocket.Square));
            Assert.AreEqual("YILDIZ", WireSolution.SocketName(WireSocket.Star));
            Assert.AreEqual("BOT", WireSolution.SocketName(WireSocket.Pentagon));
            Assert.Throws<ArgumentOutOfRangeException>(() => WireSolution.SocketName((WireSocket)4));
        }

        [Test]
        public void CableName_IsTurkishColour()
        {
            Assert.AreEqual("TURUNCU", WireSolution.CableName(WireCable.Orange));
            Assert.AreEqual("BEYAZ", WireSolution.CableName(WireCable.White));
            Assert.AreEqual("SİYAH", WireSolution.CableName(WireCable.Black));
            Assert.AreEqual("MOR", WireSolution.CableName(WireCable.Purple));
            Assert.Throws<ArgumentOutOfRangeException>(() => WireSolution.CableName((WireCable)4));
        }
    }
}
