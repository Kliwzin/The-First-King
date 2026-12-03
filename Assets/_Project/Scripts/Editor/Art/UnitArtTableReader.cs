using System;
using System.Collections.Generic;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Reads the troop art table (<c>Content/Tables/UnitArt.csv</c>): one row per troop that has art.
    /// </summary>
    /// <remarks>
    /// Columns: "Asset" (troop asset name, as in Units.csv), "Sprite" (image path from the art folder — see
    /// <see cref="ArtPaths"/>; empty = no sprite, the board draws the placeholder) and "FacesLeft" (1 = the drawing
    /// looks to the left; empty or 0 = to the right). Troops not in the table are not touched by the importer.
    /// Whether the troop and the image exist is checked by the importer, which sees the project.
    /// </remarks>
    public static class UnitArtTableReader
    {
        public const string AssetColumn = "Asset";
        public const string SpriteColumn = "Sprite";
        public const string FacesLeftColumn = "FacesLeft";

        /// <summary>
        /// Reads and checks every row.
        /// </summary>
        /// <returns>The rows, in the order of the table.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown at the first problem: a missing column, an empty or repeated troop, a wrong image path, a FacesLeft
        /// that is not 0 or 1.
        /// </exception>
        public static IReadOnlyList<UnitArtRow> Read(CsvTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            table.RequireColumns(new[] { AssetColumn, SpriteColumn, FacesLeftColumn });
            var assets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var rows = new List<UnitArtRow>(table.Rows.Count);
            foreach (CsvRow row in table.Rows)
            {
                string asset = row.GetText(AssetColumn);
                if (asset.Length == 0)
                {
                    throw row.Error(AssetColumn, "the cell is empty.");
                }

                if (!assets.Add(asset))
                {
                    throw row.Error(AssetColumn, $"the troop '{asset}' appears twice.");
                }

                bool facesLeft = row.GetText(FacesLeftColumn).Length > 0 && row.GetFlag(FacesLeftColumn);
                rows.Add(new UnitArtRow(asset, ReadSpritePath(row, SpriteColumn), facesLeft));
            }

            return rows.AsReadOnly();
        }

        /// <summary>
        /// The asset path of an image cell, or empty when the cell is empty.
        /// </summary>
        /// <exception cref="FormatException">Thrown when the path is not a valid art path.</exception>
        internal static string ReadSpritePath(CsvRow row, string column)
        {
            string text = row.GetText(column);
            if (text.Length == 0)
            {
                return string.Empty;
            }

            if (!ArtPaths.TryToAssetPath(text, out string assetPath, out string problem))
            {
                throw row.Error(column, problem);
            }

            return assetPath;
        }
    }
}
