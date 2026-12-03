using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Texts of the polish: the speed of the battle and the strength of the day in the region panel.
    /// </summary>
    public sealed class UiTextPolishTests
    {
        [TestCase(1, "1x")]
        [TestCase(2, "2x")]
        public void BattleSpeed_Multiplier_ShowsIt(int multiplier, string expected)
        {
            Assert.That(UiText.BattleSpeed(multiplier), Is.EqualTo(expected));
        }

        [Test]
        public void Garrison_Stronger_ShowsTheBonusBeforeTheTroops()
        {
            string text = UiText.Garrison(new[] { "Infante ×4", "Arqueiro ×2" }, 120);

            Assert.That(text, Is.EqualTo("Guarnição (+20%): Infante ×4, Arqueiro ×2"));
        }

        [Test]
        public void Garrison_BaseStrength_IsTheUsualText()
        {
            string[] counts = { "Infante ×2", "Arqueiro ×1" };

            Assert.That(UiText.Garrison(counts, 100), Is.EqualTo(UiText.Garrison(counts)));
            Assert.That(UiText.Garrison(counts, 100), Is.EqualTo("Guarnição: Infante ×2, Arqueiro ×1"));
        }

        [Test]
        public void Garrison_StrongerButEmpty_SaysNobody()
        {
            Assert.That(UiText.Garrison(Array.Empty<string>(), 150), Is.EqualTo(UiText.EmptyGarrison));
        }

        [Test]
        public void Garrison_NullCounts_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UiText.Garrison(null, 120));
        }
    }
}
