using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class GarrisonTableReaderTests
    {
        [Test]
        public void Read_NullTable_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => GarrisonTableReader.Read(null));
        }

        [Test]
        public void Read_Doc03Bragança_ReadsTheCountsInTheOrderOfTheColumns()
        {
            GarrisonRow garrison = GarrisonTableReader.Read(TestTables.Garrisons("Bragança;4;2"))[0];

            Assert.That(garrison.Region, Is.EqualTo("Bragança"));
            Assert.That(garrison.Counts, Is.EqualTo(new[] { new GarrisonCount("InfanteMouro", 4), new GarrisonCount("ArqueiroMouro", 2) }));
            Assert.That(garrison.Total, Is.EqualTo(6));
        }

        [TestCase("Porto;0;3")]
        [TestCase("Porto;;3")]
        public void Read_ZeroOrEmptyCell_IsLeftOut(string row)
        {
            GarrisonRow garrison = GarrisonTableReader.Read(TestTables.Garrisons(row))[0];

            Assert.That(garrison.Counts, Is.EqualTo(new[] { new GarrisonCount("ArqueiroMouro", 3) }));
        }

        [Test]
        public void Read_SeveralRegions_KeepsTheOrderOfTheTable()
        {
            IReadOnlyList<GarrisonRow> garrisons = GarrisonTableReader.Read(TestTables.Garrisons("Viseu;1;0", "Porto;0;1"));

            Assert.That(garrisons.Count, Is.EqualTo(2));
            Assert.That(garrisons[0].Region, Is.EqualTo("Viseu"));
            Assert.That(garrisons[1].Region, Is.EqualTo("Porto"));
        }

        [Test]
        public void Read_NoSoldier_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => GarrisonTableReader.Read(TestTables.Garrisons("Porto;0;0")));
        }

        [Test]
        public void Read_NegativeCount_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => GarrisonTableReader.Read(TestTables.Garrisons("Porto;-1;3")));
        }

        [Test]
        public void Read_EmptyRegion_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => GarrisonTableReader.Read(TestTables.Garrisons(";1;1")));
        }

        [Test]
        public void Read_SameRegionTwice_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => GarrisonTableReader.Read(TestTables.Garrisons("Porto;1;0", "porto;0;1")));
        }

        [Test]
        public void Read_NoRegionColumn_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => GarrisonTableReader.Read(TestTables.Table("Garrisons.csv", "InfanteMouro", "4")));
        }

        [Test]
        public void Read_NoTroopColumn_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => GarrisonTableReader.Read(TestTables.Table("Garrisons.csv", "Region", "Porto")));
        }

        [Test]
        public void GarrisonCount_LessThanOne_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GarrisonCount("InfanteMouro", 0));
        }

        [Test]
        public void GarrisonRow_NoCount_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new GarrisonRow("Porto", Array.Empty<GarrisonCount>()));
        }
    }
}
