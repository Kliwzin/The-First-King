using System;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Pointer input on the village grid, already converted to cells.
    /// </summary>
    public interface IVillagePointer
    {
        /// <summary>Raised when the pointer moves onto a different cell.</summary>
        event Action<GridPosition> CellHovered;

        /// <summary>Raised when the pointer leaves the grid (or moves onto a panel over it).</summary>
        event Action PointerExited;

        /// <summary>Raised on a left click on a cell.</summary>
        event Action<GridPosition> CellClicked;

        /// <summary>Raised on a right click on the grid or when ESC is pressed.</summary>
        event Action CancelRequested;
    }
}
