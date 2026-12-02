using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Units;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class ContentTablesTests
    {
        private static CsvTable Units()
        {
            return TestTables.Units(TestTables.InfanteMouroRow, TestTables.ArqueiroMouroRow, TestTables.CavaleiroRow);
        }

        [Test]
        public void Read_NullTable_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => ContentTables.Read(null, TestTables.Garrisons(), TestTables.Rewards()));
            Assert.Throws<ArgumentNullException>(() => ContentTables.Read(Units(), null, TestTables.Rewards()));
            Assert.Throws<ArgumentNullException>(() => ContentTables.Read(Units(), TestTables.Garrisons(), null));
        }

        [Test]
        public void Read_ValidTables_ReadsTheThreeOfThem()
        {
            ContentTables tables = ContentTables.Read(Units(), TestTables.Garrisons("Bragança;4;2"), TestTables.Rewards("Coimbra;;;;;Cavaleiro"));

            Assert.That(tables.Units.Count, Is.EqualTo(3));
            Assert.That(tables.Garrisons[0].Region, Is.EqualTo("Bragança"));
            Assert.That(tables.Rewards[0].UnlockedUnits, Is.EqualTo(new[] { "Cavaleiro" }));
        }

        [Test]
        public void Read_GarrisonColumnThatIsNotATroop_ThrowsFormatNamingIt()
        {
            CsvTable garrisons = TestTables.Table("Garrisons.csv", "Region;InfanteMouro;Elefante", "Bragança;4;");

            var exception = Assert.Throws<FormatException>(() => ContentTables.Read(Units(), garrisons, TestTables.Rewards()));

            Assert.That(exception.Message, Does.Contain("Elefante"));
        }

        [Test]
        public void Read_UnlockedTroopThatIsNotATroop_ThrowsFormatNamingIt()
        {
            var exception = Assert.Throws<FormatException>(() => ContentTables.Read(Units(), TestTables.Garrisons(), TestTables.Rewards("Viseu;;;;;Machadeiro")));

            Assert.That(exception.Message, Does.Contain("Machadeiro"));
        }

        [Test]
        public void GetUnit_KnownAssetInAnyCase_ReturnsTheRow()
        {
            ContentTables tables = ContentTables.Read(Units(), TestTables.Garrisons(), TestTables.Rewards());

            Assert.That(tables.GetUnit("cavaleiro"), Is.SameAs(tables.Units[2]));
        }

        [Test]
        public void GetUnit_UnknownAsset_ThrowsArgument()
        {
            ContentTables tables = ContentTables.Read(Units(), TestTables.Garrisons(), TestTables.Rewards());

            Assert.Throws<ArgumentException>(() => tables.GetUnit("Elefante"));
        }

        [Test]
        public void GetGarrisonCounts_Garrison_CountsTheTroopsOfTheUnitsTable()
        {
            ContentTables tables = ContentTables.Read(Units(), TestTables.Garrisons("Bragança;4;2"), TestTables.Rewards());

            IReadOnlyList<UnitCount> counts = tables.GetGarrisonCounts(tables.Garrisons[0]);

            Assert.That(counts, Is.EqualTo(new[] { new UnitCount(tables.Units[0], 4), new UnitCount(tables.Units[1], 2) }));
        }

        [Test]
        public void GetGarrisonCounts_Null_ThrowsArgumentNull()
        {
            ContentTables tables = ContentTables.Read(Units(), TestTables.Garrisons(), TestTables.Rewards());

            Assert.Throws<ArgumentNullException>(() => tables.GetGarrisonCounts(null));
        }
    }
}
