using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Unit catalog made from the troop assets the barracks can train.
    /// </summary>
    public sealed class UnitCatalog : IUnitCatalog
    {
        private readonly UnitDefinitionSO[] _units;

        public UnitCatalog(IEnumerable<UnitDefinitionSO> units)
        {
            if (units == null)
            {
                throw new ArgumentNullException(nameof(units));
            }

            _units = units.ToArray();
            for (int i = 0; i < _units.Length; i++)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null.
                if (_units[i] == null)
                {
                    throw new ArgumentException($"Unit catalog element {i} is empty.", nameof(units));
                }
            }

            Units = Array.AsReadOnly(_units);
        }

        public IReadOnlyList<IUnitDefinition> Units { get; }

        public string GetDisplayName(IUnitDefinition unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            foreach (UnitDefinitionSO candidate in _units)
            {
                if (ReferenceEquals(candidate, unit))
                {
                    return candidate.DisplayName;
                }
            }

            throw new ArgumentException($"Unit '{unit}' is not in the unit catalog (Balance Config → Unlocked Units).", nameof(unit));
        }
    }
}
