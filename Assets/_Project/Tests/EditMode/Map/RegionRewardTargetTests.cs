using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class RegionRewardTargetTests
    {
        private RegionIncomePhase _income;
        private UnitUnlocks _unlocks;
        private RegionRewardTarget _target;

        [SetUp]
        public void SetUp()
        {
            _income = new RegionIncomePhase(new ResourceWallet());
            _unlocks = new UnitUnlocks(Array.Empty<IUnitDefinition>());
            _target = new RegionRewardTarget(_income, _unlocks);
        }

        [Test]
        public void Constructor_NullIncome_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RegionRewardTarget(null, _unlocks));
        }

        [Test]
        public void Constructor_NullUnlocks_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RegionRewardTarget(_income, null));
        }

        [Test]
        public void AddDailyIncome_Income_GoesToTheRegionIncome()
        {
            _target.AddDailyIncome(new ResourceAmount(ResourceType.Stone, 15));

            Assert.That(_income.GetDailyIncome(ResourceType.Stone), Is.EqualTo(15));
        }

        [Test]
        public void UnlockUnit_Troop_GoesToTheUnlocks()
        {
            var knight = new FakeUnitDefinition();

            _target.UnlockUnit(knight);

            Assert.That(_unlocks.IsUnlocked(knight), Is.True);
        }
    }
}
