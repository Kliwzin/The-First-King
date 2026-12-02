using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Editor.Content;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class GarrisonLayoutTests
    {
        private FakeUnitDefinition _infantry;
        private FakeUnitDefinition _spearman;
        private FakeUnitDefinition _archer;
        private FakeUnitDefinition _thrower;
        private GarrisonLayout _layout;

        [SetUp]
        public void SetUp()
        {
            // Doc 03 grid (10×6, garrison on columns 7–9); ranges of the Infante (1), Arqueiro (4) and Arremessador (2).
            _infantry = new FakeUnitDefinition().WithCombatStats(attackRange: 1);
            _spearman = new FakeUnitDefinition().WithCombatStats(attackRange: 1);
            _archer = new FakeUnitDefinition().WithCombatStats(UnitClass.Ranged, attackRange: 4);
            _thrower = new FakeUnitDefinition().WithCombatStats(UnitClass.Ranged, attackRange: 2);
            _layout = new GarrisonLayout(new FakeBattleSettings());
        }

        private static GridPosition[] Tiles(IReadOnlyList<UnitPlacement> placements, IUnitDefinition unit)
        {
            return placements.Where(placement => placement.Unit == unit).Select(placement => placement.Position).ToArray();
        }

        private static GridPosition At(int x, int y)
        {
            return new GridPosition(x, y);
        }

        [Test]
        public void Constructor_NullSettings_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new GarrisonLayout(null));
        }

        [TestCase(10, 6, 0)]
        [TestCase(10, 6, 11)]
        [TestCase(10, 0, 3)]
        public void Constructor_NoRoomForAGarrison_ThrowsArgument(int width, int height, int defenderColumns)
        {
            var settings = new FakeBattleSettings(gridWidth: width, gridHeight: height, defenderDeployColumns: defenderColumns);

            Assert.Throws<ArgumentException>(() => new GarrisonLayout(settings));
        }

        [Test]
        public void Capacity_Doc03Grid_IsThreeColumnsOfSix()
        {
            Assert.That(_layout.Capacity, Is.EqualTo(18));
        }

        [Test]
        public void Place_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _layout.Place(null));
        }

        [Test]
        public void Place_NoSoldier_ReturnsEmpty()
        {
            Assert.That(_layout.Place(Array.Empty<UnitCount>()), Is.Empty);
        }

        [Test]
        public void Place_SixMelee_FillTheFrontColumnFromTheMiddleToTheEdges()
        {
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_infantry, 6) });

            Assert.That(Tiles(placements, _infantry), Is.EqualTo(new[] { At(7, 2), At(7, 3), At(7, 1), At(7, 4), At(7, 0), At(7, 5) }));
        }

        [Test]
        public void Place_Doc03Bragança_PutsInfantryInFrontAndArchersAtTheBack()
        {
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_infantry, 4), new UnitCount(_archer, 2) });

            Assert.That(Tiles(placements, _infantry), Is.EqualTo(new[] { At(7, 2), At(7, 3), At(7, 1), At(7, 4) }));
            Assert.That(Tiles(placements, _archer), Is.EqualTo(new[] { At(9, 2), At(9, 3) }));
        }

        [Test]
        public void Place_MeleeAndRanged_ListsTheMeleeFirst()
        {
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_archer, 1), new UnitCount(_infantry, 1) });

            Assert.That(placements[0].Unit, Is.SameAs(_infantry));
            Assert.That(placements[1].Unit, Is.SameAs(_archer));
        }

        [Test]
        public void Place_TwoMeleeTroops_KeepTheGivenOrder()
        {
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_spearman, 1), new UnitCount(_infantry, 1) });

            Assert.That(Tiles(placements, _spearman), Is.EqualTo(new[] { At(7, 2) }));
            Assert.That(Tiles(placements, _infantry), Is.EqualTo(new[] { At(7, 3) }));
        }

        [Test]
        public void Place_TwoRangedTroops_PutsTheLongestRangeAtTheBack()
        {
            // The thrower comes first in the list, but the archer shoots farther, so it takes the back column.
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_thrower, 7), new UnitCount(_archer, 2) });

            Assert.That(Tiles(placements, _archer), Is.EqualTo(new[] { At(9, 2), At(9, 3) }));
            Assert.That(Tiles(placements, _thrower), Is.EqualTo(new[] { At(9, 1), At(9, 4), At(9, 0), At(9, 5), At(8, 2), At(8, 3), At(8, 1) }));
        }

        [Test]
        public void Place_Doc03Lisboa_MeleeSpillsBackAndRangedTakesTheTilesLeft()
        {
            // Lisboa (doc 03): 14 melee + 4 archers = 18, the whole zone.
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_infantry, 14), new UnitCount(_archer, 4) });

            Assert.That(Tiles(placements, _infantry).Count(tile => tile.X == 7), Is.EqualTo(6));
            Assert.That(Tiles(placements, _infantry).Count(tile => tile.X == 8), Is.EqualTo(6));
            Assert.That(Tiles(placements, _infantry).Where(tile => tile.X == 9), Is.EqualTo(new[] { At(9, 2), At(9, 3) }));
            Assert.That(Tiles(placements, _archer), Is.EqualTo(new[] { At(9, 1), At(9, 4), At(9, 0), At(9, 5) }));
        }

        [Test]
        public void Place_FullZone_UsesEveryTileOfTheDefenderZoneOnce()
        {
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_infantry, 9), new UnitCount(_archer, 9) });

            GridPosition[] tiles = placements.Select(placement => placement.Position).ToArray();
            Assert.That(tiles.Distinct().Count(), Is.EqualTo(18));
            Assert.That(tiles.All(tile => tile.X >= 7 && tile.X <= 9 && tile.Y >= 0 && tile.Y <= 5), Is.True);
        }

        [Test]
        public void Place_Result_IsAValidGarrisonForABattle()
        {
            var settings = new FakeBattleSettings();
            IReadOnlyList<UnitPlacement> placements = new GarrisonLayout(settings)
                .Place(new[] { new UnitCount(_infantry, 5), new UnitCount(_spearman, 4), new UnitCount(_thrower, 3), new UnitCount(_archer, 4) });

            // The same check the game makes on every garrison at startup.
            Assert.DoesNotThrow(() => new BattleDeployment(settings, new Reserve(), placements));
        }

        [Test]
        public void Place_ZeroCount_IsSkipped()
        {
            IReadOnlyList<UnitPlacement> placements = _layout.Place(new[] { new UnitCount(_archer, 0), new UnitCount(_infantry, 1) });

            Assert.That(placements.Count, Is.EqualTo(1));
            Assert.That(placements[0].Unit, Is.SameAs(_infantry));
        }

        [Test]
        public void Place_MoreSoldiersThanTiles_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => _layout.Place(new[] { new UnitCount(_infantry, 10), new UnitCount(_archer, 9) }));
        }

        [Test]
        public void Place_OtherGrid_UsesItsOwnDefenderZone()
        {
            // 8 columns, 4 rows, garrison on the last 2 columns (6 and 7); the middle of 4 rows is 1, 2, then 0, 3.
            var layout = new GarrisonLayout(new FakeBattleSettings(gridWidth: 8, gridHeight: 4, defenderDeployColumns: 2));

            IReadOnlyList<UnitPlacement> placements = layout.Place(new[] { new UnitCount(_infantry, 3), new UnitCount(_archer, 1) });

            Assert.That(layout.Capacity, Is.EqualTo(8));
            Assert.That(Tiles(placements, _infantry), Is.EqualTo(new[] { At(6, 1), At(6, 2), At(6, 0) }));
            Assert.That(Tiles(placements, _archer), Is.EqualTo(new[] { At(7, 1) }));
        }
    }
}
