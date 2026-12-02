using System;
using System.Collections.Generic;
using System.IO;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Reads the units table (doc 03, "Tropas do jogador" and "Tropas dos Mouros"): one row per troop.
    /// </summary>
    /// <remarks>
    /// The columns have the names of the Inspector fields. Training cost: one column per <see cref="ResourceType"/>
    /// (Wood, Stone, Food, Gold). Counters: one column per <see cref="UnitClass"/>, named "Vs" + the class
    /// (VsLightInfantry...), with the damage in percent. A new resource or class is a new column, with no change here.
    /// Costs, counters and the folder may be left empty (none); every other cell is required.
    /// Each row is then checked by the same rules a battle uses (<see cref="BattleUnitFactory"/>), so a troop that
    /// would fail mid-game fails here, with its line.
    /// </remarks>
    public static class UnitTableReader
    {
        public const string AssetColumn = "Asset";
        public const string FolderColumn = "Folder";
        public const string DisplayNameColumn = "DisplayName";
        public const string ClassColumn = "Class";
        public const string MaxHealthColumn = "MaxHealth";
        public const string DamageColumn = "Damage";
        public const string AttackRangeColumn = "AttackRange";
        public const string MinAttackRangeColumn = "MinAttackRange";
        public const string AreaRadiusColumn = "AreaRadius";
        public const string IsStationaryColumn = "IsStationary";
        public const string MoveTicksColumn = "MoveTicks";
        public const string AttackTicksColumn = "AttackTicks";
        public const string ChargeDamagePercentColumn = "ChargeDamagePercent";
        public const string CounterColumnPrefix = "Vs";

        // An empty cost or counter cell means "none".
        private const int NoAmount = 0;

        /// <summary>
        /// The column of the counter against a class: "Vs" + the name of the class.
        /// </summary>
        public static string CounterColumn(UnitClass targetClass)
        {
            return CounterColumnPrefix + targetClass;
        }

        /// <summary>
        /// The column of a resource of the training cost: the name of the resource.
        /// </summary>
        public static string CostColumn(ResourceType type)
        {
            return type.ToString();
        }

        /// <summary>
        /// Reads and checks every troop.
        /// </summary>
        /// <returns>The troops, in the order of the table.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> is null.</exception>
        /// <exception cref="FormatException">
        /// Thrown at the first problem: a missing column, an empty or wrong cell, a repeated asset name,
        /// or a troop that breaks a rule of the battle (e.g. minimum range above the range).
        /// </exception>
        public static IReadOnlyList<UnitRow> Read(CsvTable table)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            table.RequireColumns(RequiredColumns());
            if (table.Rows.Count == 0)
            {
                throw new FormatException($"{table.Name}: the table has no troop.");
            }

            // The same factory as a battle: it checks every stat and the combination of special behaviours.
            var factory = new BattleUnitFactory(new CounterDamageCalculator());
            var assetNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var units = new List<UnitRow>(table.Rows.Count);
            foreach (CsvRow row in table.Rows)
            {
                UnitRow unit = ReadRow(row);
                if (!assetNames.Add(unit.AssetName))
                {
                    throw row.Error(AssetColumn, $"the troop '{unit.AssetName}' appears twice.");
                }

                try
                {
                    _ = factory.Create(unit, BattleSide.Defender, new GridPosition(0, 0));
                }
                catch (ArgumentException exception)
                {
                    throw row.Error(exception.Message);
                }

                units.Add(unit);
            }

            return units.AsReadOnly();
        }

        private static IEnumerable<string> RequiredColumns()
        {
            yield return AssetColumn;
            yield return FolderColumn;
            yield return DisplayNameColumn;
            yield return ClassColumn;
            yield return MaxHealthColumn;
            yield return DamageColumn;
            yield return AttackRangeColumn;
            yield return MinAttackRangeColumn;
            yield return AreaRadiusColumn;
            yield return IsStationaryColumn;
            yield return MoveTicksColumn;
            yield return AttackTicksColumn;
            yield return ChargeDamagePercentColumn;

            // Required even when every cell is empty, so a typo in the header is caught.
            foreach (ResourceType type in (ResourceType[])Enum.GetValues(typeof(ResourceType)))
            {
                yield return CostColumn(type);
            }

            foreach (UnitClass unitClass in (UnitClass[])Enum.GetValues(typeof(UnitClass)))
            {
                yield return CounterColumn(unitClass);
            }
        }

        private static UnitRow ReadRow(CsvRow row)
        {
            return new UnitRow(
                ReadAssetName(row),
                ReadFolder(row),
                ReadRequiredText(row, DisplayNameColumn),
                ReadTrainingCost(row),
                row.GetEnum<UnitClass>(ClassColumn),
                row.GetInt(MaxHealthColumn),
                row.GetInt(DamageColumn),
                row.GetInt(AttackRangeColumn),
                row.GetInt(MoveTicksColumn),
                row.GetInt(AttackTicksColumn),
                row.GetInt(MinAttackRangeColumn),
                row.GetInt(AreaRadiusColumn),
                row.GetFlag(IsStationaryColumn),
                row.GetInt(ChargeDamagePercentColumn),
                ReadDamageModifiers(row));
        }

        private static string ReadAssetName(CsvRow row)
        {
            string assetName = ReadRequiredText(row, AssetColumn);
            EnsureValidFileName(row, AssetColumn, assetName);
            return assetName;
        }

        private static string ReadFolder(CsvRow row)
        {
            string folder = row.GetText(FolderColumn);
            if (folder.Length > 0)
            {
                EnsureValidFileName(row, FolderColumn, folder);
            }

            return folder;
        }

        private static string ReadRequiredText(CsvRow row, string column)
        {
            string text = row.GetText(column);
            if (text.Length == 0)
            {
                throw row.Error(column, "the cell is empty.");
            }

            return text;
        }

        private static void EnsureValidFileName(CsvRow row, string column, string name)
        {
            // One name, not a path: a slash would create the asset somewhere else.
            if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.IndexOf('/') >= 0 || name.IndexOf('\\') >= 0)
            {
                throw row.Error(column, $"'{name}' is not a valid file name (no slashes or special characters).");
            }
        }

        private static ResourceCost ReadTrainingCost(CsvRow row)
        {
            var amounts = new List<ResourceAmount>();
            foreach (ResourceType type in (ResourceType[])Enum.GetValues(typeof(ResourceType)))
            {
                string column = CostColumn(type);
                int amount = row.GetIntOrDefault(column, NoAmount);
                if (amount < 0)
                {
                    throw row.Error(column, $"a cost cannot be negative ({amount}).");
                }

                if (amount > 0)
                {
                    amounts.Add(new ResourceAmount(type, amount));
                }
            }

            return new ResourceCost(amounts);
        }

        private static IReadOnlyList<DamageModifier> ReadDamageModifiers(CsvRow row)
        {
            var modifiers = new List<DamageModifier>();
            foreach (UnitClass targetClass in (UnitClass[])Enum.GetValues(typeof(UnitClass)))
            {
                string column = CounterColumn(targetClass);
                int percent = row.GetIntOrDefault(column, NoAmount);
                if (percent == NoAmount)
                {
                    continue;
                }

                if (percent < 1)
                {
                    throw row.Error(column, $"a counter is a percentage of at least 1 (150 = ×1,5), not {percent}.");
                }

                modifiers.Add(new DamageModifier(targetClass, percent));
            }

            return modifiers;
        }
    }
}
