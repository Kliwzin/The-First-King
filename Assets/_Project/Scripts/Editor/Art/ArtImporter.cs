using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Editor.Content;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Fills the art fields of the content assets from the art tables in <see cref="ContentImporter.TablesFolder"/>:
    /// the frames of the troops' standing loop on the battle grid (<see cref="UnitArtTableFile"/>), the buildings'
    /// frames per level, picture under construction and collection (<see cref="BuildingArtTableFile"/>) and where each
    /// region stands on the map picture (<see cref="RegionArtTableFile"/>).
    /// </summary>
    /// <remarks>
    /// Same two steps as the content importer: first every row is read and checked against the project (the asset
    /// exists, it has the levels named, each image exists and is imported as a single sprite) and nothing is written;
    /// then the assets are written. Running it again changes only what differs. Assets that are not in a table keep
    /// their art. Every troop frame gets its pivot at the bottom centre (the feet), which the battle board stands
    /// them on, so changing frames never moves a troop; building sprites are centred on their area by the village
    /// board, whatever their pivot.
    /// </remarks>
    internal static class ArtImporter
    {
        public const string UnitArtTableFile = "UnitArt.csv";
        public const string BuildingArtTableFile = "BuildingArt.csv";
        public const string RegionArtTableFile = "RegionArt.csv";
        public const string BuildingsFolder = "Assets/_Project/Content/Buildings";

        /// <summary>
        /// Reads the art tables and updates the assets.
        /// </summary>
        /// <returns>What changed, one line per table.</returns>
        /// <exception cref="FormatException">Thrown when a table, an asset or an image is wrong; nothing has been written yet.</exception>
        public static string Import()
        {
            // Step 1: read and check everything. Nothing is written if anything is wrong.
            IReadOnlyList<UnitArtRow> unitRows = UnitArtTableReader.Read(ContentImporter.ReadTable(UnitArtTableFile));
            IReadOnlyList<BuildingArtRow> buildingRows = BuildingArtTableReader.Read(ContentImporter.ReadTable(BuildingArtTableFile));
            Dictionary<string, UnitDefinitionSO> units = FindAssetsByName<UnitDefinitionSO>(ContentImporter.UnitsFolder, "troop");
            IReadOnlyList<RegionArtRow> regionRows = RegionArtTableReader.Read(ContentImporter.ReadTable(RegionArtTableFile));
            Dictionary<string, BuildingDefinitionSO> buildings = FindAssetsByName<BuildingDefinitionSO>(BuildingsFolder, "building");
            Dictionary<string, RegionDefinitionSO> regions = FindAssetsByName<RegionDefinitionSO>(ContentImporter.RegionsFolder, "region");

            foreach (UnitArtRow row in unitRows)
            {
                Get(units, row.AssetName, UnitArtTableFile, ContentImporter.UnitsFolder, "troop");
                foreach (string path in row.FramePaths)
                {
                    CheckSpriteImport(UnitArtTableFile, path);
                }
            }

            foreach (BuildingArtRow row in buildingRows)
            {
                BuildingDefinitionSO building = Get(buildings, row.AssetName, BuildingArtTableFile, BuildingsFolder, "building");
                if (row.HighestLevelWithSprite > building.MaxLevel)
                {
                    throw new FormatException(
                        $"{BuildingArtTableFile}: {row.AssetName} has {building.MaxLevel} levels, but the table gives a sprite for level {row.HighestLevelWithSprite}.");
                }

                foreach (string path in row.SpritePaths)
                {
                    CheckSpriteImport(BuildingArtTableFile, path);
                }
            }

            foreach (RegionArtRow row in regionRows)
            {
                Get(regions, row.RegionName, RegionArtTableFile, ContentImporter.RegionsFolder, "region");
            }

            // Step 2: write.
            var report = new StringBuilder();
            WriteUnits(unitRows, units, report);
            WriteBuildings(buildingRows, buildings, report);
            WriteRegions(regionRows, regions, report);
            AssetDatabase.SaveAssets();
            return report.ToString().TrimEnd();
        }

        private static void WriteUnits(IReadOnlyList<UnitArtRow> rows, Dictionary<string, UnitDefinitionSO> units, StringBuilder report)
        {
            var updated = new List<string>();
            foreach (UnitArtRow row in rows)
            {
                UnitDefinitionSO unit = Get(units, row.AssetName, UnitArtTableFile, ContentImporter.UnitsFolder, "troop");
                List<Sprite> frames = row.FramePaths.Select(PrepareTroopSprite).ToList();
                if (UnitArtWriter.Write(unit, frames, row.FacesLeft))
                {
                    updated.Add(row.AssetName);
                }

                EditorUtility.SetDirty(unit);
            }

            report.AppendLine($"Troop art: {updated.Count} updated{List(updated)}, {rows.Count - updated.Count} unchanged.");
        }

        private static void WriteBuildings(IReadOnlyList<BuildingArtRow> rows, Dictionary<string, BuildingDefinitionSO> buildings, StringBuilder report)
        {
            var updated = new List<string>();
            foreach (BuildingArtRow row in rows)
            {
                BuildingDefinitionSO building = Get(buildings, row.AssetName, BuildingArtTableFile, BuildingsFolder, "building");
                List<List<Sprite>> levelFrames = row.LevelFramePaths.Select(level => level.Select(LoadSpriteOrNull).ToList()).ToList();
                List<Sprite> collectFrames = row.CollectFramePaths.Select(LoadSpriteOrNull).ToList();
                if (BuildingArtWriter.Write(building, levelFrames, LoadSpriteOrNull(row.UnderConstructionSpritePath), collectFrames))
                {
                    updated.Add(row.AssetName);
                }

                EditorUtility.SetDirty(building);
            }

            report.AppendLine($"Building art: {updated.Count} updated{List(updated)}, {rows.Count - updated.Count} unchanged.");
        }

        private static void WriteRegions(IReadOnlyList<RegionArtRow> rows, Dictionary<string, RegionDefinitionSO> regions, StringBuilder report)
        {
            var updated = new List<string>();
            foreach (RegionArtRow row in rows)
            {
                RegionDefinitionSO region = Get(regions, row.RegionName, RegionArtTableFile, ContentImporter.RegionsFolder, "region");
                if (RegionArtWriter.Write(region, new Vector2Int(row.MapX, row.MapY)))
                {
                    updated.Add(row.RegionName);
                }

                EditorUtility.SetDirty(region);
            }

            report.AppendLine($"Region positions on the map: {updated.Count} updated{List(updated)}, {rows.Count - updated.Count} unchanged.");
        }

        private static Dictionary<string, T> FindAssetsByName<T>(string folder, string kind)
            where T : ScriptableObject
        {
            var assets = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
            foreach (string guid in AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folder }))
            {
                var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
                string key = Normalize(asset.name);
                if (assets.ContainsKey(key))
                {
                    throw new FormatException($"Two {kind} assets are named '{asset.name}' in {folder}; the art table could not tell them apart.");
                }

                assets.Add(key, asset);
            }

            return assets;
        }

        private static T Get<T>(Dictionary<string, T> assets, string name, string tableFile, string folder, string kind)
        {
            if (!assets.TryGetValue(Normalize(name), out T asset))
            {
                throw new FormatException($"{tableFile}: no {kind} asset named '{name}' in {folder}.");
            }

            return asset;
        }

        private static void CheckSpriteImport(string tableFile, string path)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
            {
                throw new FormatException($"{tableFile}: no image at {path}. Check the path and the file name (upper/lower case counts).");
            }

            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
            {
                throw new FormatException(
                    $"{tableFile}: {path} is not imported as one sprite. Select it and, in the Inspector, set " +
                    "Texture Type = Sprite (2D and UI) and Sprite Mode = Single, then Apply (the PixelArtSprite preset does it for new files in Art/).");
            }
        }

        private static Sprite PrepareTroopSprite(string path)
        {
            // Troops stand on their feet: the battle board puts the pivot at the bottom middle of the tile.
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (settings.spriteAlignment != (int)SpriteAlignment.BottomCenter)
            {
                settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }

            return LoadSpriteOrNull(path);
        }

        private static Sprite LoadSpriteOrNull(string path)
        {
            if (path.Length == 0)
            {
                return null;
            }

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                throw new InvalidOperationException($"{path}: no sprite after the import.");
            }

            return sprite;
        }

        private static string Normalize(string name)
        {
            // The same letters can be stored in two ways ("ç" or "c" + accent); compare one way only.
            return name.Normalize(NormalizationForm.FormC);
        }

        private static string List(IReadOnlyCollection<string> names)
        {
            return names.Count == 0 ? string.Empty : $" ({string.Join(", ", names)})";
        }
    }
}
