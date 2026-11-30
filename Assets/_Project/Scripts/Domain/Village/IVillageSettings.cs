namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// The size of the village grid, in tiles.
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by the balance config in the Data layer,
    /// so the size stays tunable without recompiling.
    /// </remarks>
    public interface IVillageSettings
    {
        /// <summary>
        /// Number of columns of the village grid. At least 1.
        /// </summary>
        int VillageWidth { get; }

        /// <summary>
        /// Number of rows of the village grid. At least 1.
        /// </summary>
        int VillageHeight { get; }
    }
}
