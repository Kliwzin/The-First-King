using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class UiTextTests
    {
        [TestCase("Espadachim", "Esp")]
        [TestCase("Infante", "Inf")]
        [TestCase("Arq", "Arq")]
        [TestCase("Ab", "Ab")]
        public void BattleUnitLabel_Name_KeepsFirstThreeLetters(string unitName, string expected)
        {
            Assert.That(UiText.BattleUnitLabel(unitName), Is.EqualTo(expected));
        }

        [TestCase(BattleOutcome.AttackerVictory, "Vitória!")]
        [TestCase(BattleOutcome.DefenderVictory, "Derrota!")]
        public void BattleResult_EndedBattle_SaysWhoWon(BattleOutcome outcome, string expected)
        {
            Assert.That(UiText.BattleResult(outcome), Is.EqualTo(expected));
        }

        [Test]
        public void BattleResult_BattleInProgress_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => UiText.BattleResult(BattleOutcome.InProgress));
        }

        [Test]
        public void RegionTitles_Name_FollowTheGddWording()
        {
            Assert.That(UiText.AttackRegionTitle("Porto"), Is.EqualTo("Tentar conquistar Porto?"));
            Assert.That(UiText.OwnedRegionTitle("Porto"), Is.EqualTo("Porto (sua)"));
            Assert.That(UiText.LockedRegionTitle("Beja"), Is.EqualTo("Beja (bloqueada)"));
        }

        [Test]
        public void RegionReward_Text_IsLabelled()
        {
            Assert.That(UiText.RegionReward("+5 Ouro/dia"), Is.EqualTo("Recompensa: +5 Ouro/dia"));
        }

        [TestCase("")]
        [TestCase(null)]
        public void RegionReward_NoText_SaysNone(string rewardText)
        {
            Assert.That(UiText.RegionReward(rewardText), Is.EqualTo(UiText.NoRegionReward));
        }

        [Test]
        public void Garrison_Counts_ListsThem()
        {
            Assert.That(UiText.Garrison(new[] { "Infante ×2", "Arqueiro ×1" }), Is.EqualTo("Guarnição: Infante ×2, Arqueiro ×1"));
        }

        [Test]
        public void Garrison_NoCounts_SaysNobody()
        {
            Assert.That(UiText.Garrison(Array.Empty<string>()), Is.EqualTo(UiText.EmptyGarrison));
        }

        [Test]
        public void ResultLines_Name_SayWhatHappened()
        {
            Assert.That(UiText.RegionConquered("Porto"), Is.EqualTo("Porto agora é sua!"));
            Assert.That(UiText.RegionHeld("Porto"), Is.EqualTo("Porto resistiu ao ataque."));
        }

        [Test]
        public void SurvivorsAndLosses_Counts_ListThem()
        {
            Assert.That(UiText.Survivors(new[] { "Espadachim ×3" }), Is.EqualTo("Voltaram à reserva: Espadachim ×3"));
            Assert.That(UiText.Losses(new[] { "Arqueiro ×1", "Lanceiro ×2" }), Is.EqualTo("Perdas: Arqueiro ×1, Lanceiro ×2"));
        }

        [Test]
        public void SurvivorsAndLosses_NoCounts_SayNone()
        {
            Assert.That(UiText.Survivors(Array.Empty<string>()), Is.EqualTo(UiText.NoSurvivors));
            Assert.That(UiText.Losses(Array.Empty<string>()), Is.EqualTo(UiText.NoLosses));
        }

        [Test]
        public void BattleUnitLabel_NullName_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UiText.BattleUnitLabel(null));
        }
    }
}
