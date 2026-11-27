using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Economy
{
    public sealed class ResourceCostTests
    {
        [Test]
        public void Constructor_NullAmounts_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ResourceCost((IEnumerable<ResourceAmount>)null));
        }

        [Test]
        public void Constructor_DuplicatedType_SumsIntoSingleAmount()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Wood, 30),
                new ResourceAmount(ResourceType.Stone, 10),
                new ResourceAmount(ResourceType.Wood, 20));

            Assert.That(cost.Amounts.Count, Is.EqualTo(2));
            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(50));
        }

        [Test]
        public void Constructor_ZeroAmount_IsDropped()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Wood, 0),
                new ResourceAmount(ResourceType.Stone, 5));

            Assert.That(cost.Amounts.Count, Is.EqualTo(1));
            Assert.That(cost.Amounts[0].Type, Is.EqualTo(ResourceType.Stone));
        }

        [Test]
        public void Constructor_UnorderedTypes_SortsByResourceType()
        {
            var cost = new ResourceCost(
                new ResourceAmount(ResourceType.Gold, 12),
                new ResourceAmount(ResourceType.Food, 15));

            Assert.That(cost.Amounts[0].Type, Is.EqualTo(ResourceType.Food));
            Assert.That(cost.Amounts[1].Type, Is.EqualTo(ResourceType.Gold));
        }

        [Test]
        public void Get_TypeNotInCost_ReturnsZero()
        {
            var cost = new ResourceCost(new ResourceAmount(ResourceType.Wood, 50));

            Assert.That(cost.Get(ResourceType.Gold), Is.EqualTo(0));
        }

        [Test]
        public void Empty_Always_HasNoAmounts()
        {
            Assert.That(ResourceCost.Empty.Amounts.Count, Is.EqualTo(0));
        }
    }
}
