namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Which army a battle unit belongs to. The player always attacks (no counter-attacks, GDD §14).
    /// </summary>
    public enum BattleSide
    {
        /// <summary>The army that started the battle: the player's.</summary>
        Attacker = 0,

        /// <summary>The garrison of the region: the Mouros.</summary>
        Defender = 1
    }
}
