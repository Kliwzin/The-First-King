using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Everything the battle board needs to draw one troop: where, which side, its label and its art.
    /// With no frames the board draws the placeholder square (colour by side, short label); with two or more it
    /// plays them in a loop (the standing animation).
    /// </summary>
    /// <remarks>
    /// Two markers are equal when they show the same thing: the same frames in the same order, even in two lists.
    /// </remarks>
    public readonly struct UnitMarker : IEquatable<UnitMarker>
    {
        private static readonly IReadOnlyList<Sprite> NoFrames = Array.AsReadOnly(Array.Empty<Sprite>());

        private readonly IReadOnlyList<Sprite> _idleFrames;

        /// <summary>A troop with no art: the placeholder square.</summary>
        public UnitMarker(GridPosition position, BattleSide side, string label)
            : this(position, side, label, NoFrames, false)
        {
        }

        /// <param name="position">The troop's tile.</param>
        /// <param name="side">The troop's side.</param>
        /// <param name="label">Short name for the placeholder.</param>
        /// <param name="idleFrames">The standing loop (frame 0 = standing sprite); empty = placeholder. No empty slots.</param>
        /// <param name="flipX"><c>true</c> when the frames are mirrored to face the enemy.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="idleFrames"/> is null.</exception>
        public UnitMarker(GridPosition position, BattleSide side, string label, IReadOnlyList<Sprite> idleFrames, bool flipX)
        {
            Position = position;
            Side = side;
            Label = label;
            _idleFrames = idleFrames ?? throw new ArgumentNullException(nameof(idleFrames));
            FlipX = flipX;
        }

        public GridPosition Position { get; }

        public BattleSide Side { get; }

        public string Label { get; }

        /// <summary>The standing loop, frame 0 first; empty for the placeholder.</summary>
        public IReadOnlyList<Sprite> IdleFrames => _idleFrames ?? NoFrames;

        /// <summary>The standing sprite (frame 0), or a plain C# null for the placeholder.</summary>
        public Sprite Sprite => HasSprite ? IdleFrames[0] : null;

        /// <summary><c>true</c> when the sprite is mirrored to face the enemy.</summary>
        public bool FlipX { get; }

        public bool HasSprite => IdleFrames.Count > 0;

        public bool Equals(UnitMarker other)
        {
            if (Position != other.Position || Side != other.Side || Label != other.Label || FlipX != other.FlipX
                || IdleFrames.Count != other.IdleFrames.Count)
            {
                return false;
            }

            for (int i = 0; i < IdleFrames.Count; i++)
            {
                if (!ReferenceEquals(IdleFrames[i], other.IdleFrames[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public override bool Equals(object obj)
        {
            return obj is UnitMarker other && Equals(other);
        }

        public override int GetHashCode()
        {
            // The frames are left out: equal markers still get equal hashes, which is all a hash needs.
            return HashCode.Combine(Position, Side, Label, FlipX, IdleFrames.Count);
        }

        public static bool operator ==(UnitMarker left, UnitMarker right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(UnitMarker left, UnitMarker right)
        {
            return !left.Equals(right);
        }

        public override string ToString()
        {
            string art = HasSprite
                ? $", sprite {Sprite.name}{(IdleFrames.Count > 1 ? $" (+{IdleFrames.Count - 1} frames)" : string.Empty)}{(FlipX ? " flipped" : string.Empty)}"
                : string.Empty;
            return $"{Label} ({Side}) at {Position}{art}";
        }
    }
}
