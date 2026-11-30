using System;
using System.Collections.Generic;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// The map of the regions: one clickable placeholder per region, coloured by its status.
    /// Regions are identified by index, in the order of the markers.
    /// </summary>
    public interface IRegionMapView
    {
        /// <summary>Raised when the player clicks a region. The argument is its index.</summary>
        event Action<int> RegionClicked;

        /// <summary>
        /// Draws every region. The first call creates the placeholders; later calls update them
        /// and must pass the same number of markers.
        /// </summary>
        void ShowRegions(IReadOnlyList<RegionMarker> markers);
    }
}
