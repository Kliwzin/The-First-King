using System.Collections.Generic;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The battle grid on the screen: tiles painted by zone and one marker per troop.
    /// </summary>
    public interface IBattleBoardView
    {
        /// <summary>
        /// Starts a new drawing of the tiles: every tile shown before is forgotten, and the next
        /// <see cref="ShowTile"/> calls paint the grid again (the deploy zones, then the open field of the battle).
        /// </summary>
        void ShowGrid(int width, int height);

        void ShowTile(GridPosition cell, BattleTileKind kind);

        /// <summary>
        /// Shows exactly these troops, in this order, and hides any other marker.
        /// </summary>
        void ShowUnits(IReadOnlyList<UnitMarker> units);
    }
}
