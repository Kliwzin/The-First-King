using System;
using TheFirstKing.Domain.Map;
using UnityEngine;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// What the screen shows about each region and the domain does not need:
    /// its name, the text of its reward and where it sits on the map (placeholder layout and map picture).
    /// </summary>
    public interface IRegionCatalog
    {
        /// <exception cref="ArgumentException">Thrown when the region is not in the catalog.</exception>
        string GetDisplayName(IRegionDefinition region);

        /// <summary>The reward as shown to the player. Empty when the region gives nothing.</summary>
        /// <exception cref="ArgumentException">Thrown when the region is not in the catalog.</exception>
        string GetRewardText(IRegionDefinition region);

        /// <summary>Centre of the region on the map, in reference pixels from the centre of the map area.</summary>
        /// <exception cref="ArgumentException">Thrown when the region is not in the catalog.</exception>
        Vector2 GetMapPosition(IRegionDefinition region);

        /// <summary>Pixel of the map picture where the region stands, from the top-left corner of the picture.</summary>
        /// <exception cref="ArgumentException">Thrown when the region is not in the catalog.</exception>
        Vector2Int GetMapPixel(IRegionDefinition region);
    }
}
