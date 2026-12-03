using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: a building catalog filled by each test. Buildings have no art unless <see cref="WithArt"/> gives some.
    /// </summary>
    internal sealed class FakeBuildingCatalog : IBuildingCatalog
    {
        private readonly List<IBuildingDefinition> _buildings = new List<IBuildingDefinition>();
        private readonly Dictionary<IBuildingDefinition, string> _names = new Dictionary<IBuildingDefinition, string>();
        private readonly Dictionary<IBuildingDefinition, Color> _colors = new Dictionary<IBuildingDefinition, Color>();
        private readonly Dictionary<IBuildingDefinition, BuildingArt> _art = new Dictionary<IBuildingDefinition, BuildingArt>();

        public IReadOnlyList<IBuildingDefinition> Buildings => _buildings;

        public FakeBuildingCatalog Add(IBuildingDefinition definition, string name, Color color)
        {
            _buildings.Add(definition);
            _names.Add(definition, name);
            _colors.Add(definition, color);
            return this;
        }

        public FakeBuildingCatalog WithArt(IBuildingDefinition definition, BuildingArt art)
        {
            _art[definition] = art;
            return this;
        }

        public string GetDisplayName(IBuildingDefinition definition)
        {
            return _names[definition];
        }

        public Color GetPlaceholderColor(IBuildingDefinition definition)
        {
            return _colors[definition];
        }

        public BuildingArt GetArt(IBuildingDefinition definition)
        {
            // Same contract as the real catalog: a building it does not know is an error.
            _ = _names[definition];
            return _art.TryGetValue(definition, out BuildingArt art) ? art : BuildingArt.None;
        }
    }
}
