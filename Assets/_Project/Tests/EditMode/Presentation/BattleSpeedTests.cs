using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BattleSpeedTests
    {
        [Test]
        public void Constructor_NullSpeeds_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleSpeed(null));
        }

        [Test]
        public void Constructor_NoSpeed_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new BattleSpeed(Array.Empty<int>()));
        }

        [TestCase(0)]
        [TestCase(-2)]
        public void Constructor_SpeedBelowNormal_ThrowsArgument(int multiplier)
        {
            Assert.Throws<ArgumentException>(() => new BattleSpeed(new[] { 1, multiplier }));
        }

        [Test]
        public void Constructor_Speeds_StartsAtTheFirstOne()
        {
            var speed = new BattleSpeed(new[] { 1, 2 });

            Assert.That(speed.Multiplier, Is.EqualTo(1));
            Assert.That(speed.Multipliers, Is.EqualTo(new[] { 1, 2 }));
        }

        [Test]
        public void Constructor_ListChangedLater_KeepsItsOwnCopy()
        {
            var multipliers = new[] { 1, 2 };
            var speed = new BattleSpeed(multipliers);

            multipliers[0] = 3;

            Assert.That(speed.Multiplier, Is.EqualTo(1));
        }

        [Test]
        public void Next_TwoSpeeds_GoesToTheSecondAndBackToTheFirst()
        {
            var speed = new BattleSpeed(new[] { 1, 2 });

            speed.Next();
            int second = speed.Multiplier;
            speed.Next();

            Assert.That(second, Is.EqualTo(2));
            Assert.That(speed.Multiplier, Is.EqualTo(1));
        }

        [Test]
        public void CanChange_SingleSpeed_IsFalse()
        {
            var speed = new BattleSpeed(new[] { 1 });

            speed.Next();

            Assert.That(speed.CanChange, Is.False);
            Assert.That(speed.Multiplier, Is.EqualTo(1));
        }

        [Test]
        public void CanChange_TwoSpeeds_IsTrue()
        {
            Assert.That(new BattleSpeed(new[] { 1, 2 }).CanChange, Is.True);
        }
    }
}
