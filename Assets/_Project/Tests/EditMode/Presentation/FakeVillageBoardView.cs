using System.Collections.Generic;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records the grid size and the last marker shown for each id.
    /// </summary>
    internal sealed class FakeVillageBoardView : IVillageBoardView
    {
        private readonly Dictionary<int, BuildingMarker> _markers = new Dictionary<int, BuildingMarker>();

        public int GridWidth { get; private set; }

        public int GridHeight { get; private set; }

        public IReadOnlyDictionary<int, BuildingMarker> Markers => _markers;

        public int ShowBuildingCallCount { get; private set; }

        public void ShowGrid(int width, int height)
        {
            GridWidth = width;
            GridHeight = height;
        }

        public void ShowBuilding(int id, BuildingMarker marker)
        {
            _markers[id] = marker;
            ShowBuildingCallCount++;
        }
    }
}
