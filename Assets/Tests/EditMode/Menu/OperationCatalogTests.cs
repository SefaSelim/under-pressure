using NUnit.Framework;
using UnderPressure.Menu.Logic;

namespace UnderPressure.Menu.Tests
{
    public class OperationCatalogTests
    {
        [Test]
        public void FirstIsOpenOthersLockedAtStart()
        {
            Assert.IsTrue(OperationCatalog.IsUnlocked(0, 0));
            Assert.IsFalse(OperationCatalog.IsUnlocked(0, 1));
            Assert.IsFalse(OperationCatalog.IsUnlocked(0, 2));
        }

        [Test]
        public void FinishingOneOpensTheNext()
        {
            Assert.IsTrue(OperationCatalog.IsUnlocked(1, 1));
            Assert.IsFalse(OperationCatalog.IsUnlocked(1, 2));
            Assert.IsTrue(OperationCatalog.IsCompleted(1, 0));
            Assert.IsFalse(OperationCatalog.IsCompleted(1, 1));
        }

        [Test]
        public void DefaultPickIsFirstUnfinishedOrLast()
        {
            Assert.AreEqual(0, OperationCatalog.DefaultPick(0));
            Assert.AreEqual(2, OperationCatalog.DefaultPick(2));
            Assert.AreEqual(OperationCatalog.Count - 1, OperationCatalog.DefaultPick(OperationCatalog.Count));
        }

        [Test]
        public void ReplayNeverLowersProgress()
        {
            Assert.AreEqual(2, OperationCatalog.AfterCompleting(2, 0));
            Assert.AreEqual(2, OperationCatalog.AfterCompleting(1, 1));
            Assert.AreEqual(3, OperationCatalog.AfterCompleting(3, 2));
        }

        [Test]
        public void OutOfRangeIsSafe()
        {
            Assert.AreEqual(0, OperationCatalog.ClampCompleted(-4));
            Assert.AreEqual(OperationCatalog.Count, OperationCatalog.ClampCompleted(99));
            Assert.IsFalse(OperationCatalog.IsUnlocked(3, 7));
            Assert.AreEqual(1, OperationCatalog.AfterCompleting(1, -1));
        }
    }
}
