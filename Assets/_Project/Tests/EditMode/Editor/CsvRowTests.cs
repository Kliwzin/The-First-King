using System;
using NUnit.Framework;
using TheFirstKing.Domain.Units;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class CsvRowTests
    {
        private static CsvRow Row(string header, string cells)
        {
            return CsvTable.Parse("T.csv", header + "\n" + cells).Rows[0];
        }

        [Test]
        public void GetText_UnknownColumn_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => Row("A", "1").GetText("B"));
        }

        [Test]
        public void GetText_NullColumn_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => Row("A", "1").GetText(null));
        }

        [TestCase("12", 12)]
        [TestCase("-3", -3)]
        [TestCase("0", 0)]
        public void GetInt_WholeNumber_ReturnsIt(string cell, int expected)
        {
            Assert.That(Row("A", cell).GetInt("A"), Is.EqualTo(expected));
        }

        [Test]
        public void GetInt_EmptyCell_ThrowsFormatWithTableLineAndColumn()
        {
            var exception = Assert.Throws<FormatException>(() => Row("A;B", "1;").GetInt("B"));

            Assert.That(exception.Message, Does.StartWith("T.csv, line 2, column B:"));
        }

        [TestCase("abc")]
        [TestCase("1,5")]
        [TestCase("1.5")]
        public void GetInt_NotAWholeNumber_ThrowsFormat(string cell)
        {
            Assert.Throws<FormatException>(() => Row("A", cell).GetInt("A"));
        }

        [Test]
        public void GetIntOrDefault_EmptyCell_ReturnsTheDefault()
        {
            Assert.That(Row("A;B", "1").GetIntOrDefault("B", 7), Is.EqualTo(7));
        }

        [Test]
        public void GetIntOrDefault_Number_ReturnsIt()
        {
            Assert.That(Row("A", "4").GetIntOrDefault("A", 7), Is.EqualTo(4));
        }

        [Test]
        public void GetIntOrDefault_NotANumber_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => Row("A", "x").GetIntOrDefault("A", 0));
        }

        [TestCase("0", false)]
        [TestCase("1", true)]
        public void GetFlag_ZeroOrOne_ReturnsIt(string cell, bool expected)
        {
            Assert.That(Row("A", cell).GetFlag("A"), Is.EqualTo(expected));
        }

        [TestCase("2")]
        [TestCase("true")]
        public void GetFlag_AnythingElse_ThrowsFormat(string cell)
        {
            Assert.Throws<FormatException>(() => Row("A", cell).GetFlag("A"));
        }

        [Test]
        public void GetEnum_InspectorName_ReturnsTheValue()
        {
            Assert.That(Row("A", "Cavalry").GetEnum<UnitClass>("A"), Is.EqualTo(UnitClass.Cavalry));
        }

        [TestCase("3")]
        [TestCase("cavalry")]
        [TestCase("Cavalaria")]
        [TestCase("")]
        public void GetEnum_NumberWrongCaseOrUnknownName_ThrowsFormatListingTheNames(string cell)
        {
            var exception = Assert.Throws<FormatException>(() => Row("A;B", cell + ";x").GetEnum<UnitClass>("A"));

            Assert.That(exception.Message, Does.Contain("LightInfantry, HeavyInfantry, Ranged, Cavalry, Siege"));
        }

        [Test]
        public void Error_ForTheRow_NamesTableAndLine()
        {
            Assert.That(Row("A", "1").Error("oops").Message, Is.EqualTo("T.csv, line 2: oops"));
        }
    }
}
