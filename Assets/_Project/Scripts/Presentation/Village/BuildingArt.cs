using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The sprites of one kind of building: one per level and one for a copy being built.
    /// Empty slots are plain C# nulls here; <see cref="GetSprite"/> applies the <see cref="BuildingSpritePicker"/> rule.
    /// </summary>
    public readonly struct BuildingArt
    {
        private readonly Sprite[] _levelSprites;

        public BuildingArt(IReadOnlyList<Sprite> levelSprites, Sprite underConstructionSprite)
        {
            if (levelSprites == null)
            {
                throw new ArgumentNullException(nameof(levelSprites));
            }

            // Unity's own null check: an empty Inspector slot becomes a plain null, which the picker understands.
            _levelSprites = new Sprite[levelSprites.Count];
            for (int i = 0; i < levelSprites.Count; i++)
            {
                _levelSprites[i] = levelSprites[i] == null ? null : levelSprites[i];
            }

            UnderConstructionSprite = underConstructionSprite == null ? null : underConstructionSprite;
        }

        /// <summary>No art at all: the placeholder for every level and status.</summary>
        public static BuildingArt None => new BuildingArt(Array.Empty<Sprite>(), null);

        public Sprite UnderConstructionSprite { get; }

        /// <summary>The sprite of a building at this level and status, or null for the placeholder.</summary>
        public Sprite GetSprite(int level, BuildingStatus status)
        {
            return BuildingSpritePicker.Pick(_levelSprites ?? Array.Empty<Sprite>(), UnderConstructionSprite, level, status);
        }

        /// <summary>The sprite of the placement ghost: the building as it will be once built (level 1).</summary>
        public Sprite GhostSprite => GetSprite(Building.FirstLevel, BuildingStatus.Ready);
    }
}
