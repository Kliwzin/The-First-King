using TheFirstKing.Domain.Map;
using UnityEngine;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// What the map view draws for one region: its name, how it stands for the player and where it sits —
    /// on the placeholder layout (<see cref="Position"/>) and on the map picture (<see cref="MapPixel"/>).
    /// The view picks the colour or the marker from <see cref="Kind"/>.
    /// </summary>
    public readonly struct RegionMarker
    {
        public RegionMarker(string label, RegionStatus status, Vector2 position)
            : this(label, status, position, Vector2Int.zero, false)
        {
        }

        public RegionMarker(string label, RegionStatus status, Vector2 position, Vector2Int mapPixel, bool isVillage)
        {
            Label = label;
            Status = status;
            Position = position;
            MapPixel = mapPixel;
            IsVillage = isVillage;
        }

        public string Label { get; }

        public RegionStatus Status { get; }

        /// <summary>Centre of the region's placeholder, in reference pixels from the centre of the map area.</summary>
        public Vector2 Position { get; }

        /// <summary>Pixel of the map picture where the region stands, from the top-left corner of the picture.</summary>
        public Vector2Int MapPixel { get; }

        /// <summary>True for the region with the village (clicking it opens the village).</summary>
        public bool IsVillage { get; }

        /// <summary>The marker to draw: the village first, then by status.</summary>
        public MapMarkerKind Kind
        {
            get
            {
                if (IsVillage)
                {
                    return MapMarkerKind.Village;
                }

                switch (Status)
                {
                    case RegionStatus.Owned:
                        return MapMarkerKind.Owned;
                    case RegionStatus.Attackable:
                        return MapMarkerKind.Attackable;
                    default:
                        return MapMarkerKind.Locked;
                }
            }
        }
    }
}
