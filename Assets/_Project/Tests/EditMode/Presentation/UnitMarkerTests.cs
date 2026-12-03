using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class UnitMarkerTests
    {
        private TestSprites _sprites;

        [SetUp]
        public void SetUp()
        {
            _sprites = new TestSprites();
        }

        [TearDown]
        public void TearDown()
        {
            _sprites.DestroyAll();
        }

        [Test]
        public void Placeholder_HasNoFramesAndNoSprite()
        {
            var marker = new UnitMarker(new GridPosition(1, 1), BattleSide.Attacker, "Esp");

            Assert.That(marker.HasSprite, Is.False);
            Assert.That(marker.Sprite, Is.Null);
            Assert.That(marker.IdleFrames, Is.Empty);
        }

        [Test]
        public void Equals_SameFramesInTwoLists_IsEqual()
        {
            Sprite first = _sprites.Create("a");
            Sprite second = _sprites.Create("b");

            var one = new UnitMarker(new GridPosition(1, 1), BattleSide.Attacker, "Esp", new[] { first, second }, false);
            var other = new UnitMarker(new GridPosition(1, 1), BattleSide.Attacker, "Esp", new[] { first, second }, false);

            Assert.That(one, Is.EqualTo(other));
            Assert.That(one == other, Is.True);
            Assert.That(one.GetHashCode(), Is.EqualTo(other.GetHashCode()));
        }

        [Test]
        public void Equals_FramesInAnotherOrder_IsNotEqual()
        {
            Sprite first = _sprites.Create("a");
            Sprite second = _sprites.Create("b");

            var one = new UnitMarker(new GridPosition(1, 1), BattleSide.Attacker, "Esp", new[] { first, second }, false);
            var other = new UnitMarker(new GridPosition(1, 1), BattleSide.Attacker, "Esp", new[] { second, first }, false);

            Assert.That(one, Is.Not.EqualTo(other));
            Assert.That(one != other, Is.True);
        }

        [Test]
        public void Equals_OtherFlip_IsNotEqual()
        {
            Sprite sprite = _sprites.Create("a");

            var one = new UnitMarker(new GridPosition(1, 1), BattleSide.Defender, "Inf", new[] { sprite }, false);
            var other = new UnitMarker(new GridPosition(1, 1), BattleSide.Defender, "Inf", new[] { sprite }, true);

            Assert.That(one, Is.Not.EqualTo(other));
        }

        [Test]
        public void Constructor_NullFrames_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitMarker(new GridPosition(0, 0), BattleSide.Attacker, "Esp", null, false));
        }
    }
}
