using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using TheFirstKing.Domain.Buildings;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The art of one kind of building: the frames of each level's standing loop (one frame = it stands still), the
    /// picture of a copy being built and the collection played when it produces. Empty slots are skipped here;
    /// <see cref="GetFrames"/> applies the <see cref="BuildingSpritePicker"/> rule.
    /// </summary>
    public readonly struct BuildingArt
    {
        private static readonly IReadOnlyList<Sprite> NoFrames = Array.AsReadOnly(Array.Empty<Sprite>());

        // One element per level; null = the level has no picture of its own.
        private readonly IReadOnlyList<Sprite>[] _levelFrames;
        private readonly IReadOnlyList<Sprite> _underConstructionFrames;
        private readonly IReadOnlyList<Sprite> _collectFrames;

        /// <summary>A building with no collection animation.</summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="levelFrames"/> is null.</exception>
        public BuildingArt(IReadOnlyList<IReadOnlyList<Sprite>> levelFrames, Sprite underConstructionSprite)
            : this(levelFrames, underConstructionSprite, NoFrames)
        {
        }

        /// <param name="levelFrames">One element per level (element 0 = level 1); an element may be null or empty.</param>
        /// <param name="underConstructionSprite">The picture of a copy being built; may be empty.</param>
        /// <param name="collectFrames">The collection, in order; empty = none. Empty slots are skipped.</param>
        /// <exception cref="ArgumentNullException">Thrown when a list is null.</exception>
        public BuildingArt(IReadOnlyList<IReadOnlyList<Sprite>> levelFrames, Sprite underConstructionSprite, IReadOnlyList<Sprite> collectFrames)
        {
            if (collectFrames == null)
            {
                throw new ArgumentNullException(nameof(collectFrames));
            }

            if (levelFrames == null)
            {
                throw new ArgumentNullException(nameof(levelFrames));
            }

            _levelFrames = new IReadOnlyList<Sprite>[levelFrames.Count];
            for (int i = 0; i < levelFrames.Count; i++)
            {
                IReadOnlyList<Sprite> frames = WithoutEmptySlots(levelFrames[i]);
                _levelFrames[i] = frames.Count == 0 ? null : frames;
            }

            // Unity's own null check: an empty Inspector slot becomes a plain null, which the picker understands.
            UnderConstructionSprite = underConstructionSprite == null ? null : underConstructionSprite;
            _underConstructionFrames = UnderConstructionSprite == null ? null : Array.AsReadOnly(new[] { UnderConstructionSprite });
            _collectFrames = WithoutEmptySlots(collectFrames);
        }

        /// <summary>No art at all: the placeholder for every level and status.</summary>
        public static BuildingArt None => new BuildingArt(Array.Empty<IReadOnlyList<Sprite>>(), null);

        public Sprite UnderConstructionSprite { get; }

        /// <summary>The collection played once when a copy produces (full, collecting, empty); empty = none.</summary>
        public IReadOnlyList<Sprite> CollectFrames => _collectFrames ?? NoFrames;

        /// <summary>
        /// The frames of a building at this level and status (frame 0 first; one = it stands still), or an empty list
        /// for the placeholder. A copy being built has one frame: the construction picture.
        /// </summary>
        public IReadOnlyList<Sprite> GetFrames(int level, BuildingStatus status)
        {
            IReadOnlyList<Sprite> frames = BuildingSpritePicker.Pick(
                _levelFrames ?? Array.Empty<IReadOnlyList<Sprite>>(), _underConstructionFrames, level, status);
            return frames ?? NoFrames;
        }

        /// <summary>The picture of a building at this level and status (its first frame), or null for the placeholder.</summary>
        public Sprite GetSprite(int level, BuildingStatus status)
        {
            IReadOnlyList<Sprite> frames = GetFrames(level, status);
            return frames.Count == 0 ? null : frames[0];
        }

        /// <summary>The sprite of the placement ghost: the building as it will be once built (level 1, first frame).</summary>
        public Sprite GhostSprite => GetSprite(Building.FirstLevel, BuildingStatus.Ready);

        private static IReadOnlyList<Sprite> WithoutEmptySlots(IReadOnlyList<Sprite> sprites)
        {
            var frames = new List<Sprite>();
            if (sprites != null)
            {
                foreach (Sprite sprite in sprites)
                {
                    // Unity's own null check: an empty Inspector slot is not a plain C# null.
                    if (sprite != null)
                    {
                        frames.Add(sprite);
                    }
                }
            }

            return new ReadOnlyCollection<Sprite>(frames);
        }
    }
}
