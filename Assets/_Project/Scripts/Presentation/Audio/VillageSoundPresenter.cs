using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The sounds of the village (T119), from the domain's own events:
    /// a building placed or an upgrade started (build); the day passing (bell), with — a moment later — the work-done
    /// sound if a work finished and one collection sound per resource produced (only with the village on screen, like
    /// the collection animation — T95); a click on a red ghost (error).
    /// </summary>
    public sealed class VillageSoundPresenter : IDisposable
    {
        private readonly IReadOnlyBuildingRegistry _registry;
        private readonly IVillageProduction _production;
        private readonly IReadOnlyGameCalendar _calendar;
        private readonly MainNavigation _navigation;
        private readonly IPlacementFeedback _placement;
        private readonly IVillageSounds _village;
        private readonly IInterfaceSounds _interface;
        private readonly ISfxPlayer _sfx;
        private readonly Dictionary<Building, BuildingStatus> _status = new Dictionary<Building, BuildingStatus>();
        private readonly List<ResourceType> _collectedToday = new List<ResourceType>();
        private bool _workDoneToday;
        private bool _isDisposed;

        public VillageSoundPresenter(
            IReadOnlyBuildingRegistry registry,
            IVillageProduction production,
            IReadOnlyGameCalendar calendar,
            MainNavigation navigation,
            IPlacementFeedback placement,
            IVillageSounds village,
            IInterfaceSounds interfaceSounds,
            ISfxPlayer sfx)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _production = production ?? throw new ArgumentNullException(nameof(production));
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            _placement = placement ?? throw new ArgumentNullException(nameof(placement));
            _village = village ?? throw new ArgumentNullException(nameof(village));
            _interface = interfaceSounds ?? throw new ArgumentNullException(nameof(interfaceSounds));
            _sfx = sfx ?? throw new ArgumentNullException(nameof(sfx));

            // The starting buildings are already there: they are followed silently.
            foreach (Building building in _registry.Buildings)
            {
                Follow(building);
            }

            _registry.BuildingAdded += HandleBuildingAdded;
            _production.BuildingProduced += HandleBuildingProduced;
            _calendar.DayAdvanced += HandleDayAdvanced;
            _placement.PlacementRejected += HandlePlacementRejected;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _registry.BuildingAdded -= HandleBuildingAdded;
            _production.BuildingProduced -= HandleBuildingProduced;
            _calendar.DayAdvanced -= HandleDayAdvanced;
            _placement.PlacementRejected -= HandlePlacementRejected;
            foreach (Building building in _status.Keys)
            {
                building.Changed -= HandleBuildingChanged;
            }

            _status.Clear();
            _isDisposed = true;
        }

        private void Follow(Building building)
        {
            _status[building] = building.Status;
            building.Changed += HandleBuildingChanged;
        }

        private void HandleBuildingAdded(Building building)
        {
            Follow(building);
            _sfx.Play(_village.Build);
        }

        private void HandleBuildingChanged(Building building)
        {
            BuildingStatus before = _status[building];
            BuildingStatus now = building.Status;
            if (before == BuildingStatus.Ready && now == BuildingStatus.Upgrading)
            {
                _sfx.Play(_village.Build);
            }
            else if (before != BuildingStatus.Ready && now == BuildingStatus.Ready)
            {
                // Works finish while the day passes; the sound waits for the end of the day (once, however many).
                _workDoneToday = true;
            }

            _status[building] = now;
        }

        private void HandleBuildingProduced(Building building)
        {
            foreach (ResourceAmount amount in building.DailyProduction)
            {
                if (amount.Amount > 0 && !_collectedToday.Contains(amount.Type))
                {
                    _collectedToday.Add(amount.Type);
                }
            }
        }

        private void HandleDayAdvanced(int day)
        {
            _sfx.Play(_village.PassDay);

            if (_workDoneToday)
            {
                _sfx.PlayDelayed(_village.WorkDone, _village.WorkDoneDelaySeconds);
            }

            if (_navigation.Current == MainScreen.Village)
            {
                foreach (ResourceType resource in _collectedToday)
                {
                    _sfx.PlayDelayed(_village.GetCollect(resource), _village.CollectDelaySeconds);
                }
            }

            _workDoneToday = false;
            _collectedToday.Clear();
        }

        private void HandlePlacementRejected()
        {
            _sfx.Play(_interface.Error);
        }
    }
}
