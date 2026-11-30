using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Tests.EditMode.Units;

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
        public void Create_Stationary_NeverWalks()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithStationary();

            BattleUnit unit = _factory.Create(definition, BattleSide.Attacker, new GridPosition(0, 0));

            Assert.That(unit.Behaviours.Movement, Is.InstanceOf<Stationary>());
        }

        [Test]
        public void Create_AreaRadius_HitsAnArea()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithCombatStats(attackRange: 6).WithAreaRadius(1);

            BattleUnit unit = _factory.Create(definition, BattleSide.Attacker, new GridPosition(0, 0));

            Assert.That(unit.Behaviours.Attack, Is.InstanceOf<AreaOfEffect>());
        }

        [Test]
        public void Create_Mangonel_StaysPutAndHitsAnAreaPastItsMinimumRange()
        {
            BattleUnit unit = _factory.Create(TestBattle.Mangonel(), BattleSide.Attacker, new GridPosition(0, 2));

            Assert.That(unit.Behaviours.Movement, Is.InstanceOf<Stationary>());
            Assert.That(unit.Behaviours.Attack, Is.InstanceOf<AreaOfEffect>());
            Assert.That(unit.Behaviours.TargetSelector, Is.InstanceOf<NearestTargetSelector>());
            Assert.That(unit.MinAttackRange, Is.EqualTo(2));
        }

        [Test]
        public void Create_Knight_ChargesInMelee()
        {
            BattleUnit knight = _factory.Create(TestBattle.Knight(), BattleSide.Attacker, new GridPosition(1, 0));
            BattleUnit target = _factory.Create(TestBattle.Swordsman(), BattleSide.Defender, new GridPosition(2, 0));

            var hit = (UnitAttackedEvent)knight.Behaviours.Attack.Execute(knight, target, new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight))[0];

            Assert.That(knight.Behaviours.Attack, Is.InstanceOf<Charge>());
            Assert.That(knight.Behaviours.Movement, Is.InstanceOf<GroundMovement>());
            Assert.That(hit.Style, Is.EqualTo(AttackStyle.Melee));
        }

        [Test]
        public void Create_ChargeWithLongerRange_ChargesWithAShot()
        {
            FakeUnitDefinition definition = TestBattle.Archer().WithChargeDamagePercent(150);
            BattleUnit unit = _factory.Create(definition, BattleSide.Attacker, new GridPosition(1, 0));
            BattleUnit target = _factory.Create(TestBattle.Swordsman(), BattleSide.Defender, new GridPosition(4, 0));

            var hit = (UnitAttackedEvent)unit.Behaviours.Attack.Execute(unit, target, new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight))[0];

            Assert.That(unit.Behaviours.Attack, Is.InstanceOf<Charge>());
            Assert.That(hit.Style, Is.EqualTo(AttackStyle.Ranged));
        }

        [Test]
        public void Create_AreaAndCharge_ThrowsArgument()
        {
            FakeUnitDefinition definition = TestBattle.Mangonel().WithChargeDamagePercent(200);

            Assert.Throws<ArgumentException>(() => _factory.Create(definition, BattleSide.Attacker, new GridPosition(0, 0)));
        }

        [Test]
        public void Create_TwoKnights_ShareTheStatelessCharge()
        {
            BattleUnit first = _factory.Create(TestBattle.Knight(), BattleSide.Attacker, new GridPosition(0, 0));
            BattleUnit second = _factory.Create(TestBattle.Knight(), BattleSide.Attacker, new GridPosition(0, 1));

            Assert.That(second.Behaviours.Attack, Is.SameAs(first.Behaviours.Attack));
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
