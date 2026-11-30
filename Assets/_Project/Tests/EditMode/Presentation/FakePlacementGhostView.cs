using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records the last state of the placement ghost.
    /// </summary>
    internal sealed class FakePlacementGhostView : IPlacementGhostView
    {
        public bool IsVisible { get; private set; }

        public GridPosition Origin { get; private set; }

        public Footprint Footprint { get; private set; }

        public bool IsValid { get; private set; }

        public void ShowGhost(GridPosition origin, Footprint footprint, bool isValid)
        {
            IsVisible = true;
            Origin = origin;
            Footprint = footprint;
            IsValid = isValid;
        }

        public void HideGhost()
        {
            IsVisible = false;
        }
    }
}
