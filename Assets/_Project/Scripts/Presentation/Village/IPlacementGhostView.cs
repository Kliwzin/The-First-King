using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The "ghost" that previews where a building would be placed: green when it can, red when it cannot.
    /// </summary>
    public interface IPlacementGhostView
    {
        void ShowGhost(GridPosition origin, Footprint footprint, bool isValid);

        void HideGhost();
    }
}
