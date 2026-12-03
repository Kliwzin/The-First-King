using TheFirstKing.Data.Definitions;
using TheFirstKing.Editor.Content;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Writes where a region stands on the map picture, the way the Inspector does (the field is private — doc 02 §7).
    /// </summary>
    internal static class RegionArtWriter
    {
        // Field name in RegionDefinitionSO. A rename there must be repeated here; a wrong name fails loudly.
        private const string MapPixelField = "_mapPixel";

        /// <summary>
        /// Sets the region's pixel on the map picture (from its top-left corner).
        /// </summary>
        /// <returns><c>true</c> when something changed.</returns>
        public static bool Write(RegionDefinitionSO region, Vector2Int mapPixel)
        {
            var serialized = new SerializedObject(region);
            SerializedProperty property = SerializedFields.Find(serialized, MapPixelField);
            bool changed = property.vector2IntValue != mapPixel;
            property.vector2IntValue = mapPixel;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }
    }
}
