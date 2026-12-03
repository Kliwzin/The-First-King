using System.Collections.Generic;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// What the board presenter needs from the screen: draw the grid and the buildings, and play a building's
    /// collection.
    /// </summary>
    public interface IVillageBoardView
    {
        void ShowGrid(int width, int height);

        /// <summary>Draws a building, or redraws it when <paramref name="id"/> was shown before.</summary>
        void ShowBuilding(int id, BuildingMarker marker);

        /// <summary>
        /// Plays these frames once over the building shown as <paramref name="id"/>, then goes back to its marker.
        /// Only while the board is on the screen: a collection is news of the moment, not something to see later.
        /// </summary>
        void PlayCollect(int id, IReadOnlyList<Sprite> frames);
    }
}
