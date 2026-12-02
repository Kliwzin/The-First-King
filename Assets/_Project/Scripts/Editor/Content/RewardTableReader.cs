using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Reads the rewards table (GDD §5, "Recompensa por região"): one row per region.
    /// </summary>
    /// <remarks>
    /// Columns: "Region" (asset name of the region), one column per <see cref="ResourceType"/> with the daily income
    /// (empty or 0 = none) and "UnlockedUnits" with the asset names of the troops it unlocks, separated by
    /// <see cref="UnitSeparator"/> (empty = none). Whether the troops and regions exist is checked by whoever reads the
    /// other tables (<see cref="ContentTables"/>, the importer).
    /// </remarks>
    public static class RewardTableReader
    {
        public const string RegionColumn = "Region";
        public const string UnlockedUnitsColumn = "UnlockedUnits";

        /// <summary>Separates two troops in the <see cref="UnlockedUnitsColumn"/> cell.</summary>
        public const char UnitSeparator = '+';

        private const int NoIncome = 0;

        /// <summary>
        /// The column of the daily income of a resource: the name of the resource.
        /// </summary>
        public static string IncomeColumn(ResourceType type)
        {
            return type.ToString();
        }

        /// <summary>
        /// Reads and checks every region's rewards.
        /// </summary>
        /// <returns>The rewards, in the order of the table.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown at the first problem: a missing column, an empty or repeated region, a negative or wrong income,
        /// an empty or repeated troop in the unlock cell.
        /// </exception>
        public static IReadOnlyList<RewardRow> Read(CsvTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            table.RequireColumns(RequiredColumns());
            var regions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var rewards = new List<RewardRow>(table.Rows.Count);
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

                rewards.Add(new RewardRow(region, ReadDailyIncome(row), ReadUnlockedUnits(row)));
            }

            return rewards.AsReadOnly();
        }

        private static IEnumerable<string> RequiredColumns()
        {
            yield return RegionColumn;
            foreach (ResourceType type in (ResourceType[])Enum.GetValues(typeof(ResourceType)))
            {
                yield return IncomeColumn(type);
            }

            yield return UnlockedUnitsColumn;
        }

        private static List<ResourceAmount> ReadDailyIncome(CsvRow row)
        {
            var incomes = new List<ResourceAmount>();
            foreach (ResourceType type in (ResourceType[])Enum.GetValues(typeof(ResourceType)))
            {
                string column = IncomeColumn(type);
                int amount = row.GetIntOrDefault(column, NoIncome);
                if (amount < 0)
                {
                    throw row.Error(column, $"an income cannot be negative ({amount}).");
                }

                // 0 means "no income of this resource": the region asset only holds incomes of at least 1 (T78).
                if (amount > 0)
                {
                    incomes.Add(new ResourceAmount(type, amount));
                }
            }

            return incomes;
        }

        private static List<string> ReadUnlockedUnits(CsvRow row)
        {
            var units = new List<string>();
            string cell = row.GetText(UnlockedUnitsColumn);
            if (cell.Length == 0)
            {
                return units;
            }

            foreach (string part in cell.Split(UnitSeparator))
            {
                string unit = part.Trim();
                if (unit.Length == 0)
                {
                    throw row.Error(UnlockedUnitsColumn, $"'{cell}' has an empty troop name.");
                }

                if (units.Contains(unit))
                {
                    throw row.Error(UnlockedUnitsColumn, $"the troop '{unit}' appears twice.");
                }

                units.Add(unit);
            }

            return units;
        }
    }
}
