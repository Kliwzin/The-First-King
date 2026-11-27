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
    }
}
