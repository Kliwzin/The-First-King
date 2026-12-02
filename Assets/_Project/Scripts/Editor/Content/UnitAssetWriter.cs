using System.Collections.Generic;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Units;
using UnityEditor;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Copies one row of the units table into a <see cref="UnitDefinitionSO"/>, field by field, as if typed in the Inspector.
    /// </summary>
    internal static class UnitAssetWriter
    {
        // Serialized fields of UnitDefinitionSO.
        private const string DisplayNameField = "_displayName";
        private const string TrainingCostField = "_trainingCost";
        private const string ClassField = "_class";
        private const string MaxHealthField = "_maxHealth";
        private const string DamageField = "_damage";
        private const string AttackRangeField = "_attackRange";
        private const string MoveTicksField = "_moveTicks";
        private const string AttackTicksField = "_attackTicks";
        private const string MinAttackRangeField = "_minAttackRange";
        private const string AreaRadiusField = "_areaRadius";
        private const string IsStationaryField = "_isStationary";
        private const string ChargeDamagePercentField = "_chargeDamagePercent";
        private const string DamageModifiersField = "_damageModifiers";

        // Fields of DamageModifierEntry.
        private const string TargetClassField = "_targetClass";
        private const string PercentField = "_percent";

        /// <summary>
        /// Writes the row into the asset.
        /// </summary>
        /// <returns><c>true</c> when at least one value changed.</returns>
        public static bool Write(UnitDefinitionSO asset, UnitRow row)
        {
            var serialized = new SerializedObject(asset);
            SerializedFields.Find(serialized, DisplayNameField).stringValue = row.DisplayName;
            SerializedFields.WriteResourceAmounts(SerializedFields.Find(serialized, TrainingCostField), row.TrainingCost.Amounts);
            SerializedFields.Find(serialized, ClassField).intValue = (int)row.Class;
            SerializedFields.Find(serialized, MaxHealthField).intValue = row.MaxHealth;
            SerializedFields.Find(serialized, DamageField).intValue = row.Damage;
            SerializedFields.Find(serialized, AttackRangeField).intValue = row.AttackRange;
            SerializedFields.Find(serialized, MoveTicksField).intValue = row.MoveTicks;
            SerializedFields.Find(serialized, AttackTicksField).intValue = row.AttackTicks;
            SerializedFields.Find(serialized, MinAttackRangeField).intValue = row.MinAttackRange;
            SerializedFields.Find(serialized, AreaRadiusField).intValue = row.AreaRadius;
            SerializedFields.Find(serialized, IsStationaryField).boolValue = row.IsStationary;
            SerializedFields.Find(serialized, ChargeDamagePercentField).intValue = row.ChargeDamagePercent;
            WriteDamageModifiers(SerializedFields.Find(serialized, DamageModifiersField), row.DamageModifiers);
            return serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WriteDamageModifiers(SerializedProperty list, IReadOnlyList<DamageModifier> modifiers)
        {
            list.arraySize = modifiers.Count;
            for (int i = 0; i < modifiers.Count; i++)
            {
                SerializedProperty element = list.GetArrayElementAtIndex(i);
                SerializedFields.FindRelative(element, TargetClassField).intValue = (int)modifiers[i].TargetClass;
                SerializedFields.FindRelative(element, PercentField).intValue = modifiers[i].Percent;
            }
        }
    }
}
