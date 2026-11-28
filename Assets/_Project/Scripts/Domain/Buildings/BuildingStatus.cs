namespace TheFirstKing.Domain.Buildings
{
    /// <summary>
    /// Whether a building is working or waiting for its construction work to finish.
    /// </summary>
    /// <remarks>
    /// The values are explicit because Unity serializes enums as integers.
    /// </remarks>
    public enum BuildingStatus
    {
        /// <summary>The building is finished and working at its current level.</summary>
        Ready = 0,

        /// <summary>A new building that will be finished when the next day starts.</summary>
        UnderConstruction = 1,

        /// <summary>An upgrade that will raise the level by one when the next day starts.</summary>
        Upgrading = 2
    }
}
