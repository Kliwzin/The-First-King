using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class RegionIncomePhaseTests
    {
        private ResourceWallet _wallet;
        private RegionIncomePhase _phase;
        private List<(ResourceType Type, int NewBalance)> _changes;

        [SetUp]
        public void SetUp()
        {
            _wallet = new ResourceWallet();
            _phase = new RegionIncomePhase(_wallet);

            _changes = new List<(ResourceType Type, int NewBalance)>();
            _wallet.AmountChanged += (type, newBalance) => _changes.Add((type, newBalance));
        }

        [Test]
        public void Constructor_NullWallet_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RegionIncomePhase(null));
        }

        [Test]
        public void Phase_IsProduction()
        {
            Assert.That(_phase.Phase, Is.EqualTo(DayPhase.Production));
        }

        [Test]
        public void OnDayAdvanced_NoIncome_ChangesNothing()
        {
            _phase.OnDayAdvanced(2);

            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void GetDailyIncome_NoIncome_IsZero()
        {
            Assert.That(_phase.GetDailyIncome(ResourceType.Gold), Is.EqualTo(0));
        }

        [Test]
        public void Add_SameResourceTwice_AddsUp()
        {
            // GDD §5: Porto +5 Ouro and Alcácer do Sal +10 Ouro.
            _phase.Add(new ResourceAmount(ResourceType.Gold, 5));
            _phase.Add(new ResourceAmount(ResourceType.Gold, 10));

            Assert.That(_phase.GetDailyIncome(ResourceType.Gold), Is.EqualTo(15));
        }

        [Test]
        public void OnDayAdvanced_WithIncome_AddsItEveryDayInResourceOrder()
        {
            _phase.Add(new ResourceAmount(ResourceType.Gold, 5));
            _phase.Add(new ResourceAmount(ResourceType.Wood, 10));

            _phase.OnDayAdvanced(2);
            _phase.OnDayAdvanced(3);

            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(20));
            Assert.That(_wallet.Get(ResourceType.Gold), Is.EqualTo(10));
            Assert.That(_wallet.Get(ResourceType.Stone), Is.EqualTo(0));
            Assert.That(_changes, Is.EqualTo(new[]
            {
                (ResourceType.Wood, 10), (ResourceType.Gold, 5),
                (ResourceType.Wood, 20), (ResourceType.Gold, 10)
            }));
        }
    }
}
