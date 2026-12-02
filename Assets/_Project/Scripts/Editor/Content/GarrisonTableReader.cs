using System;
using System.Collections.Generic;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Reads the garrisons table (doc 03, "Guarnições por região"): one row per region, one column per troop.
    /// </summary>
    /// <remarks>
    /// The first column is "Region" (the asset name of the region); every other column is named after a troop of the
    /// units table (its "Asset"), so a new Moorish troop is just a new column. An empty cell is 0. A region needs at
    /// least one soldier. Whether the troops and regions exist is checked by whoever reads the other tables
    /// (<see cref="ContentTables"/>, the importer).
    /// </remarks>
    public static class GarrisonTableReader
    {
        public const string RegionColumn = "Region";

        private const int NoSoldier = 0;

        /// <summary>
        /// Reads and checks every garrison.
        /// </summary>
        /// <returns>The garrisons, in the order of the table.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown at the first problem: no region column or no troop column, an empty region, a repeated region,
        /// a count that is not a whole number or is negative, or a region with no soldier.
        /// </exception>
        public static IReadOnlyList<GarrisonRow> Read(CsvTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            table.RequireColumns(new[] { RegionColumn });
            var unitColumns = new List<string>();
            foreach (string column in table.Columns)
            {
                if (column != RegionColumn)
                {
                    unitColumns.Add(column);
                }
            }

            if (unitColumns.Count == 0)
            {
                throw new FormatException($"{table.Name}: the header has no troop column.");
            }

            var regions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var garrisons = new List<GarrisonRow>(table.Rows.Count);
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

                garrisons.Add(new GarrisonRow(region, ReadCounts(row, unitColumns, region)));
            }

            return garrisons.AsReadOnly();
        }

        private static List<GarrisonCount> ReadCounts(CsvRow row, IReadOnlyList<string> unitColumns, string region)
        {
            var counts = new List<GarrisonCount>();
            foreach (string column in unitColumns)
            {
                int count = row.GetIntOrDefault(column, NoSoldier);
                if (count < 0)
                {
                    throw row.Error(column, $"a number of soldiers cannot be negative ({count}).");
                }

                if (count > 0)
                {
                    counts.Add(new GarrisonCount(column, count));
                }
            }

            if (counts.Count == 0)
            {
                throw row.Error($"the garrison of {region} has no soldier; a region needs at least one.");
            }

            return counts;
        }
    }
}
