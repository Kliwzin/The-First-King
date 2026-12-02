using System;
using NUnit.Framework;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class UnitUnlockRewardTests
    {
        [Test]
        public void Constructor_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitUnlockReward(null));
        }

        [Test]
        public void Grant_Target_UnlocksTheTroop()
        {
            // GDD §5: Viseu unlocks the Machadeiro.
            var axeman = new FakeUnitDefinition();
            var reward = new UnitUnlockReward(axeman);
            var target = new FakeRegionRewardTarget();

            reward.Grant(target);

            Assert.That(reward.Unit, Is.SameAs(axeman));
            Assert.That(target.UnlockedUnits, Is.EqualTo(new IUnitDefinition[] { axeman }));
            Assert.That(target.Incomes, Is.Empty);
        }

        [Test]
        public void Grant_NullTarget_ThrowsArgumentNull()
        {
            var reward = new UnitUnlockReward(new FakeUnitDefinition());

            Assert.Throws<ArgumentNullException>(() => reward.Grant(null));
        }
    }
}
