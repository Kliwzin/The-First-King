using System;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// First phase of "Passar o dia": every construction work started on the previous day
    /// (new buildings and upgrades) is finished.
    /// </summary>
    /// <remarks>
    /// It runs before production and training, so a building finished today already
    /// works today.
    /// </remarks>
    public sealed class ConstructionPhase : IDayTickable
    {
        private readonly IReadOnlyBuildingRegistry _registry;

        /// <summary>
        /// Creates the phase for a village.
        /// </summary>
        /// <param name="registry">The buildings of the village.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="registry"/> is <c>null</c>.</exception>
        public ConstructionPhase(IReadOnlyBuildingRegistry registry)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
        }

        /// <inheritdoc />
        public DayPhase Phase => DayPhase.Construction;

        /// <inheritdoc />
        public void OnDayAdvanced(int newDay)
        {
            // The count is read once: a building added by a listener during this loop
            // was started today, so it must only be finished on the next day.
            int count = _registry.Buildings.Count;
            for (int i = 0; i < count; i++)
            {
                Building building = _registry.Buildings[i];
                if (!building.IsReady)
                {
                    building.CompleteWork();
                }
            }
        }
    }
}
