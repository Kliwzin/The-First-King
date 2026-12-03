using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The "ghost" that previews where a building would be placed: green when it can, red when it cannot,
    /// drawn with the building's picture when it has one.
    /// </summary>
    public interface IPlacementGhostView
    {
        /// <param name="origin">Bottom-left cell of the building.</param>
        /// <param name="footprint">Its size in tiles.</param>
        /// <param name="sprite">The building's level-1 sprite, or null for a plain square.</param>
        /// <param name="isValid">Whether it can be placed there (green) or not (red).</param>
        void ShowGhost(GridPosition origin, Footprint footprint, Sprite sprite, bool isValid);

        void HideGhost();
    }
}
