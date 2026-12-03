using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Everything the board needs to draw one building: where, how big, what it says and how it looks.
    /// With no <see cref="Sprite"/> the board draws the placeholder square in <see cref="Color"/>.
    /// </summary>
    public readonly struct BuildingMarker
    {
        /// <summary>A building with no art: the placeholder square.</summary>
        public BuildingMarker(GridPosition origin, Footprint footprint, string label, Color color, bool isUnderWork)
            : this(origin, footprint, label, color, isUnderWork, null)
        {
        }

        public BuildingMarker(GridPosition origin, Footprint footprint, string label, Color color, bool isUnderWork, Sprite sprite)
        {
            Origin = origin;
            Footprint = footprint;
            Label = label;
            Color = color;
            IsUnderWork = isUnderWork;
            Sprite = sprite;
        }

        public GridPosition Origin { get; }

        public Footprint Footprint { get; }

        public string Label { get; }

        /// <summary>Colour of the placeholder square (used only without a sprite).</summary>
        public Color Color { get; }

        /// <summary><c>true</c> while a construction or an upgrade is going on (drawn faded).</summary>
        public bool IsUnderWork { get; }

        /// <summary>The building's sprite, or a plain C# null for the placeholder.</summary>
        public Sprite Sprite { get; }

        public bool HasSprite => !ReferenceEquals(Sprite, null);
    }
}
