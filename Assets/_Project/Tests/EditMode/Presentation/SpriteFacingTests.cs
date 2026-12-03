using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class SpriteFacingTests
    {
        [TestCase(BattleSide.Attacker, false, false)]   // player's troop drawn looking right: as is
        [TestCase(BattleSide.Attacker, true, true)]     // player's troop drawn looking left (Manganela): mirrored
        [TestCase(BattleSide.Defender, true, false)]    // Moor drawn looking left: as is
        [TestCase(BattleSide.Defender, false, true)]    // Moor drawn looking right: mirrored
        public void ShouldFlip_FacesTheEnemy(BattleSide side, bool spriteFacesLeft, bool expected)
        {
            Assert.That(SpriteFacing.ShouldFlip(side, spriteFacesLeft), Is.EqualTo(expected));
        }
    }
}
