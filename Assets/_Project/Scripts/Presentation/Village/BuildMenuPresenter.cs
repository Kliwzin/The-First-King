using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The build menu: one option per building with the price of the next copy. An option is
    /// enabled when the player can afford it and it is not a unique building that already exists.
    /// Choosing an option starts placing that building.
    /// </summary>
    public sealed class BuildMenuPresenter : IDisposable
    {
        private readonly IBuildingCatalog _catalog;
        private readonly ConstructionService _constructionService;
        private readonly IReadOnlyResourceWallet _wallet;
        private readonly IReadOnlyBuildingRegistry _registry;
        private readonly VillageSelection _selection;
        private readonly IOptionListView _view;
        private readonly IReadOnlyList<IBuildingDefinition> _buildings;
        private bool _isDisposed;

        public BuildMenuPresenter(
            IBuildingCatalog catalog,
            ConstructionService constructionService,
            IReadOnlyResourceWallet wallet,
            IReadOnlyBuildingRegistry registry,
            VillageSelection selection,
            IOptionListView view)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _constructionService = constructionService ?? throw new ArgumentNullException(nameof(constructionService));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _buildings = _catalog.Buildings;

            _view.SetOptionCount(_buildings.Count);
            _view.OptionClicked += HandleOptionClicked;
            _wallet.AmountChanged += HandleAmountChanged;
            _registry.BuildingAdded += HandleBuildingAdded;
            RefreshAll();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _view.OptionClicked -= HandleOptionClicked;
            _wallet.AmountChanged -= HandleAmountChanged;
            _registry.BuildingAdded -= HandleBuildingAdded;
            _isDisposed = true;
        }

        private void HandleOptionClicked(int index)
        {
            if (index < 0 || index >= _buildings.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "The build menu has no such option.");
            }

            // The button is disabled when the option is not available; checking again keeps the rule in one place.
            IBuildingDefinition definition = _buildings[index];
            if (IsAvailable(definition))
            {
                _selection.StartPlacing(definition);
            }
        }

        private void HandleAmountChanged(ResourceType type, int newAmount)
        {
            RefreshAll();
        }

        private void HandleBuildingAdded(Building building)
        {
            // A new copy makes the next one more expensive (+25%, T26) and may use up a unique building.
            RefreshAll();
        }

        private void RefreshAll()
        {
            for (int i = 0; i < _buildings.Count; i++)
            {
                IBuildingDefinition definition = _buildings[i];
                string name = _catalog.GetDisplayName(definition);
                if (IsUniqueAlreadyBuilt(definition))
                {
                    _view.SetOption(i, UiText.BuildOptionAlreadyBuilt(name), false);
                    continue;
                }

                ResourceCost cost = _constructionService.GetConstructionCost(definition);
                _view.SetOption(i, UiText.BuildOption(name, cost), _wallet.CanAfford(cost));
            }
        }

        private bool IsAvailable(IBuildingDefinition definition)
        {
            return !IsUniqueAlreadyBuilt(definition) && _wallet.CanAfford(_constructionService.GetConstructionCost(definition));
        }

        private bool IsUniqueAlreadyBuilt(IBuildingDefinition definition)
        {
            return definition.IsUnique && _registry.CountCopies(definition) > 0;
        }
    }
}
