using System.Collections.Generic;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// One row of the troop art table: the frames a troop stands with on the battle grid (its standing loop).
    /// </summary>
    public sealed class UnitArtRow
    {
        public UnitArtRow(string assetName, IReadOnlyList<string> framePaths, bool facesLeft)
        {
            AssetName = assetName;
            FramePaths = framePaths;
            FacesLeft = facesLeft;
        }

        /// <summary>Name of the troop asset (without .asset), the same as the "Asset" column of Units.csv.</summary>
        public string AssetName { get; }

        /// <summary>
        /// Asset path of each frame of the standing loop, in order (element 0 = standing sprite; one = stands still);
        /// empty to clear the art (back to the placeholder).
        /// </summary>
        public IReadOnlyList<string> FramePaths { get; }

        public bool HasSprite => FramePaths.Count > 0;

        /// <summary><c>true</c> when the drawing looks to the left.</summary>
        public bool FacesLeft { get; }

        public override string ToString()
        {
            return AssetName;
        }
    }
}
