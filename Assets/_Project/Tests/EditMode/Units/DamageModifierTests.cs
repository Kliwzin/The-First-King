using System;
using NUnit.Framework;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Tests.EditMode.Units
{
    public sealed class DamageModifierTests
    {
        [Test]
        public void Constructor_ValidPercent_KeepsClassAndPercent()
        {
            var modifier = new DamageModifier(UnitClass.Cavalry, 200);

            Assert.That(modifier.TargetClass, Is.EqualTo(UnitClass.Cavalry));
            Assert.That(modifier.Percent, Is.EqualTo(200));
        }

        [TestCase(0)]
        [TestCase(-50)]
        public void Constructor_PercentBelowOne_ThrowsArgumentOutOfRange(int percent)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DamageModifier(UnitClass.Cavalry, percent));
        }

        [Test]
        public void Equals_SameClassAndPercent_AreEqual()
        {
            var first = new DamageModifier(UnitClass.Ranged, 150);
            var second = new DamageModifier(UnitClass.Ranged, 150);

            Assert.That(first == second, Is.True);
            Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
        }

        [Test]
        public void Equals_DifferentClassOrPercent_AreNotEqual()
        {
            var modifier = new DamageModifier(UnitClass.Ranged, 150);

            Assert.That(modifier != new DamageModifier(UnitClass.Cavalry, 150), Is.True);
            Assert.That(modifier != new DamageModifier(UnitClass.Ranged, 200), Is.True);
        }
    }
}
