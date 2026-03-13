using System;
using MonsterLove.Collections;
using NUnit.Framework;

namespace ObjectPoolTests
{
    [TestFixture]
    public class ObjectPoolGenericTests
    {
        [Test]
        public void Constructor_CreatesPoolWithInitialSize()
        {
            var pool = new ObjectPool<string>(() => "item", 5);
            Assert.That(pool.Count, Is.EqualTo(5));
            Assert.That(pool.CountUsedItems, Is.EqualTo(0));
        }

        [Test]
        public void GetItem_ReturnsItemFromPool()
        {
            int counter = 0;
            var pool = new ObjectPool<string>(() => $"item_{++counter}", 3);

            var item = pool.GetItem();

            Assert.That(item, Does.StartWith("item_"));
            Assert.That(pool.CountUsedItems, Is.EqualTo(1));
        }

        [Test]
        public void GetItem_MultipleItems_AllDifferent()
        {
            int counter = 0;
            var pool = new ObjectPool<string>(() => $"item_{++counter}", 3);

            var item1 = pool.GetItem();
            var item2 = pool.GetItem();
            var item3 = pool.GetItem();

            Assert.That(item1, Is.Not.EqualTo(item2));
            Assert.That(item2, Is.Not.EqualTo(item3));
            Assert.That(pool.CountUsedItems, Is.EqualTo(3));
        }

        [Test]
        public void ReleaseItem_DecreasesUsedCount()
        {
            int counter = 0;
            var pool = new ObjectPool<string>(() => $"item_{++counter}", 3);

            var item = pool.GetItem();
            Assert.That(pool.CountUsedItems, Is.EqualTo(1));

            pool.ReleaseItem(item);
            Assert.That(pool.CountUsedItems, Is.EqualTo(0));
        }

        [Test]
        public void GetItem_AfterRelease_ReusesFromPool()
        {
            int counter = 0;
            var pool = new ObjectPool<string>(() => $"item_{++counter}", 3);

            var item1 = pool.GetItem();
            pool.ReleaseItem(item1);

            var item2 = pool.GetItem();
            Assert.That(pool.Count, Is.EqualTo(3), "Pool should not grow when released items are available");
            Assert.That(pool.CountUsedItems, Is.EqualTo(1));
        }

        [Test]
        public void GetItem_PoolExhausted_GrowsPool()
        {
            int counter = 0;
            var pool = new ObjectPool<string>(() => $"item_{++counter}", 2);

            pool.GetItem();
            pool.GetItem();

            Assert.That(pool.Count, Is.EqualTo(2));

            var item3 = pool.GetItem();

            Assert.That(pool.Count, Is.EqualTo(3));
            Assert.That(item3, Is.EqualTo("item_3"));
        }

        [Test]
        public void ReleaseItem_UnknownItem_DoesNotThrow()
        {
            var pool = new ObjectPool<string>(() => "item", 1);
            Assert.DoesNotThrow(() => pool.ReleaseItem("unknown_item"));
        }

        [Test]
        public void Pool_WithValueTypes_Works()
        {
            int counter = 0;
            var pool = new ObjectPool<int>(() => ++counter, 3);

            var val = pool.GetItem();
            Assert.That(val, Is.GreaterThan(0));

            pool.ReleaseItem(val);
            Assert.That(pool.CountUsedItems, Is.EqualTo(0));
        }

        [Test]
        public void Pool_WithCustomObjects_Works()
        {
            var pool = new ObjectPool<TestObj>(() => new TestObj(), 2);

            var obj1 = pool.GetItem();
            var obj2 = pool.GetItem();

            Assert.That(obj1, Is.Not.SameAs(obj2));
            Assert.That(pool.CountUsedItems, Is.EqualTo(2));

            pool.ReleaseItem(obj1);
            Assert.That(pool.CountUsedItems, Is.EqualTo(1));
        }

        private class TestObj { }
    }
}
