using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Buildings
{
    /// <summary>
    /// A building placed in the village: its kind, where it stands, its current level
    /// and whether construction work on it is still going on.
    /// </summary>
    /// <remarks>
    /// Every construction work (a new building or an upgrade) finishes when the next day starts.
    /// The building only knows its own state: paying for the work and finishing it on the
    /// right day are the jobs of the construction service and the construction phase.
    /// </remarks>
    public sealed class Building
    {
        /// <summary>
        /// The level of a newly built building.
        /// </summary>
        public const int FirstLevel = 1;

        private Building(IBuildingDefinition definition, GridPosition origin, BuildingStatus status)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Origin = origin;
            Level = FirstLevel;
            Status = status;
        }

        /// <summary>
        /// Raised after the status or the level changes. The argument is this building.
        /// </summary>
        public event Action<Building> Changed;

        /// <summary>
        /// The kind of building.
        /// </summary>
        public IBuildingDefinition Definition { get; }

        /// <summary>
        /// The bottom-left cell the building occupies on the village grid.
        /// </summary>
        public GridPosition Origin { get; }

        /// <summary>
        /// The current level, from <see cref="FirstLevel"/> to the definition's maximum level.
        /// During an upgrade it is still the level before the upgrade.
        /// </summary>
        public int Level { get; private set; }

        /// <summary>
        /// Whether the building is working or has construction work going on.
        /// </summary>
        public BuildingStatus Status { get; private set; }

        /// <summary>
        /// <c>true</c> when the building is finished and no work is going on.
        /// Only ready buildings produce resources or train troops.
        /// </summary>
        public bool IsReady => Status == BuildingStatus.Ready;

        /// <summary>
        /// <c>true</c> when the building cannot be upgraded any further.
        /// </summary>
        public bool IsMaxLevel => Level >= Definition.MaxLevel;

        /// <summary>
        /// <c>true</c> when an upgrade can start now: the building is ready and below its maximum level.
        /// </summary>
        public bool CanStartUpgrade => IsReady && !IsMaxLevel;

        /// <summary>
        /// What this building produces per day at its current level.
        /// </summary>
        public IReadOnlyList<ResourceAmount> DailyProduction => Definition.GetDailyProduction(Level);

        /// <summary>
        /// How many troops this building trains per day at its current level.
        /// </summary>
        public int DailyTrainingCapacity => Definition.GetDailyTrainingCapacity(Level);

        /// <summary>
        /// Tells whether the building stands on a cell of the village grid.
        /// </summary>
        /// <param name="cell">The cell to check.</param>
        /// <returns><c>true</c> when the cell is part of the building's area.</returns>
        public bool Occupies(GridPosition cell)
        {
            return Definition.Footprint.Covers(Origin, cell);
        }

        /// <summary>
        /// Creates a finished building at <see cref="FirstLevel"/>, such as the buildings the village starts with.
        /// </summary>
        /// <param name="definition">The kind of building.</param>
        /// <param name="origin">The bottom-left cell it occupies on the village grid.</param>
        /// <returns>A building with status <see cref="BuildingStatus.Ready"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        public static Building CreateReady(IBuildingDefinition definition, GridPosition origin)
        {
            return new Building(definition, origin, BuildingStatus.Ready);
        }

        /// <summary>
        /// Creates a building at <see cref="FirstLevel"/> whose construction has just started.
        /// </summary>
        /// <param name="definition">The kind of building.</param>
        /// <param name="origin">The bottom-left cell it occupies on the village grid.</param>
        /// <returns>A building with status <see cref="BuildingStatus.UnderConstruction"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        public static Building CreateUnderConstruction(IBuildingDefinition definition, GridPosition origin)
        {
            return new Building(definition, origin, BuildingStatus.UnderConstruction);
        }

        /// <summary>
        /// Starts an upgrade. The level only rises when the work is completed.
        /// Paying for the upgrade is the caller's responsibility.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when <see cref="CanStartUpgrade"/> is <c>false</c>.</exception>
        public void StartUpgrade()
        {
            if (!IsReady)
            {
                throw new InvalidOperationException($"The building cannot start an upgrade while its status is {Status}.");
            }

            if (IsMaxLevel)
            {
                throw new InvalidOperationException($"The building is already at its maximum level ({Definition.MaxLevel}).");
            }

            Status = BuildingStatus.Upgrading;
            Changed?.Invoke(this);
        }

        /// <summary>
        /// Finishes the construction work going on: a new building becomes ready and an
        /// upgrade raises the level by one.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the building is already ready.</exception>
        public void CompleteWork()
        {
            if (IsReady)
            {
                throw new InvalidOperationException("The building has no construction work to complete.");
            }

            if (Status == BuildingStatus.Upgrading)
            {
                Level++;
            }

            Status = BuildingStatus.Ready;
            Changed?.Invoke(this);
        }
    }
}
