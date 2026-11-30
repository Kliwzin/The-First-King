using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Everything the battle board needs to draw one troop: where, which side (the color) and its label.
    /// </summary>
    public readonly struct UnitMarker
    {
        public UnitMarker(GridPosition position, BattleSide side, string label)
        {
            Position = position;
            Side = side;
            Label = label;
        }

        public GridPosition Position { get; }

        public BattleSide Side { get; }

        public string Label { get; }

        public override string ToString()
        {
            return $"{Label} ({Side}) at {Position}";
        }
    }
}
