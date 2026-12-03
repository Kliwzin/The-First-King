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
        private const string LevelFramesField = "_frames";
        private const string UnderConstructionSpriteField = "_underConstructionSprite";
        private const string CollectFramesField = "_collectFrames";

        /// <summary>
        /// Sets the frames of each level given (element 0 = level 1; an empty list = none), the construction sprite and
        /// the collection frames (empty = none). Levels of the asset beyond the list keep their frames.
        /// </summary>
        /// <returns><c>true</c> when something changed.</returns>
        public static bool Write(
            BuildingDefinitionSO building,
            IReadOnlyList<IReadOnlyList<Sprite>> levelFrames,
            Sprite underConstructionSprite,
            IReadOnlyList<Sprite> collectFrames)
        {
            var serialized = new SerializedObject(building);
            SerializedProperty levels = SerializedFields.Find(serialized, LevelsField);
            bool changed = false;

            int count = Math.Min(levelFrames.Count, levels.arraySize);
            for (int i = 0; i < count; i++)
            {
                SerializedProperty frames = SerializedFields.FindRelative(levels.GetArrayElementAtIndex(i), LevelFramesField);
                changed |= SpriteArrays.Write(frames, levelFrames[i]);
            }

            SerializedProperty construction = SerializedFields.Find(serialized, UnderConstructionSpriteField);
            changed |= construction.objectReferenceValue != underConstructionSprite;
            construction.objectReferenceValue = underConstructionSprite;

            changed |= SpriteArrays.Write(SerializedFields.Find(serialized, CollectFramesField), collectFrames);

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }
    }
}
