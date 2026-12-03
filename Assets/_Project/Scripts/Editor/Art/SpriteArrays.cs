using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Writes a list of sprites (the frames of an animation) into a <c>Sprite[]</c> field of an asset.
    /// </summary>
    internal static class SpriteArrays
    {
        /// <summary>
        /// Makes the array hold exactly <paramref name="sprites"/>, in order.
        /// </summary>
        /// <returns><c>true</c> when something changed.</returns>
        public static bool Write(SerializedProperty array, IReadOnlyList<Sprite> sprites)
        {
            bool changed = array.arraySize != sprites.Count;
            array.arraySize = sprites.Count;
            for (int i = 0; i < sprites.Count; i++)
            {
                SerializedProperty element = array.GetArrayElementAtIndex(i);
                changed |= element.objectReferenceValue != sprites[i];
                element.objectReferenceValue = sprites[i];
            }

            return changed;
        }
    }
}
