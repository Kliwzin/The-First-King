using System.Collections.Generic;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records the grid size, the last marker shown for each id and every collection played.
    /// </summary>
    internal sealed class FakeVillageBoardView : IVillageBoardView
    {
        private readonly Dictionary<int, BuildingMarker> _markers = new Dictionary<int, BuildingMarker>();
        private readonly List<(int Id, IReadOnlyList<Sprite> Frames)> _collects = new List<(int Id, IReadOnlyList<Sprite> Frames)>();

        public int GridWidth { get; private set; }

        public int GridHeight { get; private set; }

        public IReadOnlyDictionary<int, BuildingMarker> Markers => _markers;

        public int ShowBuildingCallCount { get; private set; }

        /// <summary>Each collection asked, in order: the marker's id and the frames.</summary>
        public IReadOnlyList<(int Id, IReadOnlyList<Sprite> Frames)> Collects => _collects;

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

        public void PlayCollect(int id, IReadOnlyList<Sprite> frames)
        {
            _collects.Add((id, frames));
        }
    }
}
