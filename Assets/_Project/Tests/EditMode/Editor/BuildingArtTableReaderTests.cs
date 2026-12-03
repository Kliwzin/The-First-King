using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheFirstKing.Editor.Art;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class BuildingArtTableReaderTests
    {
        private const string Header = "Asset;Level1;Level2;Level3;UnderConstruction";

        private static CsvTable Table(params string[] rows)
        {
            return TestTables.Table("BuildingArt.csv", Header, rows);
        }

        [Test]
        public void Read_NullTable_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => BuildingArtTableReader.Read(null));
        }

        [Test]
        public void Read_OnlyLevelOne_LeavesTheOtherLevelsEmpty()
        {
            // Arte, bloco 1: one official picture per building; levels 2 and 3 show it in the game.
            BuildingArtRow row = BuildingArtTableReader.Read(Table("Quartel;Village/quartel.png;;;"))[0];

            Assert.That(row.AssetName, Is.EqualTo("Quartel"));
            Assert.That(row.LevelSpritePaths, Is.EqualTo(new[] { "Assets/_Project/Art/Village/quartel.png", string.Empty, string.Empty }));
            Assert.That(row.UnderConstructionSpritePath, Is.Empty);
            Assert.That(row.HighestLevelWithSprite, Is.EqualTo(1));
        }

        [Test]
        public void Read_EveryLevelAndConstruction_ReadsThemAll()
        {
            BuildingArtRow row = BuildingArtTableReader.Read(Table("Mina;Village/mina_1.png;Village/mina_2.png;Village/mina_3.png;Village/obra.png"))[0];

            Assert.That(row.LevelSpritePaths[2], Is.EqualTo("Assets/_Project/Art/Village/mina_3.png"));
            Assert.That(row.UnderConstructionSpritePath, Is.EqualTo("Assets/_Project/Art/Village/obra.png"));
            Assert.That(row.HighestLevelWithSprite, Is.EqualTo(3));
            Assert.That(row.SpritePaths.Count(), Is.EqualTo(4));
        }

        [Test]
        public void Read_NoPictureAtAll_HasNothingToLoad()
        {
            BuildingArtRow row = BuildingArtTableReader.Read(Table("Pedreira"))[0];

            Assert.That(row.HighestLevelWithSprite, Is.EqualTo(0));
            Assert.That(row.SpritePaths, Is.Empty);
        }

        [Test]
        public void Read_LevelColumnsCountedInARowFromOne()
        {
            // A "Level3" without "Level2" is not a level column: only Level1 is read.
            CsvTable table = TestTables.Table("BuildingArt.csv", "Asset;Level1;Level3;UnderConstruction", "Fazenda;Village/fazenda.png;Village/x.png;");

            BuildingArtRow row = BuildingArtTableReader.Read(table)[0];

            Assert.That(row.LevelSpritePaths.Count, Is.EqualTo(1));
        }

        [Test]
        public void Read_SeveralRows_KeepsTableOrder()
        {
            IReadOnlyList<BuildingArtRow> rows = BuildingArtTableReader.Read(Table(
                "Quartel;Village/quartel.png;;;",
                "# comentário",
                "Fazenda;Village/fazenda.png;;;"));

            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows[1].AssetName, Is.EqualTo("Fazenda"));
        }

        [TestCase("Asset;Level1;Level2")]
        [TestCase("Asset;Level2;UnderConstruction")]
        [TestCase("Level1;UnderConstruction")]
        public void Read_MissingColumn_ThrowsFormat(string header)
        {
            Assert.Throws<FormatException>(() => BuildingArtTableReader.Read(TestTables.Table("BuildingArt.csv", header, "Quartel;a.png;b.png")));
        }

        [Test]
        public void Read_EmptyAsset_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => BuildingArtTableReader.Read(Table(";Village/a.png;;;")));
        }

        [Test]
        public void Read_RepeatedAsset_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => BuildingArtTableReader.Read(Table("Mina;Village/a.png;;;", "MINA;Village/b.png;;;")));
        }

        [Test]
        public void Read_WrongImagePath_ThrowsFormatNamingTheColumn()
        {
            FormatException exception = Assert.Throws<FormatException>(() => BuildingArtTableReader.Read(Table("Mina;Village/a.png;../b.png;;")));

            Assert.That(exception.Message, Does.Contain("Level2"));
        }

        [Test]
        public void LevelColumn_NamesTheLevel()
        {
            Assert.That(BuildingArtTableReader.LevelColumn(2), Is.EqualTo("Level2"));
        }
    }
}
