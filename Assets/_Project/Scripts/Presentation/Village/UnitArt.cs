using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// How a troop looks on the battle grid: the frames of its standing ("parado") loop and which way the drawing
    /// looks. Frame 0 is the standing sprite; a single frame stands still. No frames = no art yet (the board draws
    /// the placeholder).
    /// </summary>
    public readonly struct UnitArt
    {
        private static readonly IReadOnlyList<Sprite> NoFrames = Array.AsReadOnly(Array.Empty<Sprite>());

        private readonly IReadOnlyList<Sprite> _idleFrames;

        /// <param name="idleFrames">The standing loop, in order; empty Inspector slots are skipped.</param>
        /// <param name="facesLeft"><c>true</c> when the drawing looks to the left.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="idleFrames"/> is null.</exception>
        public UnitArt(IReadOnlyList<Sprite> idleFrames, bool facesLeft)
        {
            if (idleFrames == null)
            {
                throw new ArgumentNullException(nameof(idleFrames));
            }

            var frames = new List<Sprite>(idleFrames.Count);
            foreach (Sprite frame in idleFrames)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null, so nobody after this has to care.
                if (frame != null)
                {
                    frames.Add(frame);
                }
            }

            _idleFrames = new ReadOnlyCollection<Sprite>(frames);
            FacesLeft = facesLeft;
        }

        /// <summary>No art: the placeholder square.</summary>
        public static UnitArt None => new UnitArt(NoFrames, false);

        /// <summary>The standing loop, frame 0 first; empty when the troop has no art.</summary>
        public IReadOnlyList<Sprite> IdleFrames => _idleFrames ?? NoFrames;

        /// <summary>The standing sprite (frame 0), or a plain C# null when the troop has no art.</summary>
        public Sprite Sprite => HasSprite ? IdleFrames[0] : null;

        /// <summary><c>true</c> when the drawing looks to the left.</summary>
        public bool FacesLeft { get; }

        public bool HasSprite => IdleFrames.Count > 0;
    }
}
