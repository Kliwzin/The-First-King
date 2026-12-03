using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Editor.Art;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class UnitArtTableReaderTests
    {
        private const string Header = "Asset;Sprite;FacesLeft";

        private static CsvTable Table(params string[] rows)
        {
            return TestTables.Table("UnitArt.csv", Header, rows);
        }

        [Test]
        public void Read_NullTable_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UnitArtTableReader.Read(null));
        }

        [Test]
        public void Read_PlayerTroop_ReadsAssetSpriteAndFacing()
        {
            UnitArtRow row = UnitArtTableReader.Read(Table("Espadachim;Units/Player/portugues_soldado.png;0"))[0];

            Assert.That(row.AssetName, Is.EqualTo("Espadachim"));
            Assert.That(row.FramePaths, Is.EqualTo(new[] { "Assets/_Project/Art/Units/Player/portugues_soldado.png" }));
            Assert.That(row.HasSprite, Is.True);
            Assert.That(row.FacesLeft, Is.False);
        }

        [Test]
        public void Read_MoorDrawnLookingLeft_ReadsFacesLeft()
        {
            UnitArtRow row = UnitArtTableReader.Read(Table("InfanteMouro;Units/Enemy/mouro_soldado.png;1"))[0];

            Assert.That(row.FacesLeft, Is.True);
        }

        [Test]
        public void Read_EmptyFacesLeft_LooksRight()
        {
            UnitArtRow row = UnitArtTableReader.Read(Table("Lanceiro;Units/Player/portugues_lanceiro.png"))[0];

            Assert.That(row.FacesLeft, Is.False);
        }

        [Test]
        public void Read_EmptySprite_MeansNoSprite()
        {
            // A troop whose art was taken out goes back to the placeholder.
            UnitArtRow row = UnitArtTableReader.Read(Table("Templario;;0"))[0];

            Assert.That(row.HasSprite, Is.False);
            Assert.That(row.FramePaths, Is.Empty);
        }

        [Test]
        public void Read_SeveralRows_KeepsTableOrder()
        {
            IReadOnlyList<UnitArtRow> rows = UnitArtTableReader.Read(Table(
                "Manganela;Units/Player/portugues_catapulta.png;1",
                "# a comment line",
                "Arqueiro;Units/Player/portugues_flecheiro.png;0"));

            Assert.That(rows.Count, Is.EqualTo(2));
            Assert.That(rows[0].AssetName, Is.EqualTo("Manganela"));
            Assert.That(rows[1].AssetName, Is.EqualTo("Arqueiro"));
        }

        [Test]
        public void Read_MissingColumn_ThrowsFormat()
        {
            CsvTable table = TestTables.Table("UnitArt.csv", "Asset;Sprite", "Espadachim;Units/Player/a.png");

            Assert.Throws<FormatException>(() => UnitArtTableReader.Read(table));
        }

        [Test]
        public void Read_EmptyAsset_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => UnitArtTableReader.Read(Table(";Units/Player/a.png;0")));
        }

        [Test]
        public void Read_RepeatedAssetInOtherCase_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => UnitArtTableReader.Read(Table(
                "Espadachim;Units/Player/a.png;0",
                "espadachim;Units/Player/b.png;0")));
        }

        [Test]
        public void Read_WrongImagePath_ThrowsFormatNamingLineAndColumn()
        {
            FormatException exception = Assert.Throws<FormatException>(() => UnitArtTableReader.Read(Table("Espadachim;Units/Player/a.jpg;0")));

            Assert.That(exception.Message, Does.Contain("line 2"));
            Assert.That(exception.Message, Does.Contain("Sprite"));
        }

        [Test]
        public void Read_TwoFramesJoinedWithPlus_ReadsTheLoopInOrder()
        {
            UnitArtRow row = UnitArtTableReader.Read(Table(
                "Espadachim;Units/Player/portugues_soldado.png+Units/Player/portugues_soldado_2.png;0"))[0];

            Assert.That(row.FramePaths, Is.EqualTo(new[]
            {
                "Assets/_Project/Art/Units/Player/portugues_soldado.png",
                "Assets/_Project/Art/Units/Player/portugues_soldado_2.png"
            }));
            Assert.That(row.HasSprite, Is.True);
        }

        [Test]
        public void Read_SpacesAroundPlus_AreIgnored()
        {
            UnitArtRow row = UnitArtTableReader.Read(Table("Espadachim;Units/a.png + Units/b.png;0"))[0];

            Assert.That(row.FramePaths, Is.EqualTo(new[] { "Assets/_Project/Art/Units/a.png", "Assets/_Project/Art/Units/b.png" }));
        }

        [TestCase("Units/a.png++Units/b.png")]
        [TestCase("Units/a.png+")]
        [TestCase("+Units/a.png")]
        public void Read_EmptyFrame_ThrowsFormatNamingTheColumn(string cell)
        {
            FormatException exception = Assert.Throws<FormatException>(() => UnitArtTableReader.Read(Table($"Espadachim;{cell};0")));

            Assert.That(exception.Message, Does.Contain("Sprite"));
        }

        [Test]
        public void Read_WrongPathInSecondFrame_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => UnitArtTableReader.Read(Table("Espadachim;Units/a.png+Units/b.jpg;0")));
        }

        [TestCase("2")]
        [TestCase("sim")]
        public void Read_FacesLeftNotZeroOrOne_ThrowsFormat(string cell)
        {
            Assert.Throws<FormatException>(() => UnitArtTableReader.Read(Table($"Espadachim;Units/Player/a.png;{cell}")));
        }
    }
}
