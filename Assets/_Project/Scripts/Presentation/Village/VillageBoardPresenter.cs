using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Keeps the village board in sync with the buildings: draws the grid, a marker for each
    /// building, and redraws a marker when its work finishes or an upgrade starts.
    /// </summary>
    public sealed class VillageBoardPresenter : IDisposable
    {
        private readonly IReadOnlyBuildingRegistry _registry;
        private readonly IBuildingCatalog _catalog;
        private readonly IVillageBoardView _view;

        // The index in this list is the id of the building's marker on the board.
        private readonly List<Building> _shown = new List<Building>();
        private bool _isDisposed;

        public VillageBoardPresenter(IReadOnlyVillageGrid grid, IReadOnlyBuildingRegistry registry, IBuildingCatalog catalog, IVillageBoardView view)
        {
            if (grid == null)
            {
                throw new ArgumentNullException(nameof(grid));
            }

            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _view.ShowGrid(grid.Width, grid.Height);

            // The starting buildings were added before this presenter existed, so they are drawn by reading the list.
            foreach (Building building in _registry.Buildings)
            {
                Track(building);
            }

            _registry.BuildingAdded += Track;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _registry.BuildingAdded -= Track;
            foreach (Building building in _shown)
            {
                building.Changed -= Show;
            }

            _isDisposed = true;
        }

        private void Track(Building building)
        {
            _shown.Add(building);
            building.Changed += Show;
            Show(building);
        }

        private void Show(Building building)
        {
            string name = _catalog.GetDisplayName(building.Definition);
            var marker = new BuildingMarker(
                building.Origin,
                building.Definition.Footprint,
                UiText.BuildingMarker(name, building.Level, building.Status),
                _catalog.GetPlaceholderColor(building.Definition),
                !building.IsReady);

            _view.ShowBuilding(_shown.IndexOf(building), marker);
        }
    }
}
