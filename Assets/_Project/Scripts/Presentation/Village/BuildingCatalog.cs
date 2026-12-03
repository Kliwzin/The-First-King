using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Buildings;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Building catalog made from the definition assets listed in the Composition Root.
    /// </summary>
    public sealed class BuildingCatalog : IBuildingCatalog
    {
        private readonly BuildingDefinitionSO[] _definitions;

        public BuildingCatalog(IEnumerable<BuildingDefinitionSO> definitions)
        {
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            _definitions = definitions.ToArray();
            for (int i = 0; i < _definitions.Length; i++)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null.
                if (_definitions[i] == null)
                {
                    throw new ArgumentException($"Building catalog element {i} is empty.", nameof(definitions));
                }
            }

            Buildings = Array.AsReadOnly(_definitions);
        }

        public IReadOnlyList<IBuildingDefinition> Buildings { get; }

        public string GetDisplayName(IBuildingDefinition definition)
        {
            return Find(definition).DisplayName;
        }

        public Color GetPlaceholderColor(IBuildingDefinition definition)
        {
            return Find(definition).PlaceholderColor;
        }

        public BuildingArt GetArt(IBuildingDefinition definition)
        {
            BuildingDefinitionSO asset = Find(definition);
            return new BuildingArt(asset.LevelFrames, asset.UnderConstructionSprite, asset.CollectFrames);
        }

        private BuildingDefinitionSO Find(IBuildingDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            foreach (BuildingDefinitionSO candidate in _definitions)
            {
                if (ReferenceEquals(candidate, definition))
                {
                    return candidate;
                }
            }

            throw new ArgumentException($"Building '{definition}' is not in the building catalog (GameInstaller → Buildings).", nameof(definition));
        }
    }
}
