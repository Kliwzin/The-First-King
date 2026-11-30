using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Everything the board needs to draw one building: where, how big, what it says and how it looks.
    /// </summary>
    public readonly struct BuildingMarker
    {
        public BuildingMarker(GridPosition origin, Footprint footprint, string label, Color color, bool isUnderWork)
        {
            Origin = origin;
            Footprint = footprint;
            Label = label;
            Color = color;
            IsUnderWork = isUnderWork;
        }

        public GridPosition Origin { get; }

        public Footprint Footprint { get; }

        public string Label { get; }

        public Color Color { get; }

        /// <summary><c>true</c> while a construction or an upgrade is going on (drawn as "obra").</summary>
        public bool IsUnderWork { get; }
    }
}
