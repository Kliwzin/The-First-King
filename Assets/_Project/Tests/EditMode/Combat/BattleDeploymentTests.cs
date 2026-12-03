using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat
{
    public sealed class BattleDeploymentTests
    {
        private FakeBattleSettings _settings;
        private Reserve _reserve;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _archer;
        private FakeUnitDefinition _enemyInfantryman;
        private UnitPlacement[] _garrison;
        private BattleDeployment _deployment;
        private int _changedCount;

        [SetUp]
        public void SetUp()
        {
            _settings = new FakeBattleSettings();
            _swordsman = TestBattle.Swordsman();
            _archer = TestBattle.Archer();
            _enemyInfantryman = TestBattle.Infantryman();

            // Part of the starting army from doc 03: 4 Espadachins and 2 Arqueiros.
            _reserve = new Reserve();
            _reserve.Add(_swordsman, 4);
            _reserve.Add(_archer, 2);

            _garrison = new[]
            {
                new UnitPlacement(_enemyInfantryman, new GridPosition(7, 2)),
                new UnitPlacement(_enemyInfantryman, new GridPosition(7, 3))
            };

            _deployment = CreateDeployment(_garrison);
            _changedCount = 0;
            _deployment.Changed += () => _changedCount++;
        }

        [Test]
        public void Constructor_NullSettings_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleDeployment(null, _reserve, _garrison));
        }

        [Test]
        public void Constructor_NullReserve_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleDeployment(_settings, null, _garrison));
        }

        [Test]
        public void Constructor_NullDefenders_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleDeployment(_settings, _reserve, null));
        }

        [Test]
        public void Constructor_NoDefenders_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => CreateDeployment(Array.Empty<UnitPlacement>()));
        }

        [TestCase(6, 0)]
        [TestCase(0, 0)]
        [TestCase(10, 0)]
        [TestCase(8, 6)]
        [TestCase(8, -1)]
        public void Constructor_DefenderOutsideDefenderZone_ThrowsArgument(int x, int y)
        {
            var defenders = new[] { new UnitPlacement(_enemyInfantryman, new GridPosition(x, y)) };

            Assert.Throws<ArgumentException>(() => CreateDeployment(defenders));
        }

        [Test]
        public void Constructor_TwoDefendersOnSameTile_ThrowsArgument()
        {
            var defenders = new[]
            {
                new UnitPlacement(_enemyInfantryman, new GridPosition(8, 1)),
                new UnitPlacement(_enemyInfantryman, new GridPosition(8, 1))
            };

            Assert.Throws<ArgumentException>(() => CreateDeployment(defenders));
        }

        [Test]
        public void Constructor_DefenderWithoutTroop_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => CreateDeployment(new[] { default(UnitPlacement) }));
        }

        [Test]
        public void Constructor_ZonesOverlap_ThrowsArgument()
        {
            var settings = new FakeBattleSettings(attackerDeployColumns: 6, defenderDeployColumns: 5);

            Assert.Throws<ArgumentException>(() => new BattleDeployment(settings, _reserve, _garrison));
        }

        [TestCase(0, 3)]
        [TestCase(3, 0)]
        public void Constructor_ZoneWithoutColumns_ThrowsArgument(int attackerColumns, int defenderColumns)
        {
            var settings = new FakeBattleSettings(attackerDeployColumns: attackerColumns, defenderDeployColumns: defenderColumns);

            Assert.Throws<ArgumentException>(() => new BattleDeployment(settings, _reserve, _garrison));
        }

        [Test]
        public void Constructor_ValidGarrison_KeepsDefendersInOrderWithNoAttackers()
        {
            Assert.That(_deployment.Defenders, Is.EqualTo(_garrison));
            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_deployment.IsConfirmed, Is.False);
        }

        [Test]
        public void Constructor_GridSizeComesFromSettings()
        {
            Assert.That(_deployment.Width, Is.EqualTo(10));
            Assert.That(_deployment.Height, Is.EqualTo(6));
        }

        [Test]
        public void CanConfirm_NoAttackers_IsFalse()
        {
            Assert.That(_deployment.CanConfirm, Is.False);
        }

        [TestCase(0, 0, true)]
        [TestCase(2, 5, true)]
        [TestCase(3, 0, false)]
        [TestCase(7, 2, false)]
        [TestCase(-1, 0, false)]
        [TestCase(0, 6, false)]
        public void IsInAttackerZone_Cell_MatchesLeftColumns(int x, int y, bool expected)
        {
            Assert.That(_deployment.IsInAttackerZone(new GridPosition(x, y)), Is.EqualTo(expected));
        }

        [TestCase(7, 0, true)]
        [TestCase(9, 5, true)]
        [TestCase(6, 0, false)]
        [TestCase(10, 0, false)]
        [TestCase(8, -1, false)]
        public void IsInDefenderZone_Cell_MatchesRightColumns(int x, int y, bool expected)
        {
            Assert.That(_deployment.IsInDefenderZone(new GridPosition(x, y)), Is.EqualTo(expected));
        }

        [Test]
        public void CanDeployAt_FreeTileOfAttackerZone_IsTrue()
        {
            Assert.That(_deployment.CanDeployAt(new GridPosition(1, 3)), Is.True);
        }

        [Test]
        public void CanDeployAt_TileWithTroop_IsFalse()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(1, 3));

            Assert.That(_deployment.CanDeployAt(new GridPosition(1, 3)), Is.False);
        }

        [TestCase(3, 3)]
        [TestCase(7, 2)]
        [TestCase(-1, 0)]
        public void CanDeployAt_OutsideAttackerZone_IsFalse(int x, int y)
        {
            Assert.That(_deployment.CanDeployAt(new GridPosition(x, y)), Is.False);
        }

        [Test]
        public void TryDeploy_FreeTileWithTroopInReserve_PlacesTroopAndTakesItFromReserve()
        {
            bool deployed = _deployment.TryDeploy(_swordsman, new GridPosition(2, 2));

            Assert.That(deployed, Is.True);
            Assert.That(_deployment.Attackers, Is.EqualTo(new[] { new UnitPlacement(_swordsman, new GridPosition(2, 2)) }));
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(3));
        }

        [Test]
        public void TryDeploy_Success_RaisesChangedAndAllowsConfirm()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 2));

            Assert.That(_changedCount, Is.EqualTo(1));
            Assert.That(_deployment.CanConfirm, Is.True);
        }

        [Test]
        public void TryDeploy_NoTroopOfThatKindInReserve_ReturnsFalseAndChangesNothing()
        {
            var lancer = new FakeUnitDefinition();

            bool deployed = _deployment.TryDeploy(lancer, new GridPosition(0, 0));

            Assert.That(deployed, Is.False);
            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_changedCount, Is.EqualTo(0));
        }

        [Test]
        public void TryDeploy_ReserveRunsOut_ReturnsFalse()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 0));
            _deployment.TryDeploy(_archer, new GridPosition(0, 1));

            bool deployed = _deployment.TryDeploy(_archer, new GridPosition(0, 2));

            Assert.That(deployed, Is.False);
            Assert.That(_deployment.Attackers.Count, Is.EqualTo(2));
            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(0));
        }

        [TestCase(3, 0)]
        [TestCase(7, 2)]
        [TestCase(-1, 0)]
        [TestCase(0, 6)]
        public void TryDeploy_OutsideAttackerZone_ThrowsInvalidOperationAndKeepsReserve(int x, int y)
        {
            Assert.Throws<InvalidOperationException>(() => _deployment.TryDeploy(_swordsman, new GridPosition(x, y)));
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(4));
        }

        [Test]
        public void TryDeploy_TakenTile_ThrowsInvalidOperationAndKeepsReserve()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(1, 1));

            Assert.Throws<InvalidOperationException>(() => _deployment.TryDeploy(_archer, new GridPosition(1, 1)));
            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(2));
        }

        [Test]
        public void TryDeploy_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _deployment.TryDeploy(null, new GridPosition(0, 0)));
        }

        [Test]
        public void TryDeploy_SeveralTroops_KeepsDeployOrder()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 4));
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.That(_deployment.Attackers, Is.EqualTo(new[]
            {
                new UnitPlacement(_archer, new GridPosition(0, 4)),
                new UnitPlacement(_swordsman, new GridPosition(2, 1))
            }));
        }

        [Test]
        public void TryGetAttackerAt_TileWithTroop_ReturnsItsPlacement()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 4));

            bool found = _deployment.TryGetAttackerAt(new GridPosition(0, 4), out UnitPlacement placement);

            Assert.That(found, Is.True);
            Assert.That(placement.Unit, Is.SameAs(_archer));
        }

        [Test]
        public void TryGetAttackerAt_TileOfDefender_ReturnsFalse()
        {
            Assert.That(_deployment.TryGetAttackerAt(new GridPosition(7, 2), out _), Is.False);
        }

        [Test]
        public void Move_ToFreeTile_ChangesPositionAndKeepsDeployOrder()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 4));
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Move(new GridPosition(0, 4), new GridPosition(1, 5));

            Assert.That(_deployment.Attackers, Is.EqualTo(new[]
            {
                new UnitPlacement(_archer, new GridPosition(1, 5)),
                new UnitPlacement(_swordsman, new GridPosition(2, 1))
            }));
            Assert.That(_deployment.CanDeployAt(new GridPosition(0, 4)), Is.True);
        }

        [Test]
        public void Move_ToFreeTile_RaisesChangedAndKeepsReserve()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Move(new GridPosition(2, 1), new GridPosition(2, 2));

            Assert.That(_changedCount, Is.EqualTo(2));
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(3));
        }

        [Test]
        public void Move_ToSameTile_DoesNothing()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Move(new GridPosition(2, 1), new GridPosition(2, 1));

            Assert.That(_deployment.Attackers[0].Position, Is.EqualTo(new GridPosition(2, 1)));
            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void Move_ToTakenTile_ThrowsInvalidOperation()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));
            _deployment.TryDeploy(_archer, new GridPosition(0, 1));

            Assert.Throws<InvalidOperationException>(() => _deployment.Move(new GridPosition(2, 1), new GridPosition(0, 1)));
        }

        [Test]
        public void Move_OutsideAttackerZone_ThrowsInvalidOperation()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.Throws<InvalidOperationException>(() => _deployment.Move(new GridPosition(2, 1), new GridPosition(3, 1)));
        }

        [Test]
        public void Move_FromTileWithoutTroop_ThrowsInvalidOperation()
        {
            Assert.Throws<InvalidOperationException>(() => _deployment.Move(new GridPosition(0, 0), new GridPosition(1, 0)));
        }

        [Test]
        public void ReturnToReserve_TileWithTroop_GivesTroopBackAndFreesTile()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.ReturnToReserve(new GridPosition(2, 1));

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(4));
            Assert.That(_deployment.CanDeployAt(new GridPosition(2, 1)), Is.True);
        }

        [Test]
        public void ReturnToReserve_TileWithTroop_RaisesChanged()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.ReturnToReserve(new GridPosition(2, 1));

            Assert.That(_changedCount, Is.EqualTo(2));
        }

        [Test]
        public void ReturnToReserve_OneOfSeveral_KeepsOrderOfTheOthers()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 0));
            _deployment.TryDeploy(_swordsman, new GridPosition(1, 0));
            _deployment.TryDeploy(_archer, new GridPosition(2, 0));

            _deployment.ReturnToReserve(new GridPosition(1, 0));

            Assert.That(_deployment.Attackers, Is.EqualTo(new[]
            {
                new UnitPlacement(_archer, new GridPosition(0, 0)),
                new UnitPlacement(_archer, new GridPosition(2, 0))
            }));
        }

        [Test]
        public void ReturnToReserve_TileWithoutTroop_ThrowsInvalidOperation()
        {
            Assert.Throws<InvalidOperationException>(() => _deployment.ReturnToReserve(new GridPosition(0, 0)));
        }

        [Test]
        public void ReturnAllToReserve_SeveralTroops_GivesThemAllBackAndFreesTheTiles()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 0));
            _deployment.TryDeploy(_swordsman, new GridPosition(1, 0));
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 5));

            _deployment.ReturnAllToReserve();

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(4));
            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(2));
            Assert.That(_deployment.CanDeployAt(new GridPosition(2, 5)), Is.True);
            Assert.That(_deployment.CanConfirm, Is.False);
        }

        [Test]
        public void ReturnAllToReserve_SeveralTroops_RaisesChangedOnce()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 0));
            _deployment.TryDeploy(_swordsman, new GridPosition(1, 0));
            _changedCount = 0;

            _deployment.ReturnAllToReserve();

            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void ReturnAllToReserve_SeveralTroops_TilesAreFreeWhenTheReserveReportsTheCounts()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(1, 0));
            var attackersSeen = new List<int>();
            _reserve.CountChanged += (unit, count) => attackersSeen.Add(_deployment.Attackers.Count);

            _deployment.ReturnAllToReserve();

            Assert.That(attackersSeen, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void ReturnAllToReserve_NoTroop_DoesNothing()
        {
            _deployment.ReturnAllToReserve();

            Assert.That(_changedCount, Is.EqualTo(0));
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(4));
        }

        [Test]
        public void ReturnAllToReserve_AfterConfirm_ThrowsInvalidOperationAndKeepsReserve()
        {
            ConfirmWithOneTroop();

            Assert.Throws<InvalidOperationException>(() => _deployment.ReturnAllToReserve());
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(3));
        }

        [Test]
        public void Confirm_AttackersAndDefenders_CreatesAttackersFirstInDeployOrder()
        {
            _deployment.TryDeploy(_archer, new GridPosition(0, 4));
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            IReadOnlyList<BattleUnit> units = _deployment.Confirm(CreateFactory());

            Assert.That(units.Count, Is.EqualTo(4));
            AssertUnit(units[0], _archer, BattleSide.Attacker, new GridPosition(0, 4));
            AssertUnit(units[1], _swordsman, BattleSide.Attacker, new GridPosition(2, 1));
            AssertUnit(units[2], _enemyInfantryman, BattleSide.Defender, new GridPosition(7, 2));
            AssertUnit(units[3], _enemyInfantryman, BattleSide.Defender, new GridPosition(7, 3));
        }

        [Test]
        public void Confirm_MovedTroop_StandsOnItsNewTile()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));
            _deployment.Move(new GridPosition(2, 1), new GridPosition(1, 5));

            IReadOnlyList<BattleUnit> units = _deployment.Confirm(CreateFactory());

            Assert.That(units[0].Position, Is.EqualTo(new GridPosition(1, 5)));
        }

        [Test]
        public void Confirm_WithTroops_MarksConfirmedAndRaisesChanged()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Confirm(CreateFactory());

            Assert.That(_deployment.IsConfirmed, Is.True);
            Assert.That(_deployment.CanConfirm, Is.False);
            Assert.That(_changedCount, Is.EqualTo(2));
        }

        [Test]
        public void Confirm_WithTroops_DoesNotGiveThemBackToReserve()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            _deployment.Confirm(CreateFactory());

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(3));
        }

        [Test]
        public void Confirm_Units_StartABattle()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            var simulation = new BattleSimulation(_settings, _deployment.Confirm(CreateFactory()));

            Assert.That(simulation.Units.Count, Is.EqualTo(3));
            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.InProgress));
        }

        [Test]
        public void Confirm_NoTroops_ThrowsInvalidOperation()
        {
            Assert.Throws<InvalidOperationException>(() => _deployment.Confirm(CreateFactory()));
        }

        [Test]
        public void Confirm_NullFactory_ThrowsArgumentNull()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));

            Assert.Throws<ArgumentNullException>(() => _deployment.Confirm(null));
        }

        [Test]
        public void Confirm_Twice_ThrowsInvalidOperation()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));
            _deployment.Confirm(CreateFactory());

            Assert.Throws<InvalidOperationException>(() => _deployment.Confirm(CreateFactory()));
        }

        [Test]
        public void TryDeploy_AfterConfirm_ThrowsInvalidOperation()
        {
            ConfirmWithOneTroop();

            Assert.Throws<InvalidOperationException>(() => _deployment.TryDeploy(_swordsman, new GridPosition(0, 0)));
        }

        [Test]
        public void Move_AfterConfirm_ThrowsInvalidOperation()
        {
            ConfirmWithOneTroop();

            Assert.Throws<InvalidOperationException>(() => _deployment.Move(new GridPosition(2, 1), new GridPosition(2, 2)));
        }

        [Test]
        public void ReturnToReserve_AfterConfirm_ThrowsInvalidOperationAndKeepsReserve()
        {
            ConfirmWithOneTroop();

            Assert.Throws<InvalidOperationException>(() => _deployment.ReturnToReserve(new GridPosition(2, 1)));
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(3));
        }

        private BattleDeployment CreateDeployment(IEnumerable<UnitPlacement> defenders)
        {
            return new BattleDeployment(_settings, _reserve, defenders);
        }

        private void ConfirmWithOneTroop()
        {
            _deployment.TryDeploy(_swordsman, new GridPosition(2, 1));
            _deployment.Confirm(CreateFactory());
        }

        private static IBattleUnitFactory CreateFactory()
        {
            return new BattleUnitFactory(new BaseDamageCalculator());
        }

        private static void AssertUnit(BattleUnit unit, IUnitDefinition definition, BattleSide side, GridPosition position)
        {
            Assert.That(unit.Definition, Is.SameAs(definition));
            Assert.That(unit.Side, Is.EqualTo(side));
            Assert.That(unit.Position, Is.EqualTo(position));
        }
    }
}
