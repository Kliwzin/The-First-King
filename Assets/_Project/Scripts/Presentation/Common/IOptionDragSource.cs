using System;
using UnityEngine;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// A list of options that can be dragged out of the list, such as the troops of the reserve
    /// dragged onto the battle grid. Positions are screen positions of the pointer.
    /// </summary>
    public interface IOptionDragSource
    {
        /// <summary>Raised when the player starts dragging an option. The argument is its index.</summary>
        event Action<int> OptionDragStarted;

        event Action<Vector2> OptionDragged;

        /// <summary>Raised when the player lets go. The argument is where.</summary>
        event Action<Vector2> OptionDragEnded;
    }
}
