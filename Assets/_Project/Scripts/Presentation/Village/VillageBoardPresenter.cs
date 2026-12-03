using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Keeps the village board in sync with the buildings: draws the grid, a marker for each
    /// building (its sprite for the level and status, or the placeholder), and redraws a marker when its work
    /// finishes or an upgrade starts.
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
            // With art, the picture says which building it is and only the level (or the work) is written under it.
            Sprite sprite = _catalog.GetArt(building.Definition).GetSprite(building.Level, building.Status);
            string label = ReferenceEquals(sprite, null)
                ? UiText.BuildingMarker(_catalog.GetDisplayName(building.Definition), building.Level, building.Status)
                : UiText.BuildingLevelTag(building.Level, building.Status);
            var marker = new BuildingMarker(
                building.Origin,
                building.Definition.Footprint,
                label,
                _catalog.GetPlaceholderColor(building.Definition),
                !building.IsReady,
                sprite);

            _view.ShowBuilding(_shown.IndexOf(building), marker);
        }
    }
}
