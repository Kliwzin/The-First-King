namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// One row of the troop art table: which sprite a troop stands with on the battle grid.
    /// </summary>
    public sealed class UnitArtRow
    {
        public UnitArtRow(string assetName, string spritePath, bool facesLeft)
        {
            AssetName = assetName;
            SpritePath = spritePath;
            FacesLeft = facesLeft;
        }

        /// <summary>Name of the troop asset (without .asset), the same as the "Asset" column of Units.csv.</summary>
        public string AssetName { get; }

        /// <summary>Asset path of the image, or empty to clear the sprite (back to the placeholder).</summary>
        public string SpritePath { get; }

        public bool HasSprite => SpritePath.Length > 0;

        /// <summary><c>true</c> when the drawing looks to the left.</summary>
        public bool FacesLeft { get; }

        public override string ToString()
        {
            return AssetName;
        }
    }
}
