using System;
using System.Collections.Generic;
using TheFirstKing.Presentation.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: keeps the last markers drawn, counts the draws and lets the test click a region.
    /// </summary>
    internal sealed class FakeRegionMapView : IRegionMapView
    {
        public event Action<int> RegionClicked;

        public IReadOnlyList<RegionMarker> Markers { get; private set; }

        public int ShowCount { get; private set; }

        public void ShowRegions(IReadOnlyList<RegionMarker> markers)
        {
            Markers = markers;
            ShowCount++;
        }

        public void Click(int index)
        {
            RegionClicked?.Invoke(index);
        }
    }
}
