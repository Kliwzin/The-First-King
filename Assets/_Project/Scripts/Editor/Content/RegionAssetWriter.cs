using System;
using System.Collections.Generic;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Economy;
using UnityEditor;
using UnityEngine;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Writes the garrison and the rewards of a <see cref="RegionDefinitionSO"/>, as if typed in the Inspector.
    /// Neighbours, name and map position are never touched.
    /// </summary>
    internal static class RegionAssetWriter
    {
        // Serialized fields of RegionDefinitionSO.
        private const string GarrisonField = "_garrison";
        private const string DailyIncomeField = "_dailyIncome";
        private const string UnlockedUnitsField = "_unlockedUnits";

        // Fields of GarrisonEntry.
        private const string UnitField = "_unit";
        private const string PositionField = "_position";

        /// <summary>
        /// Replaces the garrison with these soldiers, in this order.
        /// </summary>
        /// <param name="region">The region.</param>
        /// <param name="placements">One per soldier; every troop must be a <see cref="UnitDefinitionSO"/>.</param>
        /// <returns><c>true</c> when at least one value changed.</returns>
        public static bool WriteGarrison(RegionDefinitionSO region, IReadOnlyList<UnitPlacement> placements)
        {
            var serialized = new SerializedObject(region);
            SerializedProperty list = SerializedFields.Find(serialized, GarrisonField);
            list.arraySize = placements.Count;
            for (int i = 0; i < placements.Count; i++)
            {
                if (!(placements[i].Unit is UnitDefinitionSO unit))
                {
                    throw new InvalidOperationException($"{region.name}: soldier {i} of the garrison is not a troop asset.");
                }

                SerializedProperty element = list.GetArrayElementAtIndex(i);
                SerializedFields.FindRelative(element, UnitField).objectReferenceValue = unit;
                SerializedFields.FindRelative(element, PositionField).vector2IntValue =
                    new Vector2Int(placements[i].Position.X, placements[i].Position.Y);
            }

            return serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>
        /// Replaces both reward lists (T78).
        /// </summary>
        /// <returns><c>true</c> when at least one value changed.</returns>
        public static bool WriteRewards(RegionDefinitionSO region, IReadOnlyList<ResourceAmount> dailyIncome, IReadOnlyList<UnitDefinitionSO> unlockedUnits)
        {
            var serialized = new SerializedObject(region);
            SerializedFields.WriteResourceAmounts(SerializedFields.Find(serialized, DailyIncomeField), dailyIncome);

            SerializedProperty units = SerializedFields.Find(serialized, UnlockedUnitsField);
            units.arraySize = unlockedUnits.Count;
            for (int i = 0; i < unlockedUnits.Count; i++)
            {
                units.GetArrayElementAtIndex(i).objectReferenceValue = unlockedUnits[i];
            }

            return serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
