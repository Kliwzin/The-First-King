using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The buildings the player can build, in menu order, plus what the screen needs to show
    /// each one. The domain definitions know only rules, so names, colours and sprites come from here.
    /// </summary>
    public interface IBuildingCatalog
    {
        IReadOnlyList<IBuildingDefinition> Buildings { get; }

        /// <exception cref="ArgumentException">Thrown when the definition is not in the catalog.</exception>
        string GetDisplayName(IBuildingDefinition definition);

        /// <exception cref="ArgumentException">Thrown when the definition is not in the catalog.</exception>
        Color GetPlaceholderColor(IBuildingDefinition definition);

        /// <summary>The building's art (frames per level, construction picture, collection); <see cref="BuildingArt.None"/> when it has none.</summary>
        /// <exception cref="ArgumentException">Thrown when the definition is not in the catalog.</exception>
        BuildingArt GetArt(IBuildingDefinition definition);
    }
}
