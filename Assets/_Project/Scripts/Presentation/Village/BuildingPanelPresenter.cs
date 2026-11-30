using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Shows the selected building (level, work in progress, daily production or training)
    /// and upgrades it. Hidden while nothing is selected.
    /// </summary>
    public sealed class BuildingPanelPresenter : IDisposable
    {
        private readonly VillageSelection _selection;
        private readonly ConstructionService _constructionService;
        private readonly IReadOnlyResourceWallet _wallet;
        private readonly IBuildingCatalog _catalog;
        private readonly IBuildingPanelView _view;

        // The building whose Changed event this presenter listens to.
        private Building _watched;
        private bool _isDisposed;

        public BuildingPanelPresenter(
            VillageSelection selection,
            ConstructionService constructionService,
            IReadOnlyResourceWallet wallet,
            IBuildingCatalog catalog,
            IBuildingPanelView view)
        {
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _constructionService = constructionService ?? throw new ArgumentNullException(nameof(constructionService));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _selection.Changed += HandleSelectionChanged;
            _wallet.AmountChanged += HandleAmountChanged;
            _view.UpgradeClicked += HandleUpgradeClicked;
            _view.CloseClicked += HandleCloseClicked;
            HandleSelectionChanged();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            Watch(null);
            _selection.Changed -= HandleSelectionChanged;
            _wallet.AmountChanged -= HandleAmountChanged;
            _view.UpgradeClicked -= HandleUpgradeClicked;
            _view.CloseClicked -= HandleCloseClicked;
            _isDisposed = true;
        }

        private void HandleSelectionChanged()
        {
            Watch(_selection.SelectedBuilding);
            Refresh();
        }

        private void HandleAmountChanged(ResourceType type, int newAmount)
        {
            Refresh();
        }

        private void HandleBuildingChanged(Building building)
        {
            Refresh();
        }

        private void HandleUpgradeClicked()
        {
            // The button is disabled when the upgrade cannot start; checking again avoids calling the service wrongly (T39).
            if (_watched == null || !_watched.CanStartUpgrade)
            {
                return;
            }

            // false = not enough resources: nothing changes. On success Building.Changed refreshes the panel.
            _ = _constructionService.TryUpgrade(_watched);
        }

        private void HandleCloseClicked()
        {
            _selection.Clear();
        }

        private void Watch(Building building)
        {
            if (_watched != null)
            {
                _watched.Changed -= HandleBuildingChanged;
            }

            _watched = building;
            if (_watched != null)
            {
                _watched.Changed += HandleBuildingChanged;
            }
        }

        private void Refresh()
        {
            if (_watched == null)
            {
                _view.SetVisible(false);
                return;
            }

            _view.SetVisible(true);
            _view.SetTitle(UiText.BuildingTitle(_catalog.GetDisplayName(_watched.Definition), _watched.Level));
            _view.SetDetails(BuildDetails(_watched));
            RefreshUpgrade(_watched);
        }

        private void RefreshUpgrade(Building building)
        {
            if (building.IsMaxLevel)
            {
                _view.SetUpgrade(UiText.MaxLevelReached, false);
                return;
            }

            if (!building.IsReady)
            {
                _view.SetUpgrade(UiText.UpgradeBlockedByWork, false);
                return;
            }

            ResourceCost cost = _constructionService.GetUpgradeCost(building);
            _view.SetUpgrade(UiText.Upgrade(cost), _wallet.CanAfford(cost));
        }

        private static string BuildDetails(Building building)
        {
            switch (building.Status)
            {
                case BuildingStatus.UnderConstruction:
                    return UiText.ConstructionWork;
                case BuildingStatus.Upgrading:
                    return UiText.UpgradeWork(building.Level + 1);
            }

            // Only ready buildings produce and train (T38).
            var lines = new List<string>();
            if (building.DailyProduction.Count > 0)
            {
                lines.Add(UiText.DailyProduction(building.DailyProduction));
            }

            if (building.DailyTrainingCapacity > 0)
            {
                lines.Add(UiText.DailyTraining(building.DailyTrainingCapacity));
            }

            return lines.Count == 0 ? UiText.NoDailyOutput : UiText.Lines(lines);
        }
    }
}
