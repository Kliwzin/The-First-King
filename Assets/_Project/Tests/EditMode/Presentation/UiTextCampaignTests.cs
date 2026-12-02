using System;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Game;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Texts of the campaign rules: region rewards, enemy growth and end of the game.
    /// </summary>
    public sealed class UiTextCampaignTests
    {
        [TestCase(ResourceType.Wood, 10, "+10 Madeira/dia")]
        [TestCase(ResourceType.Gold, 5, "+5 Ouro/dia")]
        public void DailyIncomeReward_Income_ShowsAmountPerDay(ResourceType type, int amount, string expected)
        {
            Assert.That(UiText.DailyIncomeReward(type, amount), Is.EqualTo(expected));
        }

        [Test]
        public void UnitUnlockReward_Troop_ShowsWhatIsUnlocked()
        {
            Assert.That(UiText.UnitUnlockReward("Machadeiro"), Is.EqualTo("Libera Machadeiro"));
        }

        [Test]
        public void RewardList_TwoRewards_SeparatedByComma()
        {
            Assert.That(UiText.RewardList(new[] { "+5 Ouro/dia", "Libera Cavaleiro" }), Is.EqualTo("+5 Ouro/dia, Libera Cavaleiro"));
        }

        [Test]
        public void RewardList_NoReward_IsEmptySoThePanelSaysNone()
        {
            string text = UiText.RewardList(Array.Empty<string>());

            Assert.That(text, Is.Empty);
            Assert.That(UiText.RegionReward(text), Is.EqualTo(UiText.NoRegionReward));
        }

        [Test]
        public void RewardList_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UiText.RewardList(null));
        }

        [TestCase(100, 10, "Mouros · mais fortes em 10 dias")]
        [TestCase(110, 7, "Mouros +10% · mais fortes em 7 dias")]
        [TestCase(140, 1, "Mouros +40% · mais fortes amanhã")]
        public void EnemyGrowthCountdown_StrengthAndDays_ShowsBoth(int strengthPercent, int daysLeft, string expected)
        {
            Assert.That(UiText.EnemyGrowthCountdown(strengthPercent, daysLeft), Is.EqualTo(expected));
        }

        [TestCase(150, "Mouros +50% (força máxima)")]
        [TestCase(100, "Mouros")]
        public void EnemyGrowthFinal_Strength_ShowsTheFinalStrength(int strengthPercent, string expected)
        {
            Assert.That(UiText.EnemyGrowthFinal(strengthPercent), Is.EqualTo(expected));
        }

        [TestCase(GameOutcome.Victory, "Portugal é seu!")]
        [TestCase(GameOutcome.Defeat, "Derrota")]
        public void GameOverTitle_Outcome_IsTheTitle(GameOutcome outcome, string expected)
        {
            Assert.That(UiText.GameOverTitle(outcome), Is.EqualTo(expected));
        }

        [Test]
        public void GameOverTitle_InProgress_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => UiText.GameOverTitle(GameOutcome.InProgress));
        }

        [Test]
        public void GameOverVictoryDetails_RegionsAndDays_StartsWithTheSummary()
        {
            Assert.That(UiText.GameOverVictoryDetails(11, 37), Does.StartWith("Você conquistou as 11 regiões em 37 dias."));
        }

        [Test]
        public void GameOverDefeatDetails_RegionsAndDays_StartsWithTheSummary()
        {
            Assert.That(UiText.GameOverDefeatDetails(7, 11, 60), Does.StartWith("Os 60 dias acabaram com 7 de 11 regiões conquistadas."));
        }
    }
}
