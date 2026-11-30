using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class BattleUnitFactoryTests
    {
        private BattleUnitFactory _factory;

        [SetUp]
        public void SetUp()
        {
            _factory = new BattleUnitFactory(new BaseDamageCalculator());
        }

        [Test]
        public void Create_AnyDefinition_PlacesUnitWithSideAndFullHealth()
        {
            BattleUnit unit = _factory.Create(TestBattle.Swordsman(), BattleSide.Attacker, new GridPosition(1, 4));

            Assert.That(unit.Side, Is.EqualTo(BattleSide.Attacker));
            Assert.That(unit.Position, Is.EqualTo(new GridPosition(1, 4)));
            Assert.That(unit.Health, Is.EqualTo(120));
        }

        [Test]
        public void Create_RangeOne_FightsInMelee()
        {
            BattleUnit unit = _factory.Create(TestBattle.Swordsman(), BattleSide.Attacker, new GridPosition(0, 0));

            Assert.That(unit.Behaviours.Attack, Is.InstanceOf<MeleeAttack>());
        }

        [Test]
        public void Create_LongerRange_Shoots()
        {
            BattleUnit unit = _factory.Create(TestBattle.Archer(), BattleSide.Attacker, new GridPosition(0, 0));

            Assert.That(unit.Behaviours.Attack, Is.InstanceOf<RangedAttack>());
        }

        [Test]
        public void Create_AnyDefinition_GoesAfterNearestEnemyOnFoot()
        {
            BattleUnit unit = _factory.Create(TestBattle.Archer(), BattleSide.Defender, new GridPosition(9, 0));

            Assert.That(unit.Behaviours.TargetSelector, Is.InstanceOf<NearestTargetSelector>());
            Assert.That(unit.Behaviours.Movement, Is.InstanceOf<GroundMovement>());
        }

        [Test]
        public void Create_TwoUnits_ShareTheStatelessBehaviours()
        {
            BattleUnit first = _factory.Create(TestBattle.Swordsman(), BattleSide.Attacker, new GridPosition(0, 0));
            BattleUnit second = _factory.Create(TestBattle.Infantryman(), BattleSide.Defender, new GridPosition(9, 0));

            Assert.That(second.Behaviours.Attack, Is.SameAs(first.Behaviours.Attack));
            Assert.That(second.Behaviours.Movement, Is.SameAs(first.Behaviours.Movement));
        }

        [Test]
        public void Create_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _factory.Create(null, BattleSide.Attacker, new GridPosition(0, 0)));
        }

        [Test]
        public void Constructor_NullCalculator_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleUnitFactory(null));
        }
    }
}
