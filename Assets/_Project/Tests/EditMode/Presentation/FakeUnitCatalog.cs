using System.Collections.Generic;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: a unit catalog filled by each test. Troops have no art unless <see cref="WithArt"/> (one frame)
    /// or <see cref="WithFrames"/> (a standing loop) gives some.
    /// </summary>
    internal sealed class FakeUnitCatalog : IBattleUnitCatalog
    {
        private readonly List<IUnitDefinition> _units = new List<IUnitDefinition>();
        private readonly Dictionary<IUnitDefinition, string> _names = new Dictionary<IUnitDefinition, string>();
        private readonly Dictionary<IUnitDefinition, UnitArt> _art = new Dictionary<IUnitDefinition, UnitArt>();

        public IReadOnlyList<IUnitDefinition> Units => _units;

        public FakeUnitCatalog Add(IUnitDefinition unit, string name)
        {
            _units.Add(unit);
            _names.Add(unit, name);
            return this;
        }

        public FakeUnitCatalog WithArt(IUnitDefinition unit, Sprite sprite, bool facesLeft)
        {
            return WithFrames(unit, facesLeft, sprite);
        }

        public FakeUnitCatalog WithFrames(IUnitDefinition unit, bool facesLeft, params Sprite[] idleFrames)
        {
            _art[unit] = new UnitArt(idleFrames, facesLeft);
            return this;
        }

        public string GetDisplayName(IUnitDefinition unit)
        {
            return _names[unit];
        }

        public UnitArt GetBattleArt(IUnitDefinition unit)
        {
            // Same contract as the real catalog: a troop it does not know is an error.
            _ = _names[unit];
            return _art.TryGetValue(unit, out UnitArt art) ? art : UnitArt.None;
        }
    }
}
