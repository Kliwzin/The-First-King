namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// One row of the region art table: the pixel of the map picture where a region's marker stands.
    /// </summary>
    public sealed class RegionArtRow
    {
        public RegionArtRow(string regionName, int mapX, int mapY)
        {
            RegionName = regionName;
            MapX = mapX;
            MapY = mapY;
        }

        /// <summary>Name of the region asset (without .asset), as in Garrisons.csv and Rewards.csv.</summary>
        public string RegionName { get; }

        /// <summary>Column of the pixel, from the left edge of the map picture (0 = first column).</summary>
        public int MapX { get; }

        /// <summary>Row of the pixel, from the top edge of the map picture (0 = first row), as an image editor counts.</summary>
        public int MapY { get; }

        public override string ToString()
        {
            return $"{RegionName} ({MapX}, {MapY})";
        }
    }
}
