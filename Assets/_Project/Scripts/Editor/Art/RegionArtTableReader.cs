using System;
using System.Collections.Generic;
using TheFirstKing.Editor.Content;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Reads the region art table (<c>Content/Tables/RegionArt.csv</c>): where each region stands on the map picture.
    /// </summary>
    /// <remarks>
    /// Columns: "Region" (region asset name, as in Garrisons.csv), "MapX" and "MapY" (the pixel of the map picture,
    /// counted from its top-left corner, as an image editor shows it; whole numbers, 0 or more). Regions not in the
    /// table are not touched by the importer. Whether the region exists is checked by the importer, which sees the
    /// project; whether the pixel is inside the picture is checked by the map, which has the picture.
    /// </remarks>
    public static class RegionArtTableReader
    {
        public const string RegionColumn = "Region";
        public const string MapXColumn = "MapX";
        public const string MapYColumn = "MapY";

        /// <summary>
        /// Reads and checks every row.
        /// </summary>
        /// <returns>The rows, in the order of the table.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown at the first problem: a missing column, an empty or repeated region, a pixel that is empty,
        /// not a whole number or negative.
        /// </exception>
        public static IReadOnlyList<RegionArtRow> Read(CsvTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            table.RequireColumns(new[] { RegionColumn, MapXColumn, MapYColumn });
            var regions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var rows = new List<RegionArtRow>(table.Rows.Count);
            foreach (CsvRow row in table.Rows)
            {
                string region = row.GetText(RegionColumn);
                if (region.Length == 0)
                {
                    throw row.Error(RegionColumn, "the cell is empty.");
                }

                if (!regions.Add(region))
                {
                    throw row.Error(RegionColumn, $"the region '{region}' appears twice.");
                }

                rows.Add(new RegionArtRow(region, ReadPixel(row, MapXColumn), ReadPixel(row, MapYColumn)));
            }

            return rows.AsReadOnly();
        }

        private static int ReadPixel(CsvRow row, string column)
        {
            int value = row.GetInt(column);
            if (value < 0)
            {
                throw row.Error(column, "a pixel of the map picture is 0 or more (counted from the top-left corner).");
            }

            return value;
        }
    }
}
