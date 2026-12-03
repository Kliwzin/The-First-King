using TheFirstKing.Domain.Combat;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Which way a troop faces on the battle grid: the player attacks from the left, so the player's troops look right
    /// and the garrison looks left, whatever way each drawing was made.
    /// </summary>
    public static class SpriteFacing
    {
        /// <summary>
        /// <c>true</c> when the sprite must be mirrored (flip X) to face the enemy.
        /// </summary>
        /// <param name="side">The troop's side in the battle.</param>
        /// <param name="spriteFacesLeft">The way the drawing looks, as it was made.</param>
        public static bool ShouldFlip(BattleSide side, bool spriteFacesLeft)
        {
            bool mustFaceLeft = side == BattleSide.Defender;
            return mustFaceLeft != spriteFacesLeft;
        }
    }
}
