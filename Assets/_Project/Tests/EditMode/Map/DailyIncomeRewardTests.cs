using System;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class DailyIncomeRewardTests
    {
        [Test]
        public void Constructor_ZeroAmount_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new DailyIncomeReward(new ResourceAmount(ResourceType.Wood, 0)));
        }

        [Test]
        public void Constructor_ValidIncome_KeepsIt()
        {
            var reward = new DailyIncomeReward(new ResourceAmount(ResourceType.Gold, 5));

            Assert.That(reward.Income, Is.EqualTo(new ResourceAmount(ResourceType.Gold, 5)));
        }

        [Test]
        public void Grant_Target_AddsTheDailyIncome()
        {
            // GDD §5: Bragança, +10 Madeira per day.
            var reward = new DailyIncomeReward(new ResourceAmount(ResourceType.Wood, 10));
            var target = new FakeRegionRewardTarget();

            reward.Grant(target);

            Assert.That(target.Incomes, Is.EqualTo(new[] { new ResourceAmount(ResourceType.Wood, 10) }));
            Assert.That(target.UnlockedUnits, Is.Empty);
        }

        [Test]
        public void Grant_NullTarget_ThrowsArgumentNull()
        {
            var reward = new DailyIncomeReward(new ResourceAmount(ResourceType.Wood, 10));

            Assert.Throws<ArgumentNullException>(() => reward.Grant(null));
        }
    }
}
