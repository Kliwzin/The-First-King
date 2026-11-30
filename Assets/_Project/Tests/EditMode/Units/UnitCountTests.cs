using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Tests.EditMode.Units
{
    public sealed class UnitCountTests
    {
        [Test]
        public void Constructor_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitCount(null, 1));
        }

        [Test]
        public void Constructor_NegativeCount_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new UnitCount(new FakeUnitDefinition(), -1));
        }

        [TestCase(0)]
        [TestCase(3)]
        public void Constructor_ValidValues_KeepsThem(int count)
        {
            var unit = new FakeUnitDefinition();

            var unitCount = new UnitCount(unit, count);

            Assert.That(unitCount.Unit, Is.SameAs(unit));
            Assert.That(unitCount.Count, Is.EqualTo(count));
        }

        [Test]
        public void Equals_SameUnitAndCount_AreEqual()
        {
            var unit = new FakeUnitDefinition();

            Assert.That(new UnitCount(unit, 2), Is.EqualTo(new UnitCount(unit, 2)));
            Assert.That(new UnitCount(unit, 2), Is.Not.EqualTo(new UnitCount(unit, 3)));
            Assert.That(new UnitCount(unit, 2), Is.Not.EqualTo(new UnitCount(new FakeUnitDefinition(), 2)));
        }
    
        [Test]
        public void CountByKind_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UnitCount.CountByKind(null));
        }

        [Test]
        public void CountByKind_NullTroop_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => UnitCount.CountByKind(new IUnitDefinition[] { new FakeUnitDefinition(), null }));
        }

        [Test]
        public void CountByKind_NoTroops_ReturnsEmpty()
        {
            Assert.That(UnitCount.CountByKind(Array.Empty<IUnitDefinition>()), Is.Empty);
        }

        [Test]
        public void CountByKind_MixedTroops_CountsEachKindInOrderOfFirstAppearance()
        {
            var infantryman = new FakeUnitDefinition();
            var archer = new FakeUnitDefinition();
            var troops = new List<IUnitDefinition> { archer, infantryman, archer, infantryman, infantryman };

            IReadOnlyList<UnitCount> counts = UnitCount.CountByKind(troops);

            Assert.That(counts, Is.EqualTo(new[] { new UnitCount(archer, 2), new UnitCount(infantryman, 3) }));
        }
    }
}
