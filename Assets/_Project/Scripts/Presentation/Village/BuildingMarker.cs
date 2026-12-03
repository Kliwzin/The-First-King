using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Everything the board needs to draw one building: where, how big, what it says and how it looks.
    /// With no frames the board draws the placeholder square in <see cref="Color"/>; with two or more it plays them
    /// in a loop (the standing animation).
    /// </summary>
    public readonly struct BuildingMarker
    {
        private static readonly IReadOnlyList<Sprite> NoFrames = Array.AsReadOnly(Array.Empty<Sprite>());

        private readonly IReadOnlyList<Sprite> _frames;

        /// <summary>A building with no art: the placeholder square.</summary>
        public BuildingMarker(GridPosition origin, Footprint footprint, string label, Color color, bool isUnderWork)
            : this(origin, footprint, label, color, isUnderWork, NoFrames)
        {
        }

        /// <param name="origin">Bottom-left cell of the building.</param>
        /// <param name="footprint">Its size in tiles.</param>
        /// <param name="label">The text under (or over) it.</param>
        /// <param name="color">Colour of the placeholder square.</param>
        /// <param name="isUnderWork"><c>true</c> while a construction or an upgrade is going on.</param>
        /// <param name="frames">Its standing loop (frame 0 = its picture); empty = placeholder. No empty slots.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="frames"/> is null.</exception>
        public BuildingMarker(GridPosition origin, Footprint footprint, string label, Color color, bool isUnderWork, IReadOnlyList<Sprite> frames)
        {
            Origin = origin;
            Footprint = footprint;
            Label = label;
            Color = color;
            IsUnderWork = isUnderWork;
            _frames = frames ?? throw new ArgumentNullException(nameof(frames));
        }

        public GridPosition Origin { get; }

        public Footprint Footprint { get; }

        public string Label { get; }

        /// <summary>Colour of the placeholder square (used only without a sprite).</summary>
        public Color Color { get; }

        /// <summary><c>true</c> while a construction or an upgrade is going on (drawn faded).</summary>
        public bool IsUnderWork { get; }

        /// <summary>The standing loop, frame 0 first; empty for the placeholder.</summary>
        public IReadOnlyList<Sprite> Frames => _frames ?? NoFrames;

        /// <summary>The building's picture (frame 0), or a plain C# null for the placeholder.</summary>
        public Sprite Sprite => HasSprite ? Frames[0] : null;

        public bool HasSprite => Frames.Count > 0;
    }
}
