using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class ConquestRewardsTests
    {
        private TestMap _map;
        private ConquestService _conquest;
        private FakeRegionRewardTarget _target;
        private ConquestRewards _rewards;
        private List<(FakeRegionReward Reward, IRegionRewardTarget Target)> _grants;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();
            _target = new FakeRegionRewardTarget();
            _rewards = new ConquestRewards(_conquest, _target);
            _grants = new List<(FakeRegionReward Reward, IRegionRewardTarget Target)>();
        }

        [TearDown]
        public void TearDown()
        {
            _rewards.Dispose();
        }

        [Test]
        public void Constructor_NullConquest_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConquestRewards(null, _target));
        }

        [Test]
        public void Constructor_NullTarget_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConquestRewards(_conquest, null));
        }

        [Test]
        public void RegionConquered_TwoRewards_GrantsBothInOrderToTheTarget()
        {
            var first = new FakeRegionReward(_grants);
            var second = new FakeRegionReward(_grants);
            _map.Braganca.WithRewards(first, second);

            _conquest.Conquer(_map.Braganca);

            Assert.That(_grants.Count, Is.EqualTo(2));
            Assert.That(_grants[0].Reward, Is.SameAs(first));
            Assert.That(_grants[1].Reward, Is.SameAs(second));
            Assert.That(_grants[0].Target, Is.SameAs(_target));
        }

        [Test]
        public void RegionConquered_OtherRegion_DoesNotGrantItsRewards()
        {
            _map.Braganca.WithRewards(new FakeRegionReward(_grants));

            _conquest.Conquer(_map.Porto);

            Assert.That(_grants, Is.Empty);
        }

        [Test]
        public void RegionConquered_NoRewards_GrantsNothing()
        {
            _conquest.Conquer(_map.Porto);

            Assert.That(_target.Incomes, Is.Empty);
            Assert.That(_target.UnlockedUnits, Is.Empty);
        }

        [Test]
        public void RegionConquered_EmptyReward_ThrowsInvalidOperationAndGrantsNone()
        {
            _map.Braganca.WithRewards(new FakeRegionReward(_grants), null);

            Assert.Throws<InvalidOperationException>(() => _conquest.Conquer(_map.Braganca));
            Assert.That(_grants, Is.Empty);
        }

        [Test]
        public void Dispose_ThenConquest_GrantsNothing()
        {
            _map.Braganca.WithRewards(new FakeRegionReward(_grants));

            _rewards.Dispose();
            _conquest.Conquer(_map.Braganca);

            Assert.That(_grants, Is.Empty);
        }

        [Test]
        public void Dispose_Twice_DoesNothing()
        {
            _rewards.Dispose();

            Assert.DoesNotThrow(() => _rewards.Dispose());
        }

        [Test]
        public void Conquest_BragancaWithIncome_PaysTenWoodFromTheNextDay()
        {
            // The whole chain of the game: conquest → reward → region income → production of the day.
            var wallet = new ResourceWallet();
            var income = new RegionIncomePhase(wallet);
            var unlocks = new UnitUnlocks(Array.Empty<IUnitDefinition>());
            var rewards = new ConquestRewards(_conquest, new RegionRewardTarget(income, unlocks));
            var calendar = new GameCalendar(new IDayTickable[] { income }, 60);
            _map.Braganca.WithRewards(new DailyIncomeReward(new ResourceAmount(ResourceType.Wood, 10)));

            _conquest.Conquer(_map.Braganca);

            Assert.That(wallet.Get(ResourceType.Wood), Is.EqualTo(0));

            calendar.TryAdvanceDay();
            calendar.TryAdvanceDay();

            Assert.That(wallet.Get(ResourceType.Wood), Is.EqualTo(20));
            rewards.Dispose();
        }

        [Test]
        public void Conquest_ViseuWithUnlock_UnlocksTheTroop()
        {
            var axeman = new FakeUnitDefinition();
            var unlocks = new UnitUnlocks(Array.Empty<IUnitDefinition>());
            var rewards = new ConquestRewards(_conquest, new RegionRewardTarget(new RegionIncomePhase(new ResourceWallet()), unlocks));
            _map.Viseu.WithRewards(new UnitUnlockReward(axeman));

            _conquest.Conquer(_map.Porto);
            _conquest.Conquer(_map.Viseu);

            Assert.That(unlocks.Units, Is.EqualTo(new IUnitDefinition[] { axeman }));
            rewards.Dispose();
        }
    }
}
