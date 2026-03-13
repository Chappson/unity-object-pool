using MonsterLove.Collections;
using NUnit.Framework;

namespace ObjectPoolTests
{
    [TestFixture]
    public class ObjectPoolContainerTests
    {
        [Test]
        public void NewContainer_IsNotUsed()
        {
            var container = new ObjectPoolContainer<int>();
            Assert.That(container.Used, Is.False);
        }

        [Test]
        public void Consume_SetsUsedToTrue()
        {
            var container = new ObjectPoolContainer<string>();
            container.Consume();
            Assert.That(container.Used, Is.True);
        }

        [Test]
        public void Release_SetsUsedToFalse()
        {
            var container = new ObjectPoolContainer<string>();
            container.Consume();
            container.Release();
            Assert.That(container.Used, Is.False);
        }

        [Test]
        public void Item_GetSet_Works()
        {
            var container = new ObjectPoolContainer<int>();
            container.Item = 42;
            Assert.That(container.Item, Is.EqualTo(42));
        }

        [Test]
        public void Item_CanStoreReferenceTypes()
        {
            var container = new ObjectPoolContainer<string>();
            container.Item = "hello";
            Assert.That(container.Item, Is.EqualTo("hello"));
        }
    }
}
