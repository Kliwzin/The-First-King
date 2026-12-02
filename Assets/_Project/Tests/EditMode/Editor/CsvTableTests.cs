using System;
using NUnit.Framework;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class CsvTableTests
    {
        [Test]
        public void Parse_NullName_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => CsvTable.Parse(null, "A"));
        }

        [Test]
        public void Parse_NullText_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => CsvTable.Parse("T.csv", null));
        }

        [Test]
        public void Parse_HeaderAndRows_ReadsColumnsAndCellsByName()
        {
            CsvTable table = CsvTable.Parse("T.csv", "Region;Wood\nPorto;5\nViseu;7");

            Assert.That(table.Name, Is.EqualTo("T.csv"));
            Assert.That(table.Columns, Is.EqualTo(new[] { "Region", "Wood" }));
            Assert.That(table.Rows.Count, Is.EqualTo(2));
            Assert.That(table.Rows[0].GetText("Region"), Is.EqualTo("Porto"));
            Assert.That(table.Rows[1].GetText("Wood"), Is.EqualTo("7"));
        }

        [Test]
        public void Parse_SpacesAroundCells_AreTrimmed()
        {
            CsvTable table = CsvTable.Parse("T.csv", " Region ; Wood \n Porto ;  5 ");

            Assert.That(table.Columns, Is.EqualTo(new[] { "Region", "Wood" }));
            Assert.That(table.Rows[0].GetText("Wood"), Is.EqualTo("5"));
        }

        [Test]
        public void Parse_CommentsEmptyLinesAndSeparatorOnlyLines_AreSkipped()
        {
            CsvTable table = CsvTable.Parse("T.csv", "# a comment\n\nRegion;Wood\n   \n# another;comment\n;;\nPorto;5");

            Assert.That(table.Columns, Is.EqualTo(new[] { "Region", "Wood" }));
            Assert.That(table.Rows.Count, Is.EqualTo(1));
        }

        [Test]
        public void Parse_ByteOrderMarkAndWindowsLineEnds_AreIgnored()
        {
            CsvTable table = CsvTable.Parse("T.csv", "﻿Region;Wood\r\nPorto;5\r\n");

            Assert.That(table.Columns, Is.EqualTo(new[] { "Region", "Wood" }));
            Assert.That(table.Rows[0].GetText("Wood"), Is.EqualTo("5"));
        }

        [Test]
        public void Parse_MissingCellsAtTheEnd_ReadAsEmpty()
        {
            CsvTable table = CsvTable.Parse("T.csv", "Region;Wood;Gold\nPorto");

            Assert.That(table.Rows[0].GetText("Gold"), Is.EqualTo(string.Empty));
        }

        [Test]
        public void Parse_EmptyCellsAtTheEndOfTheHeaderAndRows_AreDropped()
        {
            CsvTable table = CsvTable.Parse("T.csv", "Region;Wood;;\nPorto;5;;;;");

            Assert.That(table.Columns, Is.EqualTo(new[] { "Region", "Wood" }));
            Assert.That(table.Rows[0].GetText("Wood"), Is.EqualTo("5"));
        }

        [Test]
        public void Parse_RowLines_CountCommentsAndEmptyLines()
        {
            CsvTable table = CsvTable.Parse("T.csv", "# comment\nRegion\n\nPorto");

            Assert.That(table.Rows[0].Line, Is.EqualTo(4));
        }

        [Test]
        public void Parse_MoreCellsThanColumns_ThrowsFormatWithTableAndLine()
        {
            var exception = Assert.Throws<FormatException>(() => CsvTable.Parse("T.csv", "Region;Wood\nPorto;5;9"));

            Assert.That(exception.Message, Does.StartWith("T.csv, line 2:"));
        }

        [Test]
        public void Parse_NoHeader_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => CsvTable.Parse("T.csv", "# only a comment\n\n"));
        }

        [Test]
        public void Parse_RepeatedColumn_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => CsvTable.Parse("T.csv", "Region;Wood;Wood"));
        }

        [Test]
        public void Parse_EmptyColumnName_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => CsvTable.Parse("T.csv", "Region;;Wood"));
        }

        [Test]
        public void Parse_Quote_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => CsvTable.Parse("T.csv", "Region;Wood\n\"Porto\";5"));
        }

        [Test]
        public void HasColumn_ExactName_IsTrueOtherwiseFalse()
        {
            CsvTable table = CsvTable.Parse("T.csv", "Region;Wood");

            Assert.That(table.HasColumn("Wood"), Is.True);
            Assert.That(table.HasColumn("wood"), Is.False);
            Assert.That(table.HasColumn(null), Is.False);
        }

        [Test]
        public void RequireColumns_AllPresent_DoesNotThrow()
        {
            CsvTable table = CsvTable.Parse("T.csv", "Region;Wood");

            Assert.DoesNotThrow(() => table.RequireColumns(new[] { "Wood", "Region" }));
        }

        [Test]
        public void RequireColumns_Missing_ThrowsFormatNamingEveryMissingColumn()
        {
            CsvTable table = CsvTable.Parse("T.csv", "Region;Wood");

            var exception = Assert.Throws<FormatException>(() => table.RequireColumns(new[] { "Stone", "Wood", "Gold" }));

            Assert.That(exception.Message, Does.Contain("Stone, Gold"));
        }
    }
}
