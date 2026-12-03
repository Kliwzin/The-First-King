using System;
using System.Collections.Generic;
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
            Assert.That(BuildingArt.None.GetFrames(1, BuildingStatus.Ready), Is.Empty);
            Assert.That(BuildingArt.None.GhostSprite, Is.Null);
        }

        [Test]
        public void Default_BehavesLikeNone()
        {
            BuildingArt art = default;

            Assert.That(art.GetSprite(2, BuildingStatus.Ready), Is.Null);
            Assert.That(art.GetFrames(2, BuildingStatus.Ready), Is.Empty);
        }

        [Test]
        public void GetSprite_UsesThePickerRule()
        {
            Sprite levelOne = _sprites.Create("quartel");
            Sprite construction = _sprites.Create("obra");
            var art = new BuildingArt(new[] { new[] { levelOne }, null, null }, construction);

            Assert.That(art.GetSprite(3, BuildingStatus.Ready), Is.SameAs(levelOne));
            Assert.That(art.GetSprite(1, BuildingStatus.UnderConstruction), Is.SameAs(construction));
            Assert.That(art.UnderConstructionSprite, Is.SameAs(construction));
        }

        [Test]
        public void GetFrames_LevelWithALoop_GivesEveryFrameInOrder()
        {
            Sprite first = _sprites.Create("fazenda");
            Sprite second = _sprites.Create("fazenda_2");
            var art = new BuildingArt(new[] { new[] { first, second } }, null);

            Assert.That(art.GetFrames(1, BuildingStatus.Ready), Is.EqualTo(new[] { first, second }));
            Assert.That(art.GetSprite(1, BuildingStatus.Ready), Is.SameAs(first));
        }

        [Test]
        public void GetFrames_LevelWithoutFrames_UsesTheLoopOfTheLevelBelow()
        {
            Sprite first = _sprites.Create("fazenda");
            Sprite second = _sprites.Create("fazenda_2");
            var art = new BuildingArt(new IReadOnlyList<Sprite>[] { new[] { first, second }, Array.Empty<Sprite>(), null }, null);

            Assert.That(art.GetFrames(3, BuildingStatus.Upgrading), Is.EqualTo(new[] { first, second }));
        }

        [Test]
        public void GetFrames_UnderConstruction_IsTheConstructionPictureAlone()
        {
            Sprite construction = _sprites.Create("obra");
            var art = new BuildingArt(new[] { new[] { _sprites.Create("a"), _sprites.Create("b") } }, construction);

            Assert.That(art.GetFrames(1, BuildingStatus.UnderConstruction), Is.EqualTo(new[] { construction }));
        }

        [Test]
        public void GetFrames_UnderConstructionWithoutPicture_IsEmpty()
        {
            var art = new BuildingArt(new[] { new[] { _sprites.Create("a") } }, null);

            Assert.That(art.GetFrames(1, BuildingStatus.UnderConstruction), Is.Empty);
        }

        [Test]
        public void Constructor_EmptySlotsInALevel_AreSkipped()
        {
            Sprite first = _sprites.Create("a");
            Sprite second = _sprites.Create("b");
            var art = new BuildingArt(new[] { new[] { null, first, null, second } }, null);

            Assert.That(art.GetFrames(1, BuildingStatus.Ready), Is.EqualTo(new[] { first, second }));
        }

        [Test]
        public void Constructor_LevelWithOnlyEmptySlots_CountsAsNoPicture()
        {
            Sprite levelOne = _sprites.Create("a");
            var art = new BuildingArt(new[] { new[] { levelOne }, new Sprite[] { null } }, null);

            Assert.That(art.GetSprite(2, BuildingStatus.Ready), Is.SameAs(levelOne));
        }

        [Test]
        public void GhostSprite_IsTheFirstFrameOfLevelOne()
        {
            Sprite levelOne = _sprites.Create("mina");
            var art = new BuildingArt(new[] { new[] { levelOne, _sprites.Create("mina_2") }, new[] { _sprites.Create("mina_nv2") } }, _sprites.Create("obra"));

            Assert.That(art.GhostSprite, Is.SameAs(levelOne));
        }

        [Test]
        public void CollectFrames_GivenInOrder_KeepsThemWithoutEmptySlots()
        {
            Sprite full = _sprites.Create("cheio");
            Sprite collecting = _sprites.Create("coletando");
            Sprite empty = _sprites.Create("vazio");

            var art = new BuildingArt(new[] { new[] { full } }, null, new[] { full, null, collecting, empty });

            Assert.That(art.CollectFrames, Is.EqualTo(new[] { full, collecting, empty }));
        }

        [Test]
        public void CollectFrames_WithoutCollection_IsEmpty()
        {
            var art = new BuildingArt(new[] { new[] { _sprites.Create("quartel") } }, null);

            Assert.That(art.CollectFrames, Is.Empty);
            Assert.That(BuildingArt.None.CollectFrames, Is.Empty);
            Assert.That(default(BuildingArt).CollectFrames, Is.Empty);
        }

        [Test]
        public void Constructor_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BuildingArt(null, null));
            Assert.Throws<ArgumentNullException>(() => new BuildingArt(Array.Empty<IReadOnlyList<Sprite>>(), null, null));
        }
    }
}
