using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BuildingArtTests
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
        public void None_GivesThePlaceholderEverywhere()
        {
            Assert.That(BuildingArt.None.GetSprite(1, BuildingStatus.Ready), Is.Null);
            Assert.That(BuildingArt.None.GetSprite(1, BuildingStatus.UnderConstruction), Is.Null);
            Assert.That(BuildingArt.None.GhostSprite, Is.Null);
        }

        [Test]
        public void Default_BehavesLikeNone()
        {
            BuildingArt art = default;

            Assert.That(art.GetSprite(2, BuildingStatus.Ready), Is.Null);
        }

        [Test]
        public void GetSprite_UsesThePickerRule()
        {
            Sprite levelOne = _sprites.Create("quartel");
            Sprite construction = _sprites.Create("obra");
            var art = new BuildingArt(new[] { levelOne, null, null }, construction);

            Assert.That(art.GetSprite(3, BuildingStatus.Ready), Is.SameAs(levelOne));
            Assert.That(art.GetSprite(1, BuildingStatus.UnderConstruction), Is.SameAs(construction));
            Assert.That(art.UnderConstructionSprite, Is.SameAs(construction));
        }

        [Test]
        public void GhostSprite_IsTheLevelOneSprite()
        {
            Sprite levelOne = _sprites.Create("mina");
            var art = new BuildingArt(new[] { levelOne, _sprites.Create("mina_nv2") }, _sprites.Create("obra"));

            Assert.That(art.GhostSprite, Is.SameAs(levelOne));
        }

        [Test]
        public void Constructor_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BuildingArt(null, null));
        }
    }
}
