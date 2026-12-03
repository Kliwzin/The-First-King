using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Editor.Art;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class RegionArtTableReaderTests
    {
        private const string Header = "Region;MapX;MapY";

        private static CsvTable Table(params string[] rows)
        {
            return TestTables.Table("RegionArt.csv", Header, rows);
        }

        [Test]
        public void Read_NullTable_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => RegionArtTableReader.Read(null));
        }

        [Test]
        public void Read_Region_ReadsNameAndPixel()
        {
            RegionArtRow row = RegionArtTableReader.Read(Table("Guimarães;66;39"))[0];

            Assert.That(row.RegionName, Is.EqualTo("Guimarães"));
            Assert.That(row.MapX, Is.EqualTo(66));
            Assert.That(row.MapY, Is.EqualTo(39));
        }

        [Test]
        public void Read_TopLeftPixel_IsAccepted()
        {
            RegionArtRow row = RegionArtTableReader.Read(Table("Porto;0;0"))[0];

            Assert.That(row.MapX, Is.EqualTo(0));
            Assert.That(row.MapY, Is.EqualTo(0));
        }

        [Test]
        public void Read_SeveralRowsWithComments_KeepsTableOrder()
        {
            IReadOnlyList<RegionArtRow> rows = RegionArtTableReader.Read(Table("Beja;79;162", "# a comment", "Porto;58;49"));

            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows[0].RegionName, Is.EqualTo("Beja"));
            Assert.That(rows[1].RegionName, Is.EqualTo("Porto"));
        }

        [Test]
        public void Read_MissingColumn_ThrowsFormat()
        {
            CsvTable table = TestTables.Table("RegionArt.csv", "Region;MapX", "Porto;58");

            Assert.Throws<FormatException>(() => RegionArtTableReader.Read(table));
        }

        [Test]
        public void Read_EmptyRegion_ThrowsFormatNamingTheColumn()
        {
            var exception = Assert.Throws<FormatException>(() => RegionArtTableReader.Read(Table(";58;49")));

            Assert.That(exception.Message, Does.Contain("Region"));
        }

        [Test]
        public void Read_RepeatedRegionInAnyCase_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => RegionArtTableReader.Read(Table("Porto;58;49", "porto;10;10")));
        }

        [TestCase("Porto;;49")]
        [TestCase("Porto;58;")]
        [TestCase("Porto;a;49")]
        [TestCase("Porto;58;4.5")]
        public void Read_PixelNotAWholeNumber_ThrowsFormat(string row)
        {
            Assert.Throws<FormatException>(() => RegionArtTableReader.Read(Table(row)));
        }

        [TestCase("Porto;-1;49", "MapX")]
        [TestCase("Porto;58;-3", "MapY")]
        public void Read_NegativePixel_ThrowsFormatNamingTheColumn(string row, string column)
        {
            var exception = Assert.Throws<FormatException>(() => RegionArtTableReader.Read(Table(row)));

            Assert.That(exception.Message, Does.Contain(column));
        }
    }
}
