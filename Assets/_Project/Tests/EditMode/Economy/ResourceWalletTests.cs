using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Economy
{
    public sealed class ResourceWalletTests
    {
        private ResourceWallet _wallet;
        private List<(ResourceType Type, int NewBalance)> _changes;

        [SetUp]
        public void SetUp()
        {
            _wallet = new ResourceWallet(new[]
            {
                new ResourceAmount(ResourceType.Wood, 100),
                new ResourceAmount(ResourceType.Stone, 50),
                new ResourceAmount(ResourceType.Food, 30),
                new ResourceAmount(ResourceType.Gold, 20)
            });

            _changes = new List<(ResourceType Type, int NewBalance)>();
            _wallet.AmountChanged += (type, newBalance) => _changes.Add((type, newBalance));
        }

        [Test]
        public void Get_NewEmptyWallet_ReturnsZero()
        {
            var wallet = new ResourceWallet();

            Assert.That(wallet.Get(ResourceType.Wood), Is.EqualTo(0));
        }

        [Test]
        public void Constructor_StartingAmounts_SetsBalances()
        {
            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(100));
            Assert.That(_wallet.Get(ResourceType.Gold), Is.EqualTo(20));
        }

        [Test]
        public void Constructor_NullStartingAmounts_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ResourceWallet(null));
        }

        [Test]
        public void Add_PositiveAmount_IncreasesBalanceAndRaisesEvent()
        {
            _wallet.Add(ResourceType.Stone, 15);

            Assert.That(_wallet.Get(ResourceType.Stone), Is.EqualTo(65));
            Assert.That(_changes.Count, Is.EqualTo(1));
            Assert.That(_changes[0], Is.EqualTo((ResourceType.Stone, 65)));
        }

        [Test]
        public void Add_Zero_DoesNotRaiseEvent()
        {
            _wallet.Add(ResourceType.Stone, 0);

            Assert.That(_changes.Count, Is.EqualTo(0));
        }

        [Test]
        public void Add_NegativeAmount_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _wallet.Add(ResourceType.Gold, -5));
        }

        [Test]
        public void CanAfford_EnoughResources_ReturnsTrue()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Wood, 100),
                new ResourceAmount(ResourceType.Stone, 20));

            Assert.That(_wallet.CanAfford(cost), Is.True);
        }

        [Test]
        public void CanAfford_OneResourceShort_ReturnsFalse()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Wood, 10),
                new ResourceAmount(ResourceType.Gold, 21));

            Assert.That(_wallet.CanAfford(cost), Is.False);
        }

        [Test]
        public void CanAfford_NullCost_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _wallet.CanAfford(null));
        }

        [Test]
        public void TrySpend_EnoughResources_ReturnsTrueAndDeducts()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Food, 20),
                new ResourceAmount(ResourceType.Gold, 10));

            bool spent = _wallet.TrySpend(cost);

            Assert.That(spent, Is.True);
            Assert.That(_wallet.Get(ResourceType.Food), Is.EqualTo(10));
            Assert.That(_wallet.Get(ResourceType.Gold), Is.EqualTo(10));
        }

        [Test]
        public void TrySpend_InsufficientFood_ReturnsFalseAndKeepsBalance()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Food, 31),
                new ResourceAmount(ResourceType.Gold, 10));

            bool spent = _wallet.TrySpend(cost);

            Assert.That(spent, Is.False);
            Assert.That(_wallet.Get(ResourceType.Food), Is.EqualTo(30));
            Assert.That(_wallet.Get(ResourceType.Gold), Is.EqualTo(20));
            Assert.That(_changes.Count, Is.EqualTo(0));
        }

        [Test]
        public void TrySpend_EmptyCost_ReturnsTrueWithoutChanges()
        {
            bool spent = _wallet.TrySpend(ResourceCost.Empty);

            Assert.That(spent, Is.True);
            Assert.That(_changes.Count, Is.EqualTo(0));
        }

        [Test]
        public void TrySpend_Success_RaisesEventsOnlyAfterEveryBalanceIsDeducted()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Wood, 40),
                new ResourceAmount(ResourceType.Stone, 20));
            var balancesSeenByListener = new List<(int Wood, int Stone)>();
            _wallet.AmountChanged += (type, newBalance) =>
                balancesSeenByListener.Add((_wallet.Get(ResourceType.Wood), _wallet.Get(ResourceType.Stone)));

            _wallet.TrySpend(cost);

            Assert.That(balancesSeenByListener.Count, Is.EqualTo(2));
            Assert.That(balancesSeenByListener[0], Is.EqualTo((60, 30)));
            Assert.That(_changes[0], Is.EqualTo((ResourceType.Wood, 60)));
            Assert.That(_changes[1], Is.EqualTo((ResourceType.Stone, 30)));
        }

        [Test]
        public void TrySpend_NullCost_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _wallet.TrySpend(null));
        }
    }
}
