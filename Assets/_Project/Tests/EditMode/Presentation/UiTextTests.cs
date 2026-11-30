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
        public void BattleUnitLabel_NullName_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UiText.BattleUnitLabel(null));
        }
    }
}
