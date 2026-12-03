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
        public BuildingMarker(GridPosition origin, Footprint footprint, string label, Color color, bool isFaded)
            : this(origin, footprint, label, color, isFaded, NoFrames)
        {
        }

        /// <param name="origin">Bottom-left cell of the building.</param>
        /// <param name="footprint">Its size in tiles.</param>
        /// <param name="label">The text under (or over) it.</param>
        /// <param name="color">Colour of the placeholder square.</param>
        /// <param name="isFaded"><c>true</c> when the picture stands for work going on: an upgrade (the current level's
        /// picture) or a construction without its own picture (the placeholder).</param>
        /// <param name="frames">Its standing loop (frame 0 = its picture); empty = placeholder. No empty slots.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="frames"/> is null.</exception>
        public BuildingMarker(GridPosition origin, Footprint footprint, string label, Color color, bool isFaded, IReadOnlyList<Sprite> frames)
        {
            Origin = origin;
            Footprint = footprint;
            Label = label;
            Color = color;
            IsFaded = isFaded;
            _frames = frames ?? throw new ArgumentNullException(nameof(frames));
        }

        public GridPosition Origin { get; }

        public Footprint Footprint { get; }

        public string Label { get; }

        /// <summary>Colour of the placeholder square (used only without a sprite).</summary>
        public Color Color { get; }

        /// <summary>
        /// <c>true</c> when the board draws it faded: an upgrade, or a construction drawn with the placeholder.
        /// A construction drawn with its own "under construction" picture is not faded.
        /// </summary>
        public bool IsFaded { get; }

        /// <summary>The standing loop, frame 0 first; empty for the placeholder.</summary>
        public IReadOnlyList<Sprite> Frames => _frames ?? NoFrames;

        /// <summary>The building's picture (frame 0), or a plain C# null for the placeholder.</summary>
        public Sprite Sprite => HasSprite ? Frames[0] : null;

        public bool HasSprite => Frames.Count > 0;
    }
}
