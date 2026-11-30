namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// How an attack looks, so the battle view can pick the right animation (swing or projectile).
    /// It has no effect on the rules.
    /// </summary>
    public enum AttackStyle
    {
        /// <summary>A hit on an adjacent tile.</summary>
        Melee = 0,

        /// <summary>A shot from a distance.</summary>
        Ranged = 1
    }
}
