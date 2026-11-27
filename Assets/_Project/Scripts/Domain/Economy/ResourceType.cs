namespace TheFirstKing.Domain.Economy
{
    /// <summary>
    /// The four resources of the game.
    /// </summary>
    /// <remarks>
    /// The values are explicit because Unity serializes enums as integers:
    /// reordering the members must never change the meaning of existing assets.
    /// </remarks>
    public enum ResourceType
    {
        /// <summary>Used to build and upgrade buildings, and to train the Manganela.</summary>
        Wood = 0,

        /// <summary>Used to build and upgrade buildings.</summary>
        Stone = 1,

        /// <summary>Used to train troops.</summary>
        Food = 2,

        /// <summary>Used to train troops.</summary>
        Gold = 3
    }
}
