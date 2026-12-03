using TheFirstKing.Data.Definitions;
using TheFirstKing.Editor.Content;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Art
{
    /// <summary>
    /// Writes the art fields of a troop asset, the way the Inspector does (the fields are private — doc 02 §7).
    /// </summary>
    internal static class UnitArtWriter
    {
        // Field names in UnitDefinitionSO. A rename there must be repeated here; a wrong name fails loudly.
        private const string BattleSpriteField = "_battleSprite";
        private const string FacesLeftField = "_battleSpriteFacesLeft";

        /// <summary>
        /// Sets the troop's battle sprite (null = placeholder) and which way it looks.
        /// </summary>
        /// <returns><c>true</c> when something changed.</returns>
        public static bool Write(UnitDefinitionSO unit, Sprite sprite, bool facesLeft)
        {
            var serialized = new SerializedObject(unit);
            SerializedProperty spriteProperty = SerializedFields.Find(serialized, BattleSpriteField);
            SerializedProperty facesLeftProperty = SerializedFields.Find(serialized, FacesLeftField);

            bool changed = spriteProperty.objectReferenceValue != sprite || facesLeftProperty.boolValue != facesLeft;
            spriteProperty.objectReferenceValue = sprite;
            facesLeftProperty.boolValue = facesLeft;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }
    }
}
