using System;
using TheFirstKing.Domain.Units;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// Inspector version of <see cref="DamageModifier"/>: one counter of a troop (doc 03),
    /// such as "×2 vs Cavalaria" = Cavalry, 200.
    /// </summary>
    [Serializable]
    public struct DamageModifierEntry
    {
        [Tooltip("Class that takes the extra damage.")]
        [SerializeField] private UnitClass _targetClass;

        [Tooltip("Damage against that class, in percent of the base damage: ×1,25 = 125, ×1,5 = 150, ×2 = 200.")]
        [SerializeField, Min(1)] private int _percent;

        /// <summary>
        /// The domain version of this entry.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the percentage is less than 1 (an empty row).</exception>
        public DamageModifier ToDomain()
        {
            return new DamageModifier(_targetClass, _percent);
        }
    }
}
