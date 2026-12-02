using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class UnitTableReaderTests
    {
        [Test]
        public void Read_NullTable_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UnitTableReader.Read(null));
        }

        [Test]
        public void Read_Doc03Cavaleiro_ReadsEveryStat()
        {
            UnitRow unit = UnitTableReader.Read(TestTables.Units(TestTables.CavaleiroRow))[0];

            Assert.That(unit.AssetName, Is.EqualTo("Cavaleiro"));
            Assert.That(unit.Folder, Is.EqualTo(string.Empty));
            Assert.That(unit.DisplayName, Is.EqualTo("Cavaleiro"));
            Assert.That(unit.Class, Is.EqualTo(UnitClass.Cavalry));
            Assert.That(unit.MaxHealth, Is.EqualTo(150));
            Assert.That(unit.Damage, Is.EqualTo(16));
            Assert.That(unit.AttackRange, Is.EqualTo(1));
            Assert.That(unit.MinAttackRange, Is.EqualTo(1));
            Assert.That(unit.AreaRadius, Is.EqualTo(0));
            Assert.That(unit.IsStationary, Is.False);
            Assert.That(unit.MoveTicks, Is.EqualTo(1));
            Assert.That(unit.AttackTicks, Is.EqualTo(2));
            Assert.That(unit.ChargeDamagePercent, Is.EqualTo(200));
            Assert.That(unit.TrainingCost.Amounts, Is.EqualTo(new[] { new ResourceAmount(ResourceType.Food, 40), new ResourceAmount(ResourceType.Gold, 40) }));
            Assert.That(unit.DamageModifiers, Is.EqualTo(new[] { new DamageModifier(UnitClass.Ranged, 150) }));
        }

        [Test]
        public void Read_Doc03Manganela_ReadsTheSpecialStats()
        {
            UnitRow unit = UnitTableReader.Read(TestTables.Units(TestTables.ManganelaRow))[0];

            Assert.That(unit.MinAttackRange, Is.EqualTo(2));
            Assert.That(unit.AreaRadius, Is.EqualTo(1));
            Assert.That(unit.IsStationary, Is.True);
            Assert.That(unit.TrainingCost.Get(ResourceType.Wood), Is.EqualTo(20));
        }

        [Test]
        public void Read_EmptyCostsAndCounters_AreNone()
        {
            UnitRow unit = UnitTableReader.Read(TestTables.Units(TestTables.InfanteMouroRow))[0];

            Assert.That(unit.Folder, Is.EqualTo("Mouros"));
            Assert.That(unit.TrainingCost.Amounts, Is.Empty);
            Assert.That(unit.DamageModifiers, Is.Empty);
        }

        [Test]
        public void Read_SeveralTroops_KeepsTheOrderOfTheTable()
        {
            IReadOnlyList<UnitRow> units = UnitTableReader.Read(TestTables.Units(TestTables.ManganelaRow, TestTables.CavaleiroRow));

            Assert.That(units.Count, Is.EqualTo(2));
            Assert.That(units[0].AssetName, Is.EqualTo("Manganela"));
            Assert.That(units[1].AssetName, Is.EqualTo("Cavaleiro"));
        }

        [Test]
        public void Read_UnitRow_IsNamedByItsAsset()
        {
            UnitRow unit = UnitTableReader.Read(TestTables.Units(TestTables.InfanteMouroRow))[0];

            Assert.That(unit.ToString(), Is.EqualTo("InfanteMouro"));
        }

        [Test]
        public void Read_MissingCounterColumn_ThrowsFormatNamingIt()
        {
            string header = TestTables.UnitsHeader.Replace(";VsSiege", string.Empty);

            var exception = Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Table("Units.csv", header, TestTables.CavaleiroRow)));

            Assert.That(exception.Message, Does.Contain("VsSiege"));
        }

        [Test]
        public void Read_NoTroop_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units()));
        }

        [Test]
        public void Read_SameAssetTwiceInAnyCase_ThrowsFormat()
        {
            string again = TestTables.CavaleiroRow.Replace("Cavaleiro;;", "CAVALEIRO;;");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(TestTables.CavaleiroRow, again)));
        }

        [TestCase("Mouros/Lanceiro")]
        [TestCase("Mouros\\Lanceiro")]
        public void Read_AssetNameWithASlash_ThrowsFormat(string assetName)
        {
            string row = TestTables.InfanteMouroRow.Replace("InfanteMouro;", assetName + ";");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));
        }

        [Test]
        public void Read_EmptyDisplayName_ThrowsFormat()
        {
            string row = TestTables.InfanteMouroRow.Replace(";Infante;", ";;");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));
        }

        [Test]
        public void Read_UnknownClass_ThrowsFormat()
        {
            string row = TestTables.InfanteMouroRow.Replace("LightInfantry", "Infantaria");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));
        }

        [Test]
        public void Read_NegativeCost_ThrowsFormat()
        {
            string row = TestTables.CavaleiroRow.Replace(";40;40;", ";-40;40;");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));
        }

        [Test]
        public void Read_NegativeCounter_ThrowsFormat()
        {
            string row = TestTables.CavaleiroRow.Replace(";;150;;", ";;-150;;");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));
        }

        [Test]
        public void Read_ZeroCounter_IsNone()
        {
            string row = TestTables.CavaleiroRow.Replace(";;150;;", ";;0;;");

            Assert.That(UnitTableReader.Read(TestTables.Units(row))[0].DamageModifiers, Is.Empty);
        }

        [Test]
        public void Read_MinimumRangeAboveRange_ThrowsFormatWithTheLine()
        {
            // Manganela with range 1: the battle refuses it (it could never hit anyone).
            string row = TestTables.ManganelaRow.Replace(";50;25;6;2;", ";50;25;1;2;");

            var exception = Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));

            Assert.That(exception.Message, Does.StartWith("Units.csv, line 2:"));
        }

        [Test]
        public void Read_AreaAndCharge_ThrowsFormat()
        {
            // Manganela with a charge: no attack does both.
            string row = TestTables.ManganelaRow.Replace(";1;1;1;5;100;", ";1;1;1;5;200;");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));
        }

        [Test]
        public void Read_ZeroHealth_ThrowsFormat()
        {
            string row = TestTables.InfanteMouroRow.Replace(";80;9;", ";0;9;");

            Assert.Throws<FormatException>(() => UnitTableReader.Read(TestTables.Units(row)));
        }

        [Test]
        public void ColumnNames_FollowTheEnums()
        {
            Assert.That(UnitTableReader.CounterColumn(UnitClass.HeavyInfantry), Is.EqualTo("VsHeavyInfantry"));
            Assert.That(UnitTableReader.CostColumn(ResourceType.Gold), Is.EqualTo("Gold"));
        }
    }
}
