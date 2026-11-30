using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat
{
    public sealed class BattleSimulationTests
    {
        private FakeBattleSettings _settings;

        [SetUp]
        public void SetUp()
        {
            _settings = new FakeBattleSettings();
        }

        [Test]
        public void Constructor_DeployedUnits_PlacesThemOnTheGrid()
        {
            BattleUnit attacker = TestBattle.Unit(BattleSide.Attacker, 0, 2);
            BattleUnit defender = TestBattle.Unit(BattleSide.Defender, 9, 2);

            var simulation = new BattleSimulation(_settings, new[] { attacker, defender });

            Assert.That(simulation.Grid.Width, Is.EqualTo(TestBattle.GridWidth));
            Assert.That(simulation.Grid.Height, Is.EqualTo(TestBattle.GridHeight));
            Assert.That(simulation.Grid.Contains(attacker), Is.True);
            Assert.That(simulation.Grid.Contains(defender), Is.True);
            Assert.That(simulation.Units, Is.EqualTo(new[] { attacker, defender }));
            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.InProgress));
            Assert.That(simulation.IsOver, Is.False);
            Assert.That(simulation.TicksElapsed, Is.EqualTo(0));
            Assert.That(simulation.TickLimit, Is.EqualTo(TestBattle.TickLimit));
        }

        [Test]
        public void Constructor_NoDefenders_ThrowsArgument()
        {
            BattleUnit attacker = TestBattle.Unit(BattleSide.Attacker, 0, 2);

            Assert.Throws<ArgumentException>(() => new BattleSimulation(_settings, new[] { attacker }));
        }

        [Test]
        public void Constructor_NoAttackers_ThrowsArgument()
        {
            BattleUnit defender = TestBattle.Unit(BattleSide.Defender, 9, 2);

            Assert.Throws<ArgumentException>(() => new BattleSimulation(_settings, new[] { defender }));
        }

        [Test]
        public void Constructor_TwoUnitsOnOneTile_ThrowsInvalidOperation()
        {
            BattleUnit first = TestBattle.Unit(BattleSide.Attacker, 0, 2);
            BattleUnit second = TestBattle.Unit(BattleSide.Defender, 0, 2);

            Assert.Throws<InvalidOperationException>(() => new BattleSimulation(_settings, new[] { first, second }));
        }

        [Test]
        public void Constructor_UnitOutsideGrid_ThrowsArgumentOutOfRange()
        {
            BattleUnit attacker = TestBattle.Unit(BattleSide.Attacker, 0, 6);
            BattleUnit defender = TestBattle.Unit(BattleSide.Defender, 9, 2);

            Assert.Throws<ArgumentOutOfRangeException>(() => new BattleSimulation(_settings, new[] { attacker, defender }));
        }

        [Test]
        public void Constructor_SameUnitTwice_ThrowsArgument()
        {
            BattleUnit attacker = TestBattle.Unit(BattleSide.Attacker, 0, 2);
            BattleUnit defender = TestBattle.Unit(BattleSide.Defender, 9, 2);

            Assert.Throws<ArgumentException>(() => new BattleSimulation(_settings, new[] { attacker, defender, attacker }));
        }

        [Test]
        public void Constructor_NullUnitInList_ThrowsArgumentNull()
        {
            BattleUnit attacker = TestBattle.Unit(BattleSide.Attacker, 0, 2);

            Assert.Throws<ArgumentNullException>(() => new BattleSimulation(_settings, new[] { attacker, null }));
        }

        [Test]
        public void Constructor_NullSettings_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleSimulation(null, Array.Empty<BattleUnit>()));
        }

        [Test]
        public void Constructor_TickLimitBelowOne_ThrowsArgument()
        {
            BattleUnit attacker = TestBattle.Unit(BattleSide.Attacker, 0, 2);
            BattleUnit defender = TestBattle.Unit(BattleSide.Defender, 9, 2);

            Assert.Throws<ArgumentException>(() => new BattleSimulation(new FakeBattleSettings(tickLimit: 0), new[] { attacker, defender }));
        }

        [Test]
        public void Tick_EnemiesOutOfRange_BothWalkOneTileTowardEachOther()
        {
            BattleUnit attacker = TestBattle.Unit(BattleSide.Attacker, 0, 2);
            BattleUnit defender = TestBattle.Unit(BattleSide.Defender, 9, 2);
            var simulation = new BattleSimulation(_settings, new[] { attacker, defender });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(events.Count, Is.EqualTo(2));
            AssertMoved(events[0], attacker, new GridPosition(0, 2), new GridPosition(1, 2));
            AssertMoved(events[1], defender, new GridPosition(9, 2), new GridPosition(8, 2));
            Assert.That(simulation.Grid.Contains(attacker), Is.True);
            Assert.That(simulation.Grid.IsOccupied(new GridPosition(0, 2)), Is.False);
        }

        [Test]
        public void Tick_MoveTicksTwo_WalksEveryOtherTick()
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Swordsman());
            BattleUnit defender = TestBattle.StandingUnit(BattleSide.Defender, 9, 2);
            var simulation = new BattleSimulation(_settings, new[] { swordsman, defender });

            int movesOnTick1 = CountMoves(simulation.Tick(), swordsman);
            int movesOnTick2 = CountMoves(simulation.Tick(), swordsman);
            int movesOnTick3 = CountMoves(simulation.Tick(), swordsman);

            Assert.That(new[] { movesOnTick1, movesOnTick2, movesOnTick3 }, Is.EqualTo(new[] { 1, 0, 1 }));
            Assert.That(swordsman.Position, Is.EqualTo(new GridPosition(2, 2)));
        }

        [Test]
        public void Tick_EnemyAdjacent_AttacksInsteadOfWalking()
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 4, 2, TestBattle.Swordsman());
            BattleUnit infantryman = TestBattle.Unit(BattleSide.Defender, 5, 3, TestBattle.Infantryman());
            var simulation = new BattleSimulation(_settings, new[] { swordsman, infantryman });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            var firstHit = (UnitAttackedEvent)events[0];
            Assert.That(firstHit.Unit, Is.SameAs(swordsman));
            Assert.That(firstHit.Target, Is.SameAs(infantryman));
            Assert.That(firstHit.Style, Is.EqualTo(AttackStyle.Melee));
            Assert.That(infantryman.Health, Is.EqualTo(68));
            Assert.That(events.OfType<UnitMovedEvent>(), Is.Empty);
        }

        [Test]
        public void Tick_AttackRecharging_WaitsWithoutWalking()
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 4, 2, TestBattle.Swordsman());
            BattleUnit infantryman = TestBattle.StandingUnit(BattleSide.Defender, 5, 2, TestBattle.Infantryman());
            var simulation = new BattleSimulation(_settings, new[] { swordsman, infantryman });

            IReadOnlyList<BattleEvent> tick1 = simulation.Tick();
            IReadOnlyList<BattleEvent> tick2 = simulation.Tick();
            IReadOnlyList<BattleEvent> tick3 = simulation.Tick();

            // Attack every 2 ticks (doc 03): hits on ticks 1 and 3, waits in place on tick 2.
            Assert.That(CountHits(tick1, swordsman), Is.EqualTo(1));
            Assert.That(tick2.Where(e => e.Unit == swordsman), Is.Empty);
            Assert.That(CountHits(tick3, swordsman), Is.EqualTo(1));
            Assert.That(swordsman.Position, Is.EqualTo(new GridPosition(4, 2)));
            Assert.That(infantryman.Health, Is.EqualTo(80 - 12 - 12));
        }

        [Test]
        public void Tick_RangedUnitInRange_ShootsFromWhereItStands()
        {
            BattleUnit archer = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Archer());
            BattleUnit defender = TestBattle.StandingUnit(BattleSide.Defender, 4, 4);
            var simulation = new BattleSimulation(_settings, new[] { archer, defender });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(events.Count, Is.EqualTo(1));
            var shot = (UnitAttackedEvent)events[0];
            Assert.That(shot.Unit, Is.SameAs(archer));
            Assert.That(shot.Style, Is.EqualTo(AttackStyle.Ranged));
            Assert.That(archer.Position, Is.EqualTo(new GridPosition(0, 2)));
        }

        [Test]
        public void Tick_SeveralEnemies_AttacksTheNearest()
        {
            BattleUnit archer = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Archer());
            BattleUnit far = TestBattle.StandingUnit(BattleSide.Defender, 4, 2);
            BattleUnit near = TestBattle.StandingUnit(BattleSide.Defender, 3, 0);
            var simulation = new BattleSimulation(_settings, new[] { archer, far, near });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(((UnitAttackedEvent)events[0]).Target, Is.SameAs(near));
        }

        [Test]
        public void Tick_KillingHit_ReportsDeathRightAfterTheHitAndFreesTheTile()
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 4, 2, TestBattle.Swordsman());
            BattleUnit wounded = TestBattle.StandingUnit(BattleSide.Defender, 5, 2, TestBattle.Infantryman());
            BattleUnit other = TestBattle.StandingUnit(BattleSide.Defender, 9, 5);
            wounded.ReceiveDamage(70);
            var simulation = new BattleSimulation(_settings, new[] { swordsman, wounded, other });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(events[0], Is.InstanceOf<UnitAttackedEvent>());
            Assert.That(events[1], Is.InstanceOf<UnitDiedEvent>());
            Assert.That(events[1].Unit, Is.SameAs(wounded));
            Assert.That(simulation.Grid.Contains(wounded), Is.False);
            Assert.That(simulation.Grid.IsOccupied(new GridPosition(5, 2)), Is.False);
            Assert.That(simulation.Units, Has.Member(wounded));
        }

        [Test]
        public void Tick_UnitKilledEarlierInTheTick_DoesNotAct()
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 4, 2, TestBattle.Swordsman());
            BattleUnit wounded = TestBattle.Unit(BattleSide.Defender, 5, 2, TestBattle.Infantryman());
            BattleUnit other = TestBattle.StandingUnit(BattleSide.Defender, 9, 5);
            wounded.ReceiveDamage(70);
            var simulation = new BattleSimulation(_settings, new[] { swordsman, wounded, other });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(events.Where(e => e.Unit == wounded && !(e is UnitDiedEvent)), Is.Empty);
            Assert.That(swordsman.Health, Is.EqualTo(120));
        }

        [Test]
        public void Tick_LastDefenderDies_AttackerWinsAndTheRestDoNotAct()
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 4, 2, TestBattle.Swordsman());
            BattleUnit secondAttacker = TestBattle.Unit(BattleSide.Attacker, 0, 0);
            BattleUnit lastDefender = TestBattle.Unit(BattleSide.Defender, 5, 2, TestBattle.Infantryman());
            lastDefender.ReceiveDamage(70);
            var simulation = new BattleSimulation(_settings, new[] { swordsman, secondAttacker, lastDefender });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.AttackerVictory));
            Assert.That(simulation.IsOver, Is.True);
            Assert.That(simulation.TicksElapsed, Is.EqualTo(1));
            Assert.That(events.Count, Is.EqualTo(2));
            Assert.That(secondAttacker.Position, Is.EqualTo(new GridPosition(0, 0)));
        }

        [Test]
        public void Tick_LastAttackerDies_DefenderWins()
        {
            BattleUnit infantryman = TestBattle.Unit(BattleSide.Defender, 5, 2, TestBattle.Infantryman());
            BattleUnit woundedAttacker = TestBattle.StandingUnit(BattleSide.Attacker, 4, 2);
            woundedAttacker.ReceiveDamage(woundedAttacker.MaxHealth - 1);
            var simulation = new BattleSimulation(_settings, new[] { woundedAttacker, infantryman });

            // The attacker hits first but cannot kill; the defender's answer kills it.
            simulation.Tick();

            Assert.That(woundedAttacker.IsAlive, Is.False);
            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.DefenderVictory));
        }

        [Test]
        public void Tick_TickLimitReached_DefenderWins()
        {
            var settings = new FakeBattleSettings(tickLimit: 3);
            BattleUnit attacker = TestBattle.StandingUnit(BattleSide.Attacker, 0, 2);
            BattleUnit defender = TestBattle.StandingUnit(BattleSide.Defender, 9, 2);
            var simulation = new BattleSimulation(settings, new[] { attacker, defender });

            simulation.Tick();
            simulation.Tick();
            BattleOutcome beforeLastTick = simulation.Outcome;
            simulation.Tick();

            Assert.That(beforeLastTick, Is.EqualTo(BattleOutcome.InProgress));
            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.DefenderVictory));
            Assert.That(simulation.TicksElapsed, Is.EqualTo(3));
        }

        [Test]
        public void Tick_LastDefenderDiesOnTheLastTick_AttackerWins()
        {
            var settings = new FakeBattleSettings(tickLimit: 1);
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 4, 2, TestBattle.Swordsman());
            BattleUnit lastDefender = TestBattle.Unit(BattleSide.Defender, 5, 2, TestBattle.Infantryman());
            lastDefender.ReceiveDamage(70);
            var simulation = new BattleSimulation(settings, new[] { swordsman, lastDefender });

            simulation.Tick();

            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.AttackerVictory));
        }

        [Test]
        public void Tick_BattleOver_ThrowsInvalidOperation()
        {
            var settings = new FakeBattleSettings(tickLimit: 1);
            BattleUnit attacker = TestBattle.StandingUnit(BattleSide.Attacker, 0, 2);
            BattleUnit defender = TestBattle.StandingUnit(BattleSide.Defender, 9, 2);
            var simulation = new BattleSimulation(settings, new[] { attacker, defender });
            simulation.Tick();

            Assert.Throws<InvalidOperationException>(() => simulation.Tick());
        }

        [Test]
        public void Tick_UnitWithOtherBehaviours_RunsThemWithoutKnowingThem()
        {
            var attack = new FakeAttackBehaviour();
            var movement = new FakeMovementBehaviour();
            var behaviours = new UnitBehaviours(new NearestTargetSelector(), movement, attack);
            BattleUnit custom = TestBattle.UnitWithBehaviours(BattleSide.Attacker, 0, 2, behaviours, new FakeUnitDefinition().WithCombatStats(attackRange: 2));
            BattleUnit near = TestBattle.StandingUnit(BattleSide.Defender, 2, 2);
            BattleUnit far = TestBattle.StandingUnit(BattleSide.Defender, 9, 2);
            var simulation = new BattleSimulation(_settings, new[] { custom, near, far });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(attack.Calls, Is.EqualTo(1));
            Assert.That(attack.LastTarget, Is.SameAs(near));
            Assert.That(events[0], Is.InstanceOf<FakeBattleEvent>());
            Assert.That(movement.Calls, Is.EqualTo(0));
        }

        [Test]
        public void Tick_MovementDeclines_UnitStaysAndReportsNothing()
        {
            var movement = new FakeMovementBehaviour();
            var behaviours = new UnitBehaviours(new NearestTargetSelector(), movement, new FakeAttackBehaviour());
            BattleUnit stationary = TestBattle.UnitWithBehaviours(BattleSide.Attacker, 0, 2, behaviours);
            BattleUnit defender = TestBattle.StandingUnit(BattleSide.Defender, 9, 2);
            var simulation = new BattleSimulation(_settings, new[] { stationary, defender });

            IReadOnlyList<BattleEvent> events = simulation.Tick();

            Assert.That(movement.Calls, Is.EqualTo(1));
            Assert.That(events, Is.Empty);
            Assert.That(stationary.Position, Is.EqualTo(new GridPosition(0, 2)));
        }

        [Test]
        public void Tick_SwordsmanAgainstInfantryman_EndsWithTheSwordsmanWinningBeforeTheLimit()
        {
            // Doc 03 numbers, opposite ends of the grid.
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Swordsman());
            BattleUnit infantryman = TestBattle.Unit(BattleSide.Defender, 9, 2, TestBattle.Infantryman());
            var simulation = new BattleSimulation(_settings, new[] { swordsman, infantryman });
            var allEvents = new List<BattleEvent>();

            while (!simulation.IsOver)
            {
                allEvents.AddRange(simulation.Tick());
            }

            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.AttackerVictory));
            Assert.That(simulation.TicksElapsed, Is.LessThan(TestBattle.TickLimit));
            Assert.That(swordsman.IsAlive, Is.True);
            Assert.That(allEvents.Last(), Is.InstanceOf<UnitDiedEvent>());
            Assert.That(allEvents.Last().Unit, Is.SameAs(infantryman));
        }

        private static void AssertMoved(BattleEvent battleEvent, BattleUnit unit, GridPosition from, GridPosition to)
        {
            Assert.That(battleEvent, Is.InstanceOf<UnitMovedEvent>());
            var moved = (UnitMovedEvent)battleEvent;
            Assert.That(moved.Unit, Is.SameAs(unit));
            Assert.That(moved.From, Is.EqualTo(from));
            Assert.That(moved.To, Is.EqualTo(to));
        }

        private static int CountMoves(IReadOnlyList<BattleEvent> events, BattleUnit unit)
        {
            return events.OfType<UnitMovedEvent>().Count(e => e.Unit == unit);
        }

        private static int CountHits(IReadOnlyList<BattleEvent> events, BattleUnit unit)
        {
            return events.OfType<UnitAttackedEvent>().Count(e => e.Unit == unit);
        }
    }
}
