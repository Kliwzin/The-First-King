using System;
using TheFirstKing.Domain.Economy;
using UnityEngine;

namespace TheFirstKing.Data.Common
{
    /// <summary>
    /// Inspector-friendly version of <see cref="ResourceAmount"/>.
    /// Unity cannot serialize the immutable domain struct, so assets store this entry
    /// and convert it only when the domain needs it.
    /// </summary>
    [Serializable]
    public struct ResourceAmountEntry
    {
        [SerializeField] private ResourceType _type;
        [SerializeField, Min(0)] private int _amount;

        public ResourceType Type => _type;

        public int Amount => _amount;

        public ResourceAmount ToDomain()
        {
            return new ResourceAmount(_type, _amount);
        }

        /// <summary>
        /// Converts a list edited in the Inspector. A list that Unity left empty (null) becomes an empty array.
        /// </summary>
        public static ResourceAmount[] ToDomain(ResourceAmountEntry[] entries)
        {
            if (entries == null)
            {
                return Array.Empty<ResourceAmount>();
            }

            ResourceAmount[] amounts = new ResourceAmount[entries.Length];
            for (int i = 0; i < entries.Length; i++)
            {
                amounts[i] = entries[i].ToDomain();
            }

            return amounts;
        }
    }
}
