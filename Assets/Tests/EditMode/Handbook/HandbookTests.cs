using System;
using NUnit.Framework;
using UnderPressure.Handbook.Logic;

namespace UnderPressure.Handbook.Tests
{
    public sealed class HandbookTests
    {
        [Test]
        public void Spreads_pair_pages_left_then_right()
        {
            Assert.AreEqual(3, HandbookSpreads.Count(6));
            Assert.AreEqual(3, HandbookSpreads.Count(5));
            Assert.AreEqual(1, HandbookSpreads.Count(0));
            Assert.AreEqual(2, HandbookSpreads.Left(1, 5));
            Assert.AreEqual(3, HandbookSpreads.Right(1, 5));
            Assert.AreEqual(-1, HandbookSpreads.Right(2, 5));
        }

        [Test]
        public void Turning_stops_at_both_ends()
        {
            Assert.IsFalse(HandbookSpreads.CanTurn(0, -1, 6));
            Assert.IsTrue(HandbookSpreads.CanTurn(0, 1, 6));
            Assert.IsTrue(HandbookSpreads.CanTurn(2, -1, 6));
            Assert.IsFalse(HandbookSpreads.CanTurn(2, 1, 6));
            Assert.IsFalse(HandbookSpreads.CanTurn(0, 0, 6));
        }

        [Test]
        public void Page_starts_flat_right_ends_flat_left_and_never_goes_under()
        {
            for (int i = 0; i <= 10; i++)
                for (int j = 0; j <= 4; j++)
                {
                    float u = i / 10f, v = j / 4f, last = 0f;
                    Assert.AreEqual(0f, PageCurl.Angle(u, v, 0f, 0.34f, 0.12f), 1e-5f);
                    Assert.AreEqual((float)Math.PI, PageCurl.Angle(u, v, 1f, 0.34f, 0.12f), 1e-5f);
                    for (int k = 0; k <= 20; k++)
                    {
                        float a = PageCurl.Angle(u, v, k / 20f, 0.34f, 0.12f);
                        Assert.That(a, Is.InRange(last - 1e-5f, (float)Math.PI + 1e-5f));
                        last = a;
                    }
                }
        }

        [Test]
        public void Outer_edge_trails_the_gutter()
        {
            Assert.Greater(PageCurl.Angle(0f, 0f, 0.5f, 0.34f, 0.12f), PageCurl.Angle(1f, 0f, 0.5f, 0.34f, 0.12f));
            Assert.Greater(PageCurl.Angle(1f, 0f, 0.5f, 0.34f, 0.12f), PageCurl.Angle(1f, 1f, 0.5f, 0.34f, 0.12f));
        }

        [Test]
        public void Flipbook_loops_and_reads_left_to_right_from_the_top()
        {
            Assert.AreEqual(0, Flipbook.Frame(0d, 12.5f, 40));
            Assert.AreEqual(1, Flipbook.Frame(0.081d, 12.5f, 40));
            Assert.AreEqual(0, Flipbook.Frame(3.201d, 12.5f, 40));
            Assert.AreEqual(0, Flipbook.Frame(5d, 12.5f, 1));
            Flipbook.Cell(9, 8, 5, out float sx, out float sy, out float ox, out float oy);
            Assert.AreEqual(0.125f, sx, 1e-6f);
            Assert.AreEqual(0.2f, sy, 1e-6f);
            Assert.AreEqual(0.125f, ox, 1e-6f);
            Assert.AreEqual(0.6f, oy, 1e-6f);
        }
    }
}
