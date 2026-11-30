using System;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Pointer input on the battle grid during the deploy, plus the highlight of the tile a dragged troop
    /// would land on. Positions are screen positions of the pointer.
    /// </summary>
    public interface IBattleBoardPointer
    {
        /// <summary>Raised when a left-button drag starts on the grid. The argument is the cell under the pointer.</summary>
        event Action<GridPosition> DragStarted;

        event Action<Vector2> Dragged;

        event Action<Vector2> DragEnded;

        event Action<GridPosition> CellRightClicked;

        /// <summary>
        /// Converts a screen position into a cell of the grid.
        /// </summary>
        /// <returns><c>false</c> when the position is outside the grid.</returns>
        bool TryGetCellAt(Vector2 screenPosition, out GridPosition cell);

        void ShowDropTarget(GridPosition cell, bool isValid);

        void HideDropTarget();
    }
}
