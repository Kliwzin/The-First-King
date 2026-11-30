namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// How a region stands for the player on the map (GDD §4).
    /// </summary>
    public enum RegionStatus
    {
        /// <summary>The region is the player's (the starting region or a conquered one).</summary>
        Owned = 0,

        /// <summary>An enemy region next to one of the player's: it can be attacked.</summary>
        Attackable = 1,

        /// <summary>An enemy region with no border with the player's regions: it cannot be attacked yet.</summary>
        Locked = 2
    }
}
