using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// The panel of the region selected on the map (GDD §5): the reward of one of the player's regions;
    /// for an attackable region, its garrison, its reward and the "Escolher tropas" button; for a locked one,
    /// why it cannot be attacked yet. Starting the battle is not its job: it raises <see cref="AttackRequested"/>.
    /// </summary>
    /// <remarks>
    /// The button is off while the reserve is empty: with no troop to deploy, the battle could never be confirmed.
    /// </remarks>
    public sealed class RegionPanelPresenter : IDisposable
    {
        private readonly MapSelection _selection;
        private readonly IReadOnlyConquest _conquest;
        private readonly IRegionCatalog _regions;
        private readonly IUnitCatalog _garrisonUnits;
        private readonly IReadOnlyReserve _reserve;
        private readonly IUnitCatalog _playerUnits;
        private readonly IRegionPanelView _view;

        /// <param name="garrisonUnits">Names the troops of the garrisons.</param>
        /// <param name="playerUnits">The player's troops, to know whether the reserve has any.</param>
        public RegionPanelPresenter(
            MapSelection selection,
            IReadOnlyConquest conquest,
            IRegionCatalog regions,
            IUnitCatalog garrisonUnits,
            IReadOnlyReserve reserve,
            IUnitCatalog playerUnits,
            IRegionPanelView view)
        {
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _conquest = conquest ?? throw new ArgumentNullException(nameof(conquest));
            _regions = regions ?? throw new ArgumentNullException(nameof(regions));
            _garrisonUnits = garrisonUnits ?? throw new ArgumentNullException(nameof(garrisonUnits));
            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));
            _playerUnits = playerUnits ?? throw new ArgumentNullException(nameof(playerUnits));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            Refresh();
            _selection.Changed += Refresh;
            _conquest.RegionConquered += HandleRegionConquered;
            _reserve.CountChanged += HandleReserveCountChanged;
            _view.AttackClicked += HandleAttackClicked;
            _view.CloseClicked += HandleCloseClicked;
        }

        /// <summary>
        /// Raised when the player asks to attack the selected region. The argument is the region.
        /// </summary>
        public event Action<IRegionDefinition> AttackRequested;

        public void Dispose()
        {
            _selection.Changed -= Refresh;
            _conquest.RegionConquered -= HandleRegionConquered;
            _reserve.CountChanged -= HandleReserveCountChanged;
            _view.AttackClicked -= HandleAttackClicked;
            _view.CloseClicked -= HandleCloseClicked;
        }

        private bool HasTroops => _playerUnits.Units.Any(unit => _reserve.GetCount(unit) > 0);

        private void Refresh()
        {
            IRegionDefinition region = _selection.SelectedRegion;
            if (region == null)
            {
                _view.SetVisible(false);
                return;
            }

            string name = _regions.GetDisplayName(region);
            string reward = UiText.RegionReward(_regions.GetRewardText(region));

            switch (_conquest.GetStatus(region))
            {
                case RegionStatus.Owned:
                    _view.SetTitle(UiText.OwnedRegionTitle(name));
                    _view.SetDetails(reward);
                    _view.SetAttack(false, false);
                    break;
                case RegionStatus.Attackable:
                    bool hasTroops = HasTroops;
                    var lines = new List<string> { GarrisonText(region), reward };
                    if (!hasTroops)
                    {
                        lines.Add(UiText.NoTroopsToAttack);
                    }

                    _view.SetTitle(UiText.AttackRegionTitle(name));
                    _view.SetDetails(UiText.Lines(lines));
                    _view.SetAttack(true, hasTroops);
                    break;
                default:
                    _view.SetTitle(UiText.LockedRegionTitle(name));
                    _view.SetDetails(UiText.LockedRegionDetails);
                    _view.SetAttack(false, false);
                    break;
            }

            _view.SetVisible(true);
        }

        private string GarrisonText(IRegionDefinition region)
        {
            IEnumerable<IUnitDefinition> soldiers = region.Garrison.Select(placement => placement.Unit);
            var counts = new List<string>();
            foreach (UnitCount count in UnitCount.CountByKind(soldiers))
            {
                counts.Add(UiText.UnitCount(_garrisonUnits.GetDisplayName(count.Unit), count.Count));
            }

            return UiText.Garrison(counts);
        }

        private void HandleRegionConquered(IRegionDefinition region)
        {
            Refresh();
        }

        private void HandleReserveCountChanged(IUnitDefinition unit, int count)
        {
            Refresh();
        }

        private void HandleAttackClicked()
        {
            IRegionDefinition region = _selection.SelectedRegion;

            // The button can still report a click in the same frame it is disabled.
            if (region == null || !_conquest.CanAttack(region) || !HasTroops)
            {
                return;
            }

            AttackRequested?.Invoke(region);
        }

        private void HandleCloseClicked()
        {
            _selection.Clear();
        }
    }
}
