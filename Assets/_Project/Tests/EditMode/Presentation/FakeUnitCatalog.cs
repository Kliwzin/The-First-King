using System.Collections.Generic;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: a unit catalog filled by each test.
    /// </summary>
    internal sealed class FakeUnitCatalog : IUnitCatalog
    {
        private readonly List<IUnitDefinition> _units = new List<IUnitDefinition>();
        private readonly Dictionary<IUnitDefinition, string> _names = new Dictionary<IUnitDefinition, string>();

        public IReadOnlyList<IUnitDefinition> Units => _units;

        public FakeUnitCatalog Add(IUnitDefinition unit, string name)
        {
            _units.Add(unit);
            _names.Add(unit, name);
            return this;
        }

        public string GetDisplayName(IUnitDefinition unit)
        {
            return _names[unit];
        }
    }
}
