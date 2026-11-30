using System.Collections.Generic;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The battle grid on the screen: tiles painted by zone and one marker per troop.
    /// </summary>
    public interface IBattleBoardView
    {
        void ShowGrid(int width, int height);

        void ShowTile(GridPosition cell, BattleTileKind kind);

        /// <summary>
        /// Shows exactly these troops, in this order, and hides any other marker.
        /// </summary>
        void ShowUnits(IReadOnlyList<UnitMarker> units);
    }
}
