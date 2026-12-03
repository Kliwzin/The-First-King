using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Units;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Fills the content assets from the tables in <see cref="TablesFolder"/>: troops (created or updated),
    /// garrisons (laid out by <see cref="GarrisonLayout"/>) and region rewards.
    /// </summary>
    /// <remarks>
    /// Two steps. First everything is read and checked (tables, troops named, regions, room in the defender's zone)
    /// and nothing is written; any problem stops here with a <see cref="FormatException"/>. Then the assets are
    /// written. Running it again changes only what differs: troops are always the same asset (same path, so the same
    /// GUID and every reference to it survives), and a garrison whose composition did not change keeps its tiles,
    /// even if they were moved by hand, unless a full re-layout is asked for.
    /// No game number lives here: they are all in the tables and in the balance config.
    /// </remarks>
    internal static class ContentImporter
    {
        public const string TablesFolder = "Assets/_Project/Content/Tables";
        public const string UnitsFolder = "Assets/_Project/Content/Units";
        public const string RegionsFolder = "Assets/_Project/Content/Regions";

        private const string UnitsTableFile = "Units.csv";
        private const string GarrisonsTableFile = "Garrisons.csv";
        private const string RewardsTableFile = "Rewards.csv";
        private const string AssetExtension = ".asset";

        /// <summary>
        /// Reads the tables and updates the assets.
        /// </summary>
        /// <param name="relayoutAllGarrisons"><c>true</c> to lay out every garrison again, even with the same composition.</param>
        /// <returns>What changed, one line per kind of asset.</returns>
        /// <exception cref="FormatException">Thrown when a table or an asset is wrong; nothing has been written yet.</exception>
        public static string Import(bool relayoutAllGarrisons)
        {
            // Step 1: read and check everything. Nothing is written if anything is wrong.
            ContentTables tables = ContentTables.Read(
                ReadTable(UnitsTableFile),
                ReadTable(GarrisonsTableFile),
                ReadTable(RewardsTableFile));
            BalanceConfigSO config = FindBalanceConfig();
            var layout = new GarrisonLayout(config);
            Dictionary<string, RegionDefinitionSO> regions = FindRegions();
            Dictionary<GarrisonRow, IReadOnlyList<UnitPlacement>> layouts = PlanGarrisons(tables, layout, regions, config);
            EnsureRewardRegionsExist(tables, regions);
            EnsureUnitPathsAreFree(tables);

            // Step 2: write.
            var report = new StringBuilder();
            Dictionary<string, UnitDefinitionSO> units = WriteUnits(tables, report);
            WriteGarrisons(tables, layouts, regions, units, relayoutAllGarrisons, report);
            WriteRewards(tables, regions, units, report);
            AssetDatabase.SaveAssets();
            return report.ToString().TrimEnd();
        }

        /// <summary>
        /// Reads a table of <see cref="TablesFolder"/> as strict UTF-8 (also used by the art importer).
        /// </summary>
        /// <exception cref="FormatException">Thrown when the file is missing, is not UTF-8 or is not a valid table.</exception>
        internal static CsvTable ReadTable(string fileName)
        {
            string path = $"{TablesFolder}/{fileName}";
            if (!File.Exists(path))
            {
                throw new FormatException($"{fileName}: file not found at {path}.");
            }

            try
            {
                // Strict UTF-8: a file saved as ANSI would turn "Bragança" into a name that matches nothing.
                return CsvTable.Parse(fileName, File.ReadAllText(path, new UTF8Encoding(false, true)));
            }
            catch (DecoderFallbackException)
            {
                throw new FormatException($"{fileName}: the file is not UTF-8. In Excel, save it as \"CSV UTF-8\".");
            }
        }

        private static BalanceConfigSO FindBalanceConfig()
        {
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(BalanceConfigSO)}");
            if (guids.Length != 1)
            {
                throw new FormatException($"Expected exactly one {nameof(BalanceConfigSO)} asset (the grid and the defender's zone come from it), found {guids.Length}.");
            }

            return AssetDatabase.LoadAssetAtPath<BalanceConfigSO>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        private static Dictionary<string, RegionDefinitionSO> FindRegions()
        {
            var regions = new Dictionary<string, RegionDefinitionSO>(StringComparer.OrdinalIgnoreCase);
            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(RegionDefinitionSO)}", new[] { RegionsFolder }))
            {
                var region = AssetDatabase.LoadAssetAtPath<RegionDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid));

                // The same letters can be stored in two ways ("ç" or "c" + accent); compare one way only.
                regions[Normalize(region.name)] = region;
            }

            return regions;
        }

        private static RegionDefinitionSO GetRegion(Dictionary<string, RegionDefinitionSO> regions, string tableName, string region)
        {
            if (!regions.TryGetValue(Normalize(region), out RegionDefinitionSO asset))
            {
                throw new FormatException($"{tableName}: no region asset named '{region}' in {RegionsFolder}.");
            }

            return asset;
        }

        private static Dictionary<GarrisonRow, IReadOnlyList<UnitPlacement>> PlanGarrisons(
            ContentTables tables,
            GarrisonLayout layout,
            Dictionary<string, RegionDefinitionSO> regions,
            BalanceConfigSO config)
        {
            var layouts = new Dictionary<GarrisonRow, IReadOnlyList<UnitPlacement>>();
            foreach (GarrisonRow garrison in tables.Garrisons)
            {
                RegionDefinitionSO region = GetRegion(regions, GarrisonsTableFile, garrison.Region);
                if (region == config.StartingRegion)
                {
                    throw new FormatException($"{GarrisonsTableFile}: {garrison.Region} is the starting region; it has no garrison.");
                }

                try
                {
                    // Laid out with the table's troops; the assets are swapped in when writing.
                    layouts.Add(garrison, layout.Place(tables.GetGarrisonCounts(garrison)));
                }
                catch (ArgumentException exception)
                {
                    throw new FormatException($"{GarrisonsTableFile}, region {garrison.Region}: {exception.Message}");
                }
            }

            return layouts;
        }

        private static void EnsureRewardRegionsExist(ContentTables tables, Dictionary<string, RegionDefinitionSO> regions)
        {
            foreach (RewardRow reward in tables.Rewards)
            {
                _ = GetRegion(regions, RewardsTableFile, reward.Region);
            }
        }

        private static void EnsureUnitPathsAreFree(ContentTables tables)
        {
            foreach (UnitRow unit in tables.Units)
            {
                string path = UnitAssetPath(unit);
                if (AssetDatabase.LoadMainAssetAtPath(path) is UnityEngine.Object existing && !(existing is UnitDefinitionSO))
                {
                    throw new FormatException($"{UnitsTableFile}: {path} already holds a {existing.GetType().Name}, not a troop.");
                }
            }
        }

        private static Dictionary<string, UnitDefinitionSO> WriteUnits(ContentTables tables, StringBuilder report)
        {
            var units = new Dictionary<string, UnitDefinitionSO>(StringComparer.OrdinalIgnoreCase);
            var created = new List<string>();
            var updated = new List<string>();
            foreach (UnitRow row in tables.Units)
            {
                string path = UnitAssetPath(row);
                var asset = AssetDatabase.LoadAssetAtPath<UnitDefinitionSO>(path);
                if (asset == null)
                {
                    EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
                    asset = ScriptableObject.CreateInstance<UnitDefinitionSO>();
                    AssetDatabase.CreateAsset(asset, path);
                    created.Add(row.AssetName);
                    UnitAssetWriter.Write(asset, row);
                }
                else if (UnitAssetWriter.Write(asset, row))
                {
                    updated.Add(row.AssetName);
                }

                EditorUtility.SetDirty(asset);
                units.Add(row.AssetName, asset);
            }

            int unchanged = tables.Units.Count - created.Count - updated.Count;
            report.AppendLine($"Troops: {created.Count} created{List(created)}, {updated.Count} updated{List(updated)}, {unchanged} unchanged.");
            return units;
        }

        private static void WriteGarrisons(
            ContentTables tables,
            Dictionary<GarrisonRow, IReadOnlyList<UnitPlacement>> layouts,
            Dictionary<string, RegionDefinitionSO> regions,
            Dictionary<string, UnitDefinitionSO> units,
            bool relayoutAll,
            StringBuilder report)
        {
            var laidOut = new List<string>();
            var kept = new List<string>();
            foreach (GarrisonRow garrison in tables.Garrisons)
            {
                RegionDefinitionSO region = GetRegion(regions, GarrisonsTableFile, garrison.Region);
                IReadOnlyList<UnitCount> wanted = garrison.Counts
                    .Select(count => new UnitCount(units[count.Unit], count.Count))
                    .ToList();
                if (!relayoutAll && HasComposition(region, wanted))
                {
                    kept.Add(garrison.Region);
                    continue;
                }

                IReadOnlyList<UnitPlacement> placements = layouts[garrison]
                    .Select(placement => new UnitPlacement(units[((UnitRow)placement.Unit).AssetName], placement.Position))
                    .ToList();
                RegionAssetWriter.WriteGarrison(region, placements);
                EditorUtility.SetDirty(region);
                laidOut.Add(garrison.Region);
            }

            report.AppendLine($"Garrisons: {laidOut.Count} laid out{List(laidOut)}, {kept.Count} kept as they were (same troops){List(kept)}.");
        }

        private static bool HasComposition(RegionDefinitionSO region, IReadOnlyList<UnitCount> wanted)
        {
            try
            {
                return GarrisonComposition.IsSame(region.Garrison, wanted);
            }
            catch (InvalidOperationException)
            {
                // An empty slot in the current garrison: lay it out again.
                return false;
            }
        }

        private static void WriteRewards(
            ContentTables tables,
            Dictionary<string, RegionDefinitionSO> regions,
            Dictionary<string, UnitDefinitionSO> units,
            StringBuilder report)
        {
            var updated = new List<string>();
            foreach (RewardRow reward in tables.Rewards)
            {
                RegionDefinitionSO region = GetRegion(regions, RewardsTableFile, reward.Region);
                List<UnitDefinitionSO> unlocked = reward.UnlockedUnits.Select(unit => units[unit]).ToList();
                if (RegionAssetWriter.WriteRewards(region, reward.DailyIncome, unlocked))
                {
                    updated.Add(reward.Region);
                }

                EditorUtility.SetDirty(region);
            }

            int unchanged = tables.Rewards.Count - updated.Count;
            report.AppendLine($"Rewards: {updated.Count} updated{List(updated)}, {unchanged} unchanged.");
        }

        private static string UnitAssetPath(UnitRow unit)
        {
            string folder = unit.Folder.Length == 0 ? UnitsFolder : $"{UnitsFolder}/{unit.Folder}";
            return $"{folder}/{unit.AssetName}{AssetExtension}";
        }

        private static void EnsureFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            int lastSlash = folder.LastIndexOf('/');
            string parent = folder.Substring(0, lastSlash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder.Substring(lastSlash + 1));
        }

        private static string Normalize(string name)
        {
            return name.Normalize(NormalizationForm.FormC);
        }

        private static string List(IReadOnlyCollection<string> names)
        {
            return names.Count == 0 ? string.Empty : $" ({string.Join(", ", names)})";
        }
    }
}
