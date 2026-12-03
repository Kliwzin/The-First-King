using System;
using System.Collections.Generic;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Editor.Content;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Writes the art fields of a building asset, the way the Inspector does (the fields are private — doc 02 §7).
    /// </summary>
    internal static class BuildingArtWriter
    {
        // Field names in BuildingDefinitionSO and BuildingLevelEntry. A rename there must be repeated here.
        private const string LevelsField = "_levels";
        private const string LevelSpriteField = "_sprite";
        private const string UnderConstructionSpriteField = "_underConstructionSprite";

        /// <summary>
        /// Sets the sprite of each level given (element 0 = level 1; null = none) and the construction sprite.
        /// Levels of the asset beyond the list keep their sprite.
        /// </summary>
        /// <returns><c>true</c> when something changed.</returns>
        public static bool Write(BuildingDefinitionSO building, IReadOnlyList<Sprite> levelSprites, Sprite underConstructionSprite)
        {
            var serialized = new SerializedObject(building);
            SerializedProperty levels = SerializedFields.Find(serialized, LevelsField);
            bool changed = false;

            int count = Math.Min(levelSprites.Count, levels.arraySize);
            for (int i = 0; i < count; i++)
            {
                SerializedProperty sprite = SerializedFields.FindRelative(levels.GetArrayElementAtIndex(i), LevelSpriteField);
                changed |= sprite.objectReferenceValue != levelSprites[i];
                sprite.objectReferenceValue = levelSprites[i];
            }

            SerializedProperty construction = SerializedFields.Find(serialized, UnderConstructionSpriteField);
            changed |= construction.objectReferenceValue != underConstructionSprite;
            construction.objectReferenceValue = underConstructionSprite;

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }
    }
}
