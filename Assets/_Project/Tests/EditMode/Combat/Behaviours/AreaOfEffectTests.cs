using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class AreaOfEffectTests
    {
        private BattleGrid _grid;
        private AreaOfEffect _attack;
        private BattleUnit _mangonel;

        [SetUp]
        public void SetUp()
        {
            _grid = new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight);
            _attack = new AreaOfEffect(new BaseDamageCalculator());
            _mangonel = Place(BattleSide.Attacker, 0, 2, TestBattle.Mangonel());
        }

        [Test]
        public void Execute_EnemiesAroundTheTarget_HitsTheWholeThreeByThreeSquare()
        {
            BattleUnit target = Place(BattleSide.Defender, 5, 2);
            BattleUnit belowLeft = Place(BattleSide.Defender, 4, 1);
            BattleUnit above = Place(BattleSide.Defender, 5, 3);
            BattleUnit aboveRight = Place(BattleSide.Defender, 6, 3);
            BattleUnit outside = Place(BattleSide.Defender, 7, 2);

            IReadOnlyList<BattleEvent> events = _attack.Execute(_mangonel, target, _grid);

            Assert.That(events.Count, Is.EqualTo(4));
            Assert.That(target.Health, Is.EqualTo(75));
            Assert.That(belowLeft.Health, Is.EqualTo(75));
            Assert.That(above.Health, Is.EqualTo(75));
            Assert.That(aboveRight.Health, Is.EqualTo(75));
            Assert.That(outside.Health, Is.EqualTo(100));
        }

        [Test]
        public void Execute_SeveralVictims_HitsTheTargetFirstThenRowByRowFromTheBottom()
        {
            BattleUnit target = Place(BattleSide.Defender, 5, 2);
            BattleUnit above = Place(BattleSide.Defender, 4, 3);
            BattleUnit right = Place(BattleSide.Defender, 6, 2);
            BattleUnit below = Place(BattleSide.Defender, 6, 1);

            IReadOnlyList<BattleEvent> events = _attack.Execute(_mangonel, target, _grid);

            Assert.That(TargetsOf(events), Is.EqualTo(new[] { target, below, right, above }));
        }

        [Test]
        public void Execute_AlliesInTheArea_AreSpared()
        {
            BattleUnit target = Place(BattleSide.Defender, 5, 2);
            BattleUnit ally = Place(BattleSide.Attacker, 4, 2);

            IReadOnlyList<BattleEvent> events = _attack.Execute(_mangonel, target, _grid);

            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(ally.Health, Is.EqualTo(100));
        }

        [Test]
        public void Execute_TargetOnTheCorner_IgnoresTilesOutsideTheGrid()
        {
            BattleUnit target = Place(BattleSide.Defender, 9, 0);
            BattleUnit neighbour = Place(BattleSide.Defender, 8, 1);

            IReadOnlyList<BattleEvent> events = _attack.Execute(_mangonel, target, _grid);

            Assert.That(TargetsOf(events), Is.EqualTo(new[] { target, neighbour }));
        }

        [Test]
        public void Execute_AnyVictim_ReportsARangedHitWithHealthAfter()
        {
            BattleUnit target = Place(BattleSide.Defender, 5, 2);

            var hit = (UnitAttackedEvent)_attack.Execute(_mangonel, target, _grid)[0];

            Assert.That(hit.Unit, Is.SameAs(_mangonel));
            Assert.That(hit.Damage, Is.EqualTo(25));
            Assert.That(hit.TargetHealthAfter, Is.EqualTo(75));
            Assert.That(hit.Style, Is.EqualTo(AttackStyle.Ranged));
        }

        [Test]
        public void Execute_CountersInTheArea_AreWorkedOutPerVictim()
        {
            FakeUnitDefinition antiArcher = TestBattle.Mangonel().WithDamageModifiers(new DamageModifier(UnitClass.Ranged, 200));
            BattleUnit attacker = Place(BattleSide.Attacker, 0, 0, antiArcher);
            BattleUnit archer = Place(BattleSide.Defender, 5, 2, TestBattle.Archer());
            BattleUnit infantryman = Place(BattleSide.Defender, 5, 3, TestBattle.Infantryman());

            new AreaOfEffect(new CounterDamageCalculator()).Execute(attacker, archer, _grid);

            Assert.That(archer.Health, Is.EqualTo(10));
            Assert.That(infantryman.Health, Is.EqualTo(55));
        }

        [Test]
        public void Execute_KillingHits_LeaveTheDeathsToTheSimulation()
        {
            BattleUnit target = Place(BattleSide.Defender, 5, 2);
            BattleUnit neighbour = Place(BattleSide.Defender, 5, 1);
            target.ReceiveDamage(90);
            neighbour.ReceiveDamage(90);

            IReadOnlyList<BattleEvent> events = _attack.Execute(_mangonel, target, _grid);

            Assert.That(events.Count, Is.EqualTo(2));
            Assert.That(((UnitAttackedEvent)events[1]).TargetHealthAfter, Is.EqualTo(0));
            Assert.That(_grid.Contains(target), Is.True);
            Assert.That(_grid.Contains(neighbour), Is.True);
        }

        [Test]
        public void Constructor_NullCalculator_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new AreaOfEffect(null));
        }

        [Test]
        public void Execute_NullTarget_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _attack.Execute(_mangonel, null, _grid));
        }

        [Test]
        public void Execute_NullGrid_ThrowsArgumentNull()
        {
            BattleUnit target = Place(BattleSide.Defender, 5, 2);

            Assert.Throws<ArgumentNullException>(() => _attack.Execute(_mangonel, target, null));
        }

        private BattleUnit Place(BattleSide side, int x, int y, IUnitDefinition definition = null)
        {
            BattleUnit unit = TestBattle.Unit(side, x, y, definition);
            _grid.Place(unit);
            return unit;
        }

        private static List<BattleUnit> TargetsOf(IReadOnlyList<BattleEvent> events)
        {
            var targets = new List<BattleUnit>();
            foreach (BattleEvent battleEvent in events)
            {
                targets.Add(((UnitAttackedEvent)battleEvent).Target);
            }

            return targets;
        }
    }
}
