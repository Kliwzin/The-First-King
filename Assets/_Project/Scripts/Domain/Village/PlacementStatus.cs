namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// The outcome of checking whether a building can be placed at a position.
    /// </summary>
    /// <remarks>
    /// The values are explicit because Unity serializes enums as integers.
    /// </remarks>
    public enum PlacementStatus
    {
        /// <summary>The building can be placed there.</summary>
        Valid = 0,

        /// <summary>The building is unique and the village already has one.</summary>
        UniqueAlreadyBuilt = 1,

        /// <summary>Part of the building would fall outside the village grid.</summary>
        OutOfBounds = 2,

        /// <summary>Part of the building would cover a tile that is already taken.</summary>
        Overlapping = 3
    }
}
