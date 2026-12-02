using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// The three content tables read together: troops, garrisons and rewards, with every troop they name checked
    /// against the units table.
    /// </summary>
    /// <remarks>
    /// Immutable. Reading everything (and failing) before writing anything means a typo never leaves the assets
    /// half updated. Regions are checked by the importer, which is the one that can see the assets.
    /// </remarks>
    public sealed class ContentTables
    {
        private readonly Dictionary<string, UnitRow> _unitsByAsset;

        private ContentTables(
            IReadOnlyList<UnitRow> units,
            Dictionary<string, UnitRow> unitsByAsset,
            IReadOnlyList<GarrisonRow> garrisons,
            IReadOnlyList<RewardRow> rewards)
        {
            Units = units;
            _unitsByAsset = unitsByAsset;
            Garrisons = garrisons;
            Rewards = rewards;
        }

        /// <summary>The troops, in the order of the units table.</summary>
        public IReadOnlyList<UnitRow> Units { get; }

        /// <summary>The garrisons, in the order of the garrisons table.</summary>
        public IReadOnlyList<GarrisonRow> Garrisons { get; }

        /// <summary>The rewards, in the order of the rewards table.</summary>
        public IReadOnlyList<RewardRow> Rewards { get; }

        /// <summary>
        /// Reads the three tables and checks that every troop a garrison or a reward names is in the units table.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when a table is null.</exception>
        /// <exception cref="FormatException">Thrown at the first problem in any table, naming the table.</exception>
        public static ContentTables Read(CsvTable units, CsvTable garrisons, CsvTable rewards)
        {
            if (units == null)
            {
                throw new ArgumentNullException(nameof(units));
            }

            if (garrisons == null)
            {
                throw new ArgumentNullException(nameof(garrisons));
            }

            if (rewards == null)
            {
                throw new ArgumentNullException(nameof(rewards));
            }

            IReadOnlyList<UnitRow> unitRows = UnitTableReader.Read(units);
            var unitsByAsset = new Dictionary<string, UnitRow>(StringComparer.OrdinalIgnoreCase);
            foreach (UnitRow unit in unitRows)
            {
                unitsByAsset.Add(unit.AssetName, unit);
            }

            // Checked on the header, so an unknown troop column fails even if every cell under it is empty.
            foreach (string column in garrisons.Columns)
            {
                if (column != GarrisonTableReader.RegionColumn && !unitsByAsset.ContainsKey(column))
                {
                    throw new FormatException($"{garrisons.Name}: the column '{column}' is not a troop of {units.Name} (column {UnitTableReader.AssetColumn}).");
                }
            }

            IReadOnlyList<GarrisonRow> garrisonRows = GarrisonTableReader.Read(garrisons);
            IReadOnlyList<RewardRow> rewardRows = RewardTableReader.Read(rewards);
            foreach (RewardRow reward in rewardRows)
            {
                foreach (string unit in reward.UnlockedUnits)
                {
                    if (!unitsByAsset.ContainsKey(unit))
                    {
                        throw new FormatException($"{rewards.Name}, region {reward.Region}: the troop '{unit}' is not in {units.Name}.");
                    }
                }
            }

            return new ContentTables(unitRows, unitsByAsset, garrisonRows, rewardRows);
        }

        /// <summary>
        /// The troop with this asset name.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the units table has no such troop.</exception>
        public UnitRow GetUnit(string assetName)
        {
            if (assetName == null || !_unitsByAsset.TryGetValue(assetName, out UnitRow unit))
            {
                throw new ArgumentException($"No troop named '{assetName}' in the units table.", nameof(assetName));
            }

            return unit;
        }

        /// <summary>
        /// The soldiers of a garrison as counts of troops, ready for <see cref="GarrisonLayout"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="garrison"/> is null.</exception>
        public IReadOnlyList<UnitCount> GetGarrisonCounts(GarrisonRow garrison)
        {
            if (garrison == null)
            {
                throw new ArgumentNullException(nameof(garrison));
            }

            var counts = new List<UnitCount>(garrison.Counts.Count);
            foreach (GarrisonCount count in garrison.Counts)
            {
                counts.Add(new UnitCount(GetUnit(count.Unit), count.Count));
            }

            return counts.AsReadOnly();
        }
    }
}
