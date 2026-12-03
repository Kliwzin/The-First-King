using System.Collections.Generic;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// One row of the building art table: the frames of each level, the picture of a copy being built and the frames
    /// of the collection.
    /// </summary>
    public sealed class BuildingArtRow
    {
        public BuildingArtRow(
            string assetName,
            IReadOnlyList<IReadOnlyList<string>> levelFramePaths,
            string underConstructionSpritePath,
            IReadOnlyList<string> collectFramePaths)
        {
            AssetName = assetName;
            LevelFramePaths = levelFramePaths;
            UnderConstructionSpritePath = underConstructionSpritePath;
            CollectFramePaths = collectFramePaths;
        }

        /// <summary>Name of the building asset (without .asset) in Content/Buildings.</summary>
        public string AssetName { get; }

        /// <summary>
        /// Asset paths of the frames of each level column (element 0 = level 1), in order: one = it stands still,
        /// several = its standing loop, none = no picture of its own (the game shows the level below).
        /// </summary>
        public IReadOnlyList<IReadOnlyList<string>> LevelFramePaths { get; }

        /// <summary>Asset path of the construction image, or empty (the game shows the placeholder).</summary>
        public string UnderConstructionSpritePath { get; }

        /// <summary>Asset paths of the frames of the collection, in order; empty = no collection.</summary>
        public IReadOnlyList<string> CollectFramePaths { get; }

        /// <summary>Every image the row names, without the empty cells.</summary>
        public IEnumerable<string> SpritePaths
        {
            get
            {
                foreach (IReadOnlyList<string> frames in LevelFramePaths)
                {
                    foreach (string path in frames)
                    {
                        yield return path;
                    }
                }

                if (UnderConstructionSpritePath.Length > 0)
                {
                    yield return UnderConstructionSpritePath;
                }

                foreach (string path in CollectFramePaths)
                {
                    yield return path;
                }
            }
        }

        /// <summary>The highest level whose cell is filled (0 = none).</summary>
        public int HighestLevelWithSprite
        {
            get
            {
                for (int level = LevelFramePaths.Count; level > 0; level--)
                {
                    if (LevelFramePaths[level - 1].Count > 0)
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
