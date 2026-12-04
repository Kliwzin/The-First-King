using System;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>Hand-written fake: lets the test report a click on a red ghost.</summary>
    internal sealed class FakePlacementFeedback : IPlacementFeedback
    {
        public event Action PlacementRejected;

        public void Reject()
        {
            PlacementRejected?.Invoke();
        }
    }
}
