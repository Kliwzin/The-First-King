using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Map
{
    public sealed class BattleResultServiceTests
    {
        private TestMap _map;
        private ConquestService _conquest;
        private Reserve _reserve;
        private BattleResultService _service;
        private FakeUnitDefinition _soldier;
        private FakeUnitDefinition _recruit;
        private FakeUnitDefinition _enemy;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();
            _reserve = new Reserve();
            _service = new BattleResultService(_reserve, _conquest);

            // Two kinds of the player's troops and one enemy kind; the numbers of each battle are set per test.
            _soldier = new FakeUnitDefinition();
            _recruit = new FakeUnitDefinition();
            _enemy = new FakeUnitDefinition();
        }

        [Test]
        public void Constructor_NullReserve_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleResultService(null, _conquest));
        }

        [Test]
        public void Constructor_NullConquest_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleResultService(_reserve, null));
        }

        [Test]
        public void Apply_NullRegion_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _service.Apply(null, QuickVictory()));
        }

        [Test]
        public void Apply_NullSimulation_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _service.Apply(_map.Porto, null));
        }

        [Test]
        public void Apply_RegionNotOnMap_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _service.Apply(new FakeRegionDefinition(), QuickVictory()));
        }

        [Test]
        public void Apply_BattleNotOver_ThrowsInvalidOperationAndChangesNothing()
        {
            BattleSimulation simulation = Simulate(
                TestBattle.Unit(BattleSide.Attacker, 2, 2, _soldier),
                TestBattle.Unit(BattleSide.Defender, 7, 2, _enemy));

            Assert.Throws<InvalidOperationException>(() => _service.Apply(_map.Porto, simulation));
            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(0));
            Assert.That(_conquest.IsOwned(_map.Porto), Is.False);
        }

        [Test]
        public void Apply_LockedRegion_ThrowsInvalidOperationAndChangesNothing()
        {
            Assert.Throws<InvalidOperationException>(() => _service.Apply(_map.Coimbra, QuickVictory()));
            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(0));
            Assert.That(_conquest.IsOwned(_map.Coimbra), Is.False);
        }

        [Test]
        public void Apply_OwnedRegion_ThrowsInvalidOperationAndChangesNothing()
        {
            Assert.Throws<InvalidOperationException>(() => _service.Apply(_map.Guimaraes, QuickVictory()));
            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(0));
        }

        [Test]
        public void Apply_Victory_ConquersTheRegion()
        {
            BattleReport report = _service.Apply(_map.Porto, QuickVictory());

            Assert.That(_conquest.IsOwned(_map.Porto), Is.True);
            Assert.That(report.IsVictory, Is.True);
            Assert.That(report.Outcome, Is.EqualTo(BattleOutcome.AttackerVictory));
            Assert.That(report.Region, Is.SameAs(_map.Porto));
        }

        [Test]
        public void Apply_Victory_SurvivorsGoBackToTheReserve()
        {
            BattleReport report = _service.Apply(_map.Porto, QuickVictory());

            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(1));
            Assert.That(report.Survivors, Is.EqualTo(new[] { new UnitCount(_soldier, 1) }));
            Assert.That(report.Losses, Is.Empty);
        }

        [Test]
        public void Apply_VictoryWithALoss_ReturnsOnlyTheSurvivorAndReportsTheLoss()
        {
            // The weak recruit and the soldier both hit the defender on tick 1 (25 → 5); the defender,
            // choosing the weaker of two adjacent targets, kills the recruit; the soldier finishes it on tick 2.
            _recruit.WithCombatStats(maxHealth: 10, damage: 10);
            _soldier.WithCombatStats(maxHealth: 100, damage: 10);
            _enemy.WithCombatStats(maxHealth: 25, damage: 10);
            BattleSimulation simulation = RunToEnd(Simulate(
                TestBattle.Unit(BattleSide.Attacker, 1, 2, _recruit),
                TestBattle.Unit(BattleSide.Attacker, 1, 3, _soldier),
                TestBattle.Unit(BattleSide.Defender, 2, 2, _enemy)));

            BattleReport report = _service.Apply(_map.Porto, simulation);

            Assert.That(report.IsVictory, Is.True);
            Assert.That(report.Survivors, Is.EqualTo(new[] { new UnitCount(_soldier, 1) }));
            Assert.That(report.Losses, Is.EqualTo(new[] { new UnitCount(_recruit, 1) }));
            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(1));
            Assert.That(_reserve.GetCount(_recruit), Is.EqualTo(0));
        }

        [Test]
        public void Apply_SeveralTroopsOfAKind_GroupsThemByKindInDeployOrder()
        {
            _enemy.WithCombatStats(maxHealth: 1);
            BattleSimulation simulation = RunToEnd(Simulate(
                TestBattle.StandingUnit(BattleSide.Attacker, 0, 0, _recruit),
                TestBattle.Unit(BattleSide.Attacker, 2, 2, _soldier),
                TestBattle.StandingUnit(BattleSide.Attacker, 0, 5, _recruit),
                TestBattle.Unit(BattleSide.Defender, 3, 2, _enemy)));

            BattleReport report = _service.Apply(_map.Porto, simulation);

            Assert.That(report.Survivors, Is.EqualTo(new[] { new UnitCount(_recruit, 2), new UnitCount(_soldier, 1) }));
            Assert.That(_reserve.GetCount(_recruit), Is.EqualTo(2));
            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(1));
        }

        [Test]
        public void Apply_WoundedSurvivor_StartsTheNextBattleWithFullHealth()
        {
            // Tick 1: the soldier hits (15 → 5) and takes a hit (100 → 70); tick 2: it wins.
            _soldier.WithCombatStats(maxHealth: 100, damage: 10);
            _enemy.WithCombatStats(maxHealth: 15, damage: 30);
            BattleSimulation simulation = RunToEnd(Simulate(
                TestBattle.Unit(BattleSide.Attacker, 2, 2, _soldier),
                TestBattle.Unit(BattleSide.Defender, 3, 2, _enemy)));
            Assert.That(simulation.Units[0].Health, Is.EqualTo(70));

            _service.Apply(_map.Porto, simulation);

            BattleDeployment nextBattle = new BattleDeployment(new FakeBattleSettings(), _reserve, Garrison(_enemy));
            nextBattle.TryDeploy(_soldier, new GridPosition(0, 0));
            IReadOnlyList<BattleUnit> units = nextBattle.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));
            Assert.That(units[0].Health, Is.EqualTo(100));
        }

        [Test]
        public void Apply_DefeatWithEveryAttackerDead_KeepsTheOwnerAndReportsTheLosses()
        {
            _soldier.WithCombatStats(maxHealth: 10, damage: 10);
            _enemy.WithCombatStats(maxHealth: 100, damage: 10);
            BattleSimulation simulation = RunToEnd(Simulate(
                TestBattle.Unit(BattleSide.Attacker, 2, 2, _soldier),
                TestBattle.Unit(BattleSide.Defender, 3, 2, _enemy)));

            BattleReport report = _service.Apply(_map.Porto, simulation);

            Assert.That(report.IsVictory, Is.False);
            Assert.That(report.Outcome, Is.EqualTo(BattleOutcome.DefenderVictory));
            Assert.That(report.Survivors, Is.Empty);
            Assert.That(report.Losses, Is.EqualTo(new[] { new UnitCount(_soldier, 1) }));
            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(0));
            Assert.That(_conquest.IsOwned(_map.Porto), Is.False);
        }

        [Test]
        public void Apply_DefeatByTimeUp_SurvivorsGoBackAndTheRegionCanBeAttackedAgain()
        {
            // Two units that never walk and never reach each other: time runs out.
            BattleSimulation simulation = RunToEnd(Simulate(
                new FakeBattleSettings(tickLimit: 2),
                TestBattle.StandingUnit(BattleSide.Attacker, 0, 0, _soldier),
                TestBattle.StandingUnit(BattleSide.Defender, 9, 5, _enemy)));

            BattleReport report = _service.Apply(_map.Porto, simulation);

            Assert.That(report.IsVictory, Is.False);
            Assert.That(report.Survivors, Is.EqualTo(new[] { new UnitCount(_soldier, 1) }));
            Assert.That(report.Losses, Is.Empty);
            Assert.That(_reserve.GetCount(_soldier), Is.EqualTo(1));
            Assert.That(_conquest.GetStatus(_map.Porto), Is.EqualTo(RegionStatus.Attackable));
        }

        [Test]
        public void Apply_Defeat_DoesNotRaiseRegionConquered()
        {
            int conquered = 0;
            _conquest.RegionConquered += _ => conquered++;
            BattleSimulation simulation = RunToEnd(Simulate(
                new FakeBattleSettings(tickLimit: 1),
                TestBattle.StandingUnit(BattleSide.Attacker, 0, 0, _soldier),
                TestBattle.StandingUnit(BattleSide.Defender, 9, 5, _enemy)));

            _service.Apply(_map.Porto, simulation);

            Assert.That(conquered, Is.EqualTo(0));
        }

        [Test]
        public void Apply_Victory_SurvivorsAreBackBeforeRegionConquered()
        {
            int countDuringEvent = -1;
            _conquest.RegionConquered += _ => countDuringEvent = _reserve.GetCount(_soldier);

            _service.Apply(_map.Porto, QuickVictory());

            Assert.That(countDuringEvent, Is.EqualTo(1));
        }

        [Test]
        public void Apply_FullBattleAgainstARegion_ReserveKeepsUndeployedTroopsAndGetsSurvivorsBack()
        {
            // From the deploy to the result: 3 Espadachins in the reserve, 2 go to battle against a weak garrison.
            FakeUnitDefinition swordsman = TestBattle.Swordsman();
            _enemy.WithCombatStats(maxHealth: 5, damage: 1);
            _map.Porto.WithGarrison(new UnitPlacement(_enemy, new GridPosition(7, 2)));
            _reserve.Add(swordsman, 3);

            var deployment = new BattleDeployment(new FakeBattleSettings(), _reserve, _map.Porto.Garrison);
            deployment.TryDeploy(swordsman, new GridPosition(2, 2));
            deployment.TryDeploy(swordsman, new GridPosition(2, 3));
            IReadOnlyList<BattleUnit> units = deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));
            Assert.That(_reserve.GetCount(swordsman), Is.EqualTo(1));

            BattleReport report = _service.Apply(_map.Porto, RunToEnd(new BattleSimulation(new FakeBattleSettings(), units)));

            Assert.That(report.IsVictory, Is.True);
            Assert.That(_reserve.GetCount(swordsman), Is.EqualTo(3));
            Assert.That(_conquest.IsOwned(_map.Porto), Is.True);
            Assert.That(_conquest.GetStatus(_map.Coimbra), Is.EqualTo(RegionStatus.Attackable));
        }

        // One attacker next to a one-health defender: the attacker wins on tick 1 with no loss.
        private BattleSimulation QuickVictory()
        {
            _enemy.WithCombatStats(maxHealth: 1);
            return RunToEnd(Simulate(
                TestBattle.Unit(BattleSide.Attacker, 2, 2, _soldier),
                TestBattle.Unit(BattleSide.Defender, 3, 2, _enemy)));
        }

        private static BattleSimulation Simulate(params BattleUnit[] units)
        {
            return Simulate(new FakeBattleSettings(), units);
        }

        private static BattleSimulation Simulate(FakeBattleSettings settings, params BattleUnit[] units)
        {
            return new BattleSimulation(settings, units);
        }

        private static BattleSimulation RunToEnd(BattleSimulation simulation)
        {
            while (!simulation.IsOver)
            {
                simulation.Tick();
            }

            return simulation;
        }

        private static UnitPlacement[] Garrison(IUnitDefinition unit)
        {
            return new[] { new UnitPlacement(unit, new GridPosition(9, 0)) };
        }
    }
}
