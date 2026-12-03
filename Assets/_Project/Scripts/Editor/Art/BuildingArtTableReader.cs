using System;
using System.Collections.Generic;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Reads the building art table (<c>Content/Tables/BuildingArt.csv</c>): one row per building that has art.
    /// </summary>
    /// <remarks>
    /// Columns: "Asset" (building asset name), "Level1", "Level2", ... (one per level, as many as wanted, in a row
    /// from 1; image path from the art folder — see <see cref="ArtPaths"/>; empty = the game shows the level below)
    /// and "UnderConstruction" (image of a copy being built; empty = placeholder).
    /// Whether the building, its levels and the images exist is checked by the importer, which sees the project.
    /// </remarks>
    public static class BuildingArtTableReader
    {
        public const string AssetColumn = "Asset";
        public const string UnderConstructionColumn = "UnderConstruction";

        private const string LevelColumnPrefix = "Level";

        /// <summary>The column of a level's image: "Level1", "Level2", ...</summary>
        public static string LevelColumn(int level)
        {
            return LevelColumnPrefix + level;
        }

        /// <summary>
        /// Reads and checks every row.
        /// </summary>
        /// <returns>The rows, in the order of the table.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown at the first problem: a missing column (Asset, Level1, UnderConstruction), an empty or repeated
        /// building, a wrong image path.
        /// </exception>
        public static IReadOnlyList<BuildingArtRow> Read(CsvTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            table.RequireColumns(new[] { AssetColumn, LevelColumn(1), UnderConstructionColumn });
            int levelColumns = CountLevelColumns(table);

            var assets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var rows = new List<BuildingArtRow>(table.Rows.Count);
            foreach (CsvRow row in table.Rows)
            {
                string asset = row.GetText(AssetColumn);
                if (asset.Length == 0)
                {
                    throw row.Error(AssetColumn, "the cell is empty.");
                }

                if (!assets.Add(asset))
                {
                    throw row.Error(AssetColumn, $"the building '{asset}' appears twice.");
                }

                var levels = new string[levelColumns];
                for (int level = 1; level <= levelColumns; level++)
                {
                    levels[level - 1] = UnitArtTableReader.ReadSpritePath(row, LevelColumn(level));
                }

                rows.Add(new BuildingArtRow(asset, Array.AsReadOnly(levels), UnitArtTableReader.ReadSpritePath(row, UnderConstructionColumn)));
            }

            return rows.AsReadOnly();
        }

        private static int CountLevelColumns(CsvTable table)
        {
            int count = 0;
            while (table.HasColumn(LevelColumn(count + 1)))
            {
                count++;
            }

            return count;
        }
    }
}
