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
    /// <see cref="ArtPaths"/>; several frames of the standing loop are joined with <see cref="FrameSeparator"/>, in
    /// order; empty = no sprite, the board draws the placeholder) and "FacesLeft" (1 = the drawing looks to the left;
    /// empty or 0 = to the right). Troops not in the table are not touched by the importer.
    /// Whether the troop and the image exist is checked by the importer, which sees the project.
    /// </remarks>
    public static class UnitArtTableReader
    {
        public const string AssetColumn = "Asset";
        public const string SpriteColumn = "Sprite";
        public const string FacesLeftColumn = "FacesLeft";

        /// <summary>Joins the frames of an animation in one cell (as the troops of Rewards.csv). Image names cannot use it.</summary>
        public const char FrameSeparator = '+';

        /// <summary>
        /// Reads and checks every row.
        /// </summary>
        /// <returns>The rows, in the order of the table.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown at the first problem: a missing column, an empty or repeated troop, a wrong image path or an empty
        /// frame, a FacesLeft that is not 0 or 1.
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
                rows.Add(new UnitArtRow(asset, ReadFramePaths(row, SpriteColumn), facesLeft));
            }

            return rows.AsReadOnly();
        }

        /// <summary>
        /// The asset path of a cell that takes one image, or empty when the cell is empty.
        /// </summary>
        /// <exception cref="FormatException">Thrown when the path is not a valid art path or names several frames.</exception>
        internal static string ReadSpritePath(CsvRow row, string column)
        {
            string text = row.GetText(column);
            if (text.Length == 0)
            {
                return string.Empty;
            }

            if (text.IndexOf(FrameSeparator) >= 0)
            {
                throw row.Error(column, $"this column takes one image; '{FrameSeparator}' joins frames only where an animation is allowed.");
            }

            return ToAssetPath(row, column, text);
        }

        /// <summary>
        /// The asset paths of a cell that takes the frames of an animation (joined with <see cref="FrameSeparator"/>),
        /// in order; empty when the cell is empty. One image = one frame (it stands still).
        /// </summary>
        /// <exception cref="FormatException">Thrown when a frame is empty (e.g. "a.png++b.png") or is not a valid art path.</exception>
        internal static IReadOnlyList<string> ReadFramePaths(CsvRow row, string column)
        {
            string text = row.GetText(column);
            if (text.Length == 0)
            {
                return Array.Empty<string>();
            }

            string[] parts = text.Split(FrameSeparator);
            var paths = new string[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                if (part.Length == 0)
                {
                    throw row.Error(column, $"frame {i + 1} is empty (two '{FrameSeparator}' together, or one at an end).");
                }

                paths[i] = ToAssetPath(row, column, part);
            }

            return Array.AsReadOnly(paths);
        }

        private static string ToAssetPath(CsvRow row, string column, string text)
        {
            if (!ArtPaths.TryToAssetPath(text, out string assetPath, out string problem))
            {
                throw row.Error(column, problem);
            }

            return assetPath;
        }
    }
}
