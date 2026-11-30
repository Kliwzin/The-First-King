using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: a building catalog filled by each test.
    /// </summary>
    internal sealed class FakeBuildingCatalog : IBuildingCatalog
    {
        private readonly List<IBuildingDefinition> _buildings = new List<IBuildingDefinition>();
        private readonly Dictionary<IBuildingDefinition, string> _names = new Dictionary<IBuildingDefinition, string>();
        private readonly Dictionary<IBuildingDefinition, Color> _colors = new Dictionary<IBuildingDefinition, Color>();

        public IReadOnlyList<IBuildingDefinition> Buildings => _buildings;

        public FakeBuildingCatalog Add(IBuildingDefinition definition, string name, Color color)
        {
            _buildings.Add(definition);
            _names.Add(definition, name);
            _colors.Add(definition, color);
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
    }
}
