using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Economy;
using UnityEditor;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Small helpers to write the private serialized fields of the definition assets, the way the Inspector does.
    /// </summary>
    /// <remarks>
    /// The assets keep their fields private (doc 02 §7), so the editor writes them through
    /// <see cref="SerializedObject"/>. A field that is not found (renamed in code) fails loudly with its name.
    /// </remarks>
    internal static class SerializedFields
    {
        // Fields of ResourceAmountEntry (Data/Common), used by training costs and daily incomes.
        private const string ResourceTypeField = "_type";
        private const string ResourceAmountField = "_amount";

        public static SerializedProperty Find(SerializedObject serializedObject, string field)
        {
            SerializedProperty property = serializedObject.FindProperty(field);
            if (property == null)
            {
                throw new InvalidOperationException(
                    $"{serializedObject.targetObject.name}: no serialized field '{field}' on {serializedObject.targetObject.GetType().Name}. " +
                    "Was it renamed in code? Update the content importer.");
            }

            return property;
        }

        public static SerializedProperty FindRelative(SerializedProperty parent, string field)
        {
            SerializedProperty property = parent.FindPropertyRelative(field);
            if (property == null)
            {
                throw new InvalidOperationException(
                    $"{parent.serializedObject.targetObject.name}: no serialized field '{field}' in {parent.propertyPath}. " +
                    "Was it renamed in code? Update the content importer.");
            }

            return property;
        }

        /// <summary>
        /// Replaces a list of <c>ResourceAmountEntry</c> with these amounts.
        /// </summary>
        public static void WriteResourceAmounts(SerializedProperty list, IReadOnlyList<ResourceAmount> amounts)
        {
            list.arraySize = amounts.Count;
            for (int i = 0; i < amounts.Count; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);

                // Enums are serialized as their value (doc 02 §7: explicit values), so intValue is the stored number.
                FindRelative(element, ResourceTypeField).intValue = (int)amounts[i].Type;
                FindRelative(element, ResourceAmountField).intValue = amounts[i].Amount;
            }
        }
    }
}
