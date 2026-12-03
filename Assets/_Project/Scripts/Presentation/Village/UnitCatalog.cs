using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Unit catalog made from troop assets: names for every screen, art for the battle board.
    /// </summary>
    public sealed class UnitCatalog : IBattleUnitCatalog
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
            return Find(unit).DisplayName;
        }

        public UnitArt GetBattleArt(IUnitDefinition unit)
        {
            UnitDefinitionSO asset = Find(unit);
            return new UnitArt(asset.BattleIdleFrames, asset.BattleSpriteFacesLeft);
        }

        private UnitDefinitionSO Find(IUnitDefinition unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            foreach (UnitDefinitionSO candidate in _units)
            {
                if (ReferenceEquals(candidate, unit))
                {
                    return candidate;
                }
            }

            throw new ArgumentException($"Unit '{unit}' is not in the unit catalog.", nameof(unit));
        }
    }
}
