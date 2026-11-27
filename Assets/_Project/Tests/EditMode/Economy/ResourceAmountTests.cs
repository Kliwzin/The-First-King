using System;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Economy
{
    public sealed class ResourceAmountTests
    {
        [Test]
        public void Constructor_NegativeAmount_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ResourceAmount(ResourceType.Wood, -1));
        }

        [Test]
        public void Constructor_ValidArguments_StoresTypeAndAmount()
        {
            var amount = new ResourceAmount(ResourceType.Stone, 40);

            Assert.That(amount.Type, Is.EqualTo(ResourceType.Stone));
            Assert.That(amount.Amount, Is.EqualTo(40));
        }

        [Test]
        public void Equals_SameTypeAndAmount_ReturnsTrue()
        {
            var first = new ResourceAmount(ResourceType.Gold, 10);
            var second = new ResourceAmount(ResourceType.Gold, 10);

            Assert.That(first.Equals(second), Is.True);
            Assert.That(first == second, Is.True);
        }

        [Test]
        public void Equals_DifferentType_ReturnsFalse()
        {
            var gold = new ResourceAmount(ResourceType.Gold, 10);
            var food = new ResourceAmount(ResourceType.Food, 10);

            Assert.That(gold.Equals(food), Is.False);
            Assert.That(gold != food, Is.True);
        }
    }
}
