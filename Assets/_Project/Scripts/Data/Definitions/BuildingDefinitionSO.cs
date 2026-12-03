using System;
using System.Collections.Generic;
using TheFirstKing.Data.Common;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// One kind of building (doc 03). The asset itself is the building's type (T32):
    /// a new building is a new asset, with no code change.
    /// The domain only sees <see cref="IBuildingDefinition"/>; the name, the colour and the sprites are
    /// for the screen and stay outside the interface.
    /// </summary>
    [CreateAssetMenu(fileName = "BuildingDefinition", menuName = "The First King/Building Definition")]
    public sealed class BuildingDefinitionSO : ScriptableObject, IBuildingDefinition
    {
        [Header("Display")]
        [Tooltip("Name shown to the player.")]
        [SerializeField] private string _displayName;

        [Tooltip("Colour of the placeholder square until the art arrives.")]
        [SerializeField] private Color _placeholderColor = Color.white;

        [Header("Size on the village grid (tiles)")]
        [SerializeField, Min(1)] private int _width;
        [SerializeField, Min(1)] private int _height;

        [Header("Rules")]
        [Tooltip("Cost of the first copy. Copies and upgrades are priced from it (Balance Config).")]
        [SerializeField] private ResourceAmountEntry[] _baseCost = Array.Empty<ResourceAmountEntry>();

        [Tooltip("Only one copy can exist in the village.")]
        [SerializeField] private bool _isUnique;

        [Tooltip("One element per level, starting at level 1. The number of elements is the maximum level.")]
        [SerializeField] private BuildingLevelEntry[] _levels = Array.Empty<BuildingLevelEntry>();

        // Filled by The First King → Art → Import Art Tables (Content/Tables/BuildingArt.csv).
        // The sprite of each level is in its element of Levels.
        [Header("Art")]
        [Tooltip("Sprite while a new copy is being built. Empty = placeholder square (\"Em obra\").")]
        [SerializeField] private Sprite _underConstructionSprite;

        public string DisplayName => _displayName;

        public Color PlaceholderColor => _placeholderColor;

        /// <summary>The sprite of each level (element 0 = level 1); an element may be empty.</summary>
        public IReadOnlyList<Sprite> LevelSprites
        {
            get
            {
                var sprites = new Sprite[_levels.Length];
                for (int i = 0; i < _levels.Length; i++)
                {
                    sprites[i] = _levels[i].Sprite;
                }

                return sprites;
            }
        }

        /// <summary>The sprite while a new copy is being built; may be empty.</summary>
        public Sprite UnderConstructionSprite => _underConstructionSprite;

        /// <inheritdoc />
        public Footprint Footprint => new Footprint(_width, _height);

        /// <inheritdoc />
        public ResourceCost BaseCost => new ResourceCost(ResourceAmountEntry.ToDomain(_baseCost));

        /// <inheritdoc />
        public bool IsUnique => _isUnique;

        /// <inheritdoc />
        public int MaxLevel => _levels.Length;

        /// <inheritdoc />
        public IReadOnlyList<ResourceAmount> GetDailyProduction(int level)
        {
            return GetLevel(level).DailyProduction;
        }

        /// <inheritdoc />
        public int GetDailyTrainingCapacity(int level)
        {
            return GetLevel(level).DailyTrainingCapacity;
        }

        private BuildingLevelEntry GetLevel(int level)
        {
            if (level < Building.FirstLevel || level > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, $"'{name}' has levels {Building.FirstLevel} to {MaxLevel}.");
            }

            // Element 0 is level 1.
            return _levels[level - Building.FirstLevel];
        }
    }
}
