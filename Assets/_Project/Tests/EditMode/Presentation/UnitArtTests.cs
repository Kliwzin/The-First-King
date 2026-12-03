using NUnit.Framework;
using TheFirstKing.Presentation.Village;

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
            Assert.That(UnitArt.None.FacesLeft, Is.False);
        }

        [Test]
        public void Constructor_WithSprite_KeepsSpriteAndFacing()
        {
            var art = new UnitArt(_sprites.Create("mouro_soldado"), facesLeft: true);

            Assert.That(art.HasSprite, Is.True);
            Assert.That(art.Sprite.name, Is.EqualTo("mouro_soldado"));
            Assert.That(art.FacesLeft, Is.True);
        }

        [Test]
        public void Constructor_NullSprite_HasNoSprite()
        {
            var art = new UnitArt(null, facesLeft: true);

            Assert.That(art.HasSprite, Is.False);
        }
    }
}
