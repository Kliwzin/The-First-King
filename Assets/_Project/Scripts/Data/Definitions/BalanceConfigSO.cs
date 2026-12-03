using System;
using System.Collections.Generic;
using TheFirstKing.Data.Common;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Game;
using TheFirstKing.Domain.Village;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// Global balance numbers (doc 03). A single asset lives in Content/Balance.
    /// Each group of settings is exposed through its own small domain interface,
    /// so every consumer depends only on the numbers it actually uses.
    /// </summary>
    [CreateAssetMenu(fileName = "BalanceConfig", menuName = "The First King/Balance Config")]
    public sealed class BalanceConfigSO : ScriptableObject, ICampaignSettings, IVillageSettings, IBuildingCostSettings, IBattleSettings, IEnemyGrowthSettings
    {
        [Header("Campaign")]
        [Tooltip("Number of playable days.")]
        [SerializeField, Min(1)] private int _totalDays;

        [Header("Starting state")]
        [Tooltip("One entry per resource. A resource left out starts at 0.")]
        [SerializeField] private ResourceAmountEntry[] _startingResources = Array.Empty<ResourceAmountEntry>();

        [Tooltip("Buildings the village starts with: finished, at level 1 and free.")]
        [SerializeField] private StartingBuildingEntry[] _startingBuildings = Array.Empty<StartingBuildingEntry>();

        [Tooltip("Troops in the reserve at the start.")]
        [SerializeField] private UnitCountEntry[] _startingUnits = Array.Empty<UnitCountEntry>();

        [Tooltip("Troops the barracks can train from the start. Conquered regions unlock the others.")]
        [SerializeField] private UnitDefinitionSO[] _unlockedUnits = Array.Empty<UnitDefinitionSO>();

        [Tooltip("The region the player owns on day 1, where the village is (Guimarães).")]
        [SerializeField] private RegionDefinitionSO _startingRegion;

        [Header("Village")]
        [Tooltip("Columns of the village grid.")]
        [SerializeField, Min(1)] private int _villageWidth;

        [Tooltip("Rows of the village grid.")]
        [SerializeField, Min(1)] private int _villageHeight;

        [Header("Building prices")]
        [Tooltip("Percent of the base cost added for each copy of the same kind that already exists.")]
        [SerializeField, Min(0)] private int _copyCostIncreasePercent;

        [Tooltip("Multiplier of the base cost for each upgrade. Element 0 = upgrade to level 2, element 1 = to level 3.")]
        [SerializeField] private int[] _upgradeCostMultipliers = Array.Empty<int>();

        [Header("Battle")]
        [Tooltip("Columns of the battle grid.")]
        [SerializeField, Min(1)] private int _battleGridWidth;

        [Tooltip("Rows of the battle grid.")]
        [SerializeField, Min(1)] private int _battleGridHeight;

        [Tooltip("Ticks before time is up. Time up = defeat of the attacker.")]
        [SerializeField, Min(1)] private int _battleTickLimit;

        [Tooltip("Columns on the left where the player deploys (3 = columns 0 to 2).")]
        [SerializeField, Min(1)] private int _attackerDeployColumns;

        [Tooltip("Columns on the right that hold the garrison (3 = columns 7 to 9 on a 10-column grid).")]
        [SerializeField, Min(1)] private int _defenderDeployColumns;

        [Tooltip("Real seconds per battle tick at normal speed. The 2x speed halves it.")]
        [SerializeField, Min(0.01f)] private float _battleTickSeconds;

        // The initial value is what an existing asset gets when it is opened: a single speed, so the speed button
        // stays hidden until the GDD §4 speeds (1, 2) are typed in the Inspector.
        [Tooltip("Speeds the speed button of a battle goes through, in order (1 = normal, 2 = twice as fast). " +
                 "Element 0 is the speed of the first battle. With a single element, the button is hidden.")]
        [SerializeField] private int[] _battleSpeeds = { 1 };

        // The initial values below are what an existing asset gets when it is opened: no growth at all
        // (0% and 0 times), so nothing changes until the doc 03 numbers are typed in the Inspector.
        [Header("Enemy growth")]
        [Tooltip("Days between two growths, counted from day 1 (10 = on entering days 11, 21, 31...).")]
        [SerializeField, Min(1)] private int _enemyGrowthIntervalDays = 1;

        [Tooltip("Health and damage the garrisons gain at each growth, in percent of their base (10 = +10%). Cumulative over the base.")]
        [SerializeField, Min(0)] private int _enemyGrowthPercent;

        [Tooltip("How many times the garrisons can grow (5 with 10% = at most +50%). 0 = never.")]
        [SerializeField, Min(0)] private int _enemyGrowthMaxCount;

        /// <inheritdoc />
        public int TotalDays => _totalDays;

        /// <inheritdoc />
        public IReadOnlyList<ResourceAmount> StartingResources
        {
            get
            {
                // Built on every read so edits made in the Inspector are always picked up.
                // It is read once per game session, so the allocation does not matter.
                return ResourceAmountEntry.ToDomain(_startingResources);
            }
        }

        public IReadOnlyList<StartingBuildingEntry> StartingBuildings => _startingBuildings;

        public IReadOnlyList<UnitCountEntry> StartingUnits => _startingUnits;

        public IReadOnlyList<UnitDefinitionSO> UnlockedUnits => _unlockedUnits;

        public RegionDefinitionSO StartingRegion => _startingRegion;

        /// <inheritdoc />
        public int VillageWidth => _villageWidth;

        /// <inheritdoc />
        public int VillageHeight => _villageHeight;

        /// <inheritdoc />
        public int CopyCostIncreasePercent => _copyCostIncreasePercent;

        /// <inheritdoc />
        public int GetUpgradeCostMultiplier(int targetLevel)
        {
            // Element 0 is the first upgrade, to the level after Building.FirstLevel.
            int index = targetLevel - (Building.FirstLevel + 1);
            if (index < 0 || index >= _upgradeCostMultipliers.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(targetLevel), targetLevel, $"'{name}' has no upgrade cost multiplier for level {targetLevel}.");
            }

            return _upgradeCostMultipliers[index];
        }

        /// <inheritdoc />
        public int BattleGridWidth => _battleGridWidth;

        /// <inheritdoc />
        public int BattleGridHeight => _battleGridHeight;

        /// <inheritdoc />
        public int BattleTickLimit => _battleTickLimit;

        /// <inheritdoc />
        public int AttackerDeployColumns => _attackerDeployColumns;

        /// <inheritdoc />
        public int DefenderDeployColumns => _defenderDeployColumns;

        /// <summary>
        /// Real seconds per tick at normal speed, used by the battle runner on the screen.
        /// The domain counts ticks and never needs seconds, so this stays outside <see cref="IBattleSettings"/>.
        /// </summary>
        public float BattleTickSeconds => _battleTickSeconds;

        /// <summary>
        /// Speed multipliers of the battle (1x/2x — GDD §4), in the order the speed button goes through them.
        /// Screen time, like <see cref="BattleTickSeconds"/>: outside <see cref="IBattleSettings"/>.
        /// </summary>
        public IReadOnlyList<int> BattleSpeeds => _battleSpeeds;

        /// <inheritdoc />
        public int EnemyGrowthIntervalDays => _enemyGrowthIntervalDays;

        /// <inheritdoc />
        public int EnemyGrowthPercent => _enemyGrowthPercent;

        /// <inheritdoc />
        public int EnemyGrowthMaxCount => _enemyGrowthMaxCount;
    }
}
