using System;
using System.Collections.Generic;
using TheFirstKing.Data.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Game;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// Global balance numbers (doc 03). A single asset lives in Content/Balance.
    /// Each group of settings is exposed through its own small domain interface,
    /// so every consumer depends only on the numbers it actually uses.
    /// </summary>
    [CreateAssetMenu(fileName = "BalanceConfig", menuName = "The First King/Balance Config")]
    public sealed class BalanceConfigSO : ScriptableObject, ICampaignSettings
    {
        [Header("Campaign")]
        [Tooltip("Number of playable days.")]
        [SerializeField, Min(1)] private int _totalDays;

        [Header("Starting state")]
        [Tooltip("One entry per resource. A resource left out starts at 0.")]
        [SerializeField] private ResourceAmountEntry[] _startingResources = Array.Empty<ResourceAmountEntry>();

        /// <inheritdoc />
        public int TotalDays => _totalDays;

        /// <inheritdoc />
        public IReadOnlyList<ResourceAmount> StartingResources
        {
            get
            {
                // Built on every read so edits made in the Inspector are always picked up.
                // It is read once per game session, so the allocation does not matter.
                ResourceAmount[] amounts = new ResourceAmount[_startingResources.Length];
                for (int i = 0; i < _startingResources.Length; i++)
                {
                    amounts[i] = _startingResources[i].ToDomain();
                }

                return amounts;
            }
        }
    }
}
