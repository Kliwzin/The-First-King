using System;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Units;
using TheFirstKing.Domain.Village;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// Training phase of "Passar o dia": the training queue advances by the village's daily
    /// training capacity, and the troops that finish join the reserve.
    /// </summary>
    /// <remarks>
    /// The capacity is the sum of <see cref="Building.DailyTrainingCapacity"/> over the ready
    /// buildings. In practice only the barracks trains (and it is unique), but this class never
    /// needs to know which building is the barracks: the number comes from each definition's data.
    /// </remarks>
    public sealed class TrainingPhase : IDayTickable
    {
        private readonly IReadOnlyBuildingRegistry _registry;
        private readonly ITrainingQueue _queue;
        private readonly IReserve _reserve;

        /// <summary>
        /// Creates the phase.
        /// </summary>
        /// <param name="registry">The buildings of the village, which define the daily capacity.</param>
        /// <param name="queue">The troops waiting to be trained.</param>
        /// <param name="reserve">Where the trained troops go.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is <c>null</c>.</exception>
        public TrainingPhase(IReadOnlyBuildingRegistry registry, ITrainingQueue queue, IReserve reserve)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _queue = queue ?? throw new ArgumentNullException(nameof(queue));
            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));
        }

        /// <inheritdoc />
        public DayPhase Phase => DayPhase.Training;

        /// <inheritdoc />
        public void OnDayAdvanced(int newDay)
        {
            foreach (IUnitDefinition unit in _queue.DequeueUpTo(GetDailyCapacity()))
            {
                _reserve.Add(unit, 1);
            }
        }

        private int GetDailyCapacity()
        {
            int capacity = 0;
            foreach (Building building in _registry.Buildings)
            {
                if (building.IsReady)
                {
                    capacity += building.DailyTrainingCapacity;
                }
            }

            return capacity;
        }
    }
}
