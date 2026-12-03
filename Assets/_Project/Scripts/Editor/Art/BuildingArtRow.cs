using System.Collections.Generic;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// One row of the building art table: the sprite of each level and the one of a copy being built.
    /// </summary>
    public sealed class BuildingArtRow
    {
        public BuildingArtRow(string assetName, IReadOnlyList<string> levelSpritePaths, string underConstructionSpritePath)
        {
            AssetName = assetName;
            LevelSpritePaths = levelSpritePaths;
            UnderConstructionSpritePath = underConstructionSpritePath;
        }

        /// <summary>Name of the building asset (without .asset) in Content/Buildings.</summary>
        public string AssetName { get; }

        /// <summary>
        /// Asset path of the image of each level column (element 0 = level 1); empty = no sprite of its own
        /// (the game shows the level below).
        /// </summary>
        public IReadOnlyList<string> LevelSpritePaths { get; }

        /// <summary>Asset path of the construction image, or empty (the game shows the placeholder).</summary>
        public string UnderConstructionSpritePath { get; }

        /// <summary>Every image the row names, without the empty cells.</summary>
        public IEnumerable<string> SpritePaths
        {
            get
            {
                foreach (string path in LevelSpritePaths)
                {
                    if (path.Length > 0)
                    {
                        yield return path;
                    }
                }

                if (UnderConstructionSpritePath.Length > 0)
                {
                    yield return UnderConstructionSpritePath;
                }
            }
        }

        /// <summary>The highest level whose cell is filled (0 = none).</summary>
        public int HighestLevelWithSprite
        {
            get
            {
                for (int level = LevelSpritePaths.Count; level > 0; level--)
                {
                    if (LevelSpritePaths[level - 1].Length > 0)
                    {
                        return level;
                    }
                }

                return 0;
            }
        }

        public override string ToString()
        {
            return AssetName;
        }
    }
}
