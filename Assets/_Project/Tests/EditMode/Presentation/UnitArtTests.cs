using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class UnitArtTests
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
        public void None_HasNoSpriteAndLooksRight()
        {
            Assert.That(UnitArt.None.HasSprite, Is.False);
            Assert.That(UnitArt.None.Sprite, Is.Null);
            Assert.That(UnitArt.None.IdleFrames, Is.Empty);
            Assert.That(UnitArt.None.FacesLeft, Is.False);
        }

        [Test]
        public void Default_BehavesLikeNone()
        {
            UnitArt art = default;

            Assert.That(art.HasSprite, Is.False);
            Assert.That(art.IdleFrames, Is.Empty);
        }

        [Test]
        public void Constructor_WithOneFrame_KeepsSpriteAndFacing()
        {
            var art = new UnitArt(new[] { _sprites.Create("mouro_soldado") }, facesLeft: true);

            Assert.That(art.HasSprite, Is.True);
            Assert.That(art.Sprite.name, Is.EqualTo("mouro_soldado"));
            Assert.That(art.IdleFrames.Count, Is.EqualTo(1));
            Assert.That(art.FacesLeft, Is.True);
        }

        [Test]
        public void Constructor_WithTwoFrames_KeepsThemInOrderAndTheFirstIsTheSprite()
        {
            Sprite first = _sprites.Create("portugues_soldado");
            Sprite second = _sprites.Create("portugues_soldado_2");

            var art = new UnitArt(new[] { first, second }, facesLeft: false);

            Assert.That(art.IdleFrames, Is.EqualTo(new[] { first, second }));
            Assert.That(art.Sprite, Is.SameAs(first));
        }

        [Test]
        public void Constructor_EmptySlots_AreSkipped()
        {
            Sprite first = _sprites.Create("a");
            Sprite second = _sprites.Create("b");

            var art = new UnitArt(new[] { null, first, null, second }, facesLeft: false);

            Assert.That(art.IdleFrames, Is.EqualTo(new[] { first, second }));
        }

        [Test]
        public void Constructor_OnlyEmptySlots_HasNoSprite()
        {
            var art = new UnitArt(new Sprite[] { null }, facesLeft: true);

            Assert.That(art.HasSprite, Is.False);
        }

        [Test]
        public void Constructor_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitArt(null, facesLeft: false));
        }

        [Test]
        public void Constructor_ListChangedLater_KeepsTheFramesItWasGiven()
        {
            Sprite first = _sprites.Create("a");
            var frames = new[] { first };

            var art = new UnitArt(frames, facesLeft: false);
            frames[0] = _sprites.Create("b");

            Assert.That(art.Sprite, Is.SameAs(first));
        }
    }
}
