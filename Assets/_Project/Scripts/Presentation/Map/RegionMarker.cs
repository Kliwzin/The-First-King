using TheFirstKing.Domain.Map;
using UnityEngine;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// What the map view draws for one region: its name, how it stands for the player and where it sits.
    /// The view picks the colour from the status.
    /// </summary>
    public readonly struct RegionMarker
    {
        public RegionMarker(string label, RegionStatus status, Vector2 position)
        {
            Label = label;
            Status = status;
            Position = position;
        }

        public string Label { get; }

        public RegionStatus Status { get; }

        /// <summary>Centre of the region, in reference pixels from the centre of the map area.</summary>
        public Vector2 Position { get; }
    }
}
