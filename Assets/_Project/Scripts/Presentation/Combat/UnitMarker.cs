using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Everything the battle board needs to draw one troop: where, which side, its label and its art.
    /// With no <see cref="Sprite"/> the board draws the placeholder square (colour by side, short label).
    /// </summary>
    public readonly struct UnitMarker
    {
        /// <summary>A troop with no art: the placeholder square.</summary>
        public UnitMarker(GridPosition position, BattleSide side, string label)
            : this(position, side, label, null, false)
        {
        }

        public UnitMarker(GridPosition position, BattleSide side, string label, Sprite sprite, bool flipX)
        {
            Position = position;
            Side = side;
            Label = label;
            Sprite = sprite;
            FlipX = flipX;
        }

        public GridPosition Position { get; }

        public BattleSide Side { get; }

        public string Label { get; }

        /// <summary>The standing sprite, or a plain C# null for the placeholder.</summary>
        public Sprite Sprite { get; }

        /// <summary><c>true</c> when the sprite is mirrored to face the enemy.</summary>
        public bool FlipX { get; }

        public bool HasSprite => !ReferenceEquals(Sprite, null);

        public override string ToString()
        {
            string art = HasSprite ? $", sprite {Sprite.name}{(FlipX ? " flipped" : string.Empty)}" : string.Empty;
            return $"{Label} ({Side}) at {Position}{art}";
        }
    }
}
