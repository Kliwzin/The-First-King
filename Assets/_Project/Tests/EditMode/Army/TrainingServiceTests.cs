using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Army
{
    public sealed class TrainingServiceTests
    {
        private ResourceWallet _wallet;
        private TrainingQueue _queue;
        private TrainingService _service;
        private FakeUnitDefinition _swordsman;

        [SetUp]
        public void SetUp()
        {
            _wallet = new ResourceWallet(new[]
            {
                new ResourceAmount(ResourceType.Food, 30),
                new ResourceAmount(ResourceType.Gold, 15)
            });
            _queue = new TrainingQueue();
            _service = new TrainingService(_wallet, _queue);

            // Espadachim from doc 03: 20 food + 10 gold.
            _swordsman = new FakeUnitDefinition(new ResourceCost(
                new ResourceAmount(ResourceType.Food, 20),
                new ResourceAmount(ResourceType.Gold, 10)));
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new TrainingService(null, _queue));
            Assert.Throws<ArgumentNullException>(() => new TrainingService(_wallet, null));
        }

        [Test]
        public void TryTrain_Affordable_ChargesCostAndQueuesTheUnit()
        {
            bool ordered = _service.TryTrain(_swordsman);

            Assert.That(ordered, Is.True);
            Assert.That(_wallet.Get(ResourceType.Food), Is.EqualTo(10));
            Assert.That(_wallet.Get(ResourceType.Gold), Is.EqualTo(5));
            Assert.That(_queue.Pending, Is.EqualTo(new IUnitDefinition[] { _swordsman }));
        }

        [Test]
        public void TryTrain_NotAffordable_ReturnsFalseAndChangesNothing()
        {
            _service.TryTrain(_swordsman);

            bool ordered = _service.TryTrain(_swordsman);

            Assert.That(ordered, Is.False);
            Assert.That(_wallet.Get(ResourceType.Food), Is.EqualTo(10));
            Assert.That(_wallet.Get(ResourceType.Gold), Is.EqualTo(5));
            Assert.That(_queue.Pending.Count, Is.EqualTo(1));
        }

        [Test]
        public void TryTrain_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _service.TryTrain(null));
        }
    }
}
