using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class RewardTableReaderTests
    {
        [Test]
        public void Read_NullTable_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => RewardTableReader.Read(null));
        }

        [Test]
        public void Read_Doc03Bragança_ReadsTheDailyIncome()
        {
            RewardRow reward = RewardTableReader.Read(TestTables.Rewards("Bragança;10;;;;"))[0];

            Assert.That(reward.Region, Is.EqualTo("Bragança"));
            Assert.That(reward.DailyIncome, Is.EqualTo(new[] { new ResourceAmount(ResourceType.Wood, 10) }));
            Assert.That(reward.UnlockedUnits, Is.Empty);
        }

        [Test]
        public void Read_Doc03Viseu_ReadsTheUnlockedTroop()
        {
            RewardRow reward = RewardTableReader.Read(TestTables.Rewards("Viseu;;;;;Machadeiro"))[0];

            Assert.That(reward.DailyIncome, Is.Empty);
            Assert.That(reward.UnlockedUnits, Is.EqualTo(new[] { "Machadeiro" }));
        }

        [Test]
        public void Read_IncomesAndTroops_KeepsResourceOrderAndCellOrder()
        {
            RewardRow reward = RewardTableReader.Read(TestTables.Rewards("Porto;0;3;;5; Besteiro + Machadeiro "))[0];

            Assert.That(reward.DailyIncome, Is.EqualTo(new[] { new ResourceAmount(ResourceType.Stone, 3), new ResourceAmount(ResourceType.Gold, 5) }));
            Assert.That(reward.UnlockedUnits, Is.EqualTo(new[] { "Besteiro", "Machadeiro" }));
        }

        [Test]
        public void Read_EmptyRow_GivesNothing()
        {
            // Beja (GDD §5): the final battle gives nothing.
            IReadOnlyList<RewardRow> rewards = RewardTableReader.Read(TestTables.Rewards("Beja"));

            Assert.That(rewards[0].DailyIncome, Is.Empty);
            Assert.That(rewards[0].UnlockedUnits, Is.Empty);
        }

        [Test]
        public void Read_NegativeIncome_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => RewardTableReader.Read(TestTables.Rewards("Porto;;;;-5;")));
        }

        [TestCase("Viseu;;;;;Machadeiro+")]
        [TestCase("Viseu;;;;;+Machadeiro")]
        public void Read_EmptyTroopName_ThrowsFormat(string row)
        {
            Assert.Throws<FormatException>(() => RewardTableReader.Read(TestTables.Rewards(row)));
        }

        [Test]
        public void Read_SameTroopTwice_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => RewardTableReader.Read(TestTables.Rewards("Viseu;;;;;Machadeiro+Machadeiro")));
        }

        [Test]
        public void Read_SameRegionTwice_ThrowsFormat()
        {
            Assert.Throws<FormatException>(() => RewardTableReader.Read(TestTables.Rewards("Porto;;;;5;", "Porto;;;;1;")));
        }

        [Test]
        public void Read_MissingResourceColumn_ThrowsFormat()
        {
            CsvTable table = TestTables.Table("Rewards.csv", "Region;Wood;Stone;Food;UnlockedUnits", "Porto;;;;");

            Assert.Throws<FormatException>(() => RewardTableReader.Read(table));
        }
    }
}
