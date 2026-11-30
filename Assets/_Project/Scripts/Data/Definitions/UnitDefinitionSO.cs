using System;
using TheFirstKing.Data.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// One kind of troop (doc 03). The asset itself is the troop's type.
    /// For now it only has the training cost (T40); the combat stats join on Day 3.
    /// The name is for the screen and stays outside <see cref="IUnitDefinition"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "UnitDefinition", menuName = "The First King/Unit Definition")]
    public sealed class UnitDefinitionSO : ScriptableObject, IUnitDefinition
    {
        [Header("Display")]
        [Tooltip("Name shown to the player.")]
        [SerializeField] private string _displayName;

        [Header("Training")]
        [Tooltip("Price of one troop at the barracks.")]
        [SerializeField] private ResourceAmountEntry[] _trainingCost = Array.Empty<ResourceAmountEntry>();

        public string DisplayName => _displayName;

        /// <inheritdoc />
        public ResourceCost TrainingCost => new ResourceCost(ResourceAmountEntry.ToDomain(_trainingCost));
    }
}
