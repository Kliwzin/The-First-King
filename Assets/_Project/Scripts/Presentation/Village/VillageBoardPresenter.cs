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
    /// building (the frames of its level and status — the board loops them —, or the placeholder), redraws a marker
    /// when its work finishes or an upgrade starts, and plays the collection of each building that produced when the
    /// day passed (only buildings drawn with their art, and only when the kind has a collection).
    /// </summary>
    public sealed class VillageBoardPresenter : IDisposable
    {
        private readonly IReadOnlyBuildingRegistry _registry;
        private readonly IBuildingCatalog _catalog;
        private readonly IVillageProduction _production;
        private readonly IVillageBoardView _view;

        // The index in this list is the id of the building's marker on the board.
        private readonly List<Building> _shown = new List<Building>();
        private bool _isDisposed;

        public VillageBoardPresenter(
            IReadOnlyVillageGrid grid,
            IReadOnlyBuildingRegistry registry,
            IBuildingCatalog catalog,
            IVillageProduction production,
            IVillageBoardView view)
        {
            if (grid == null)
            {
                throw new ArgumentNullException(nameof(grid));
            }

            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _production = production ?? throw new ArgumentNullException(nameof(production));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _view.ShowGrid(grid.Width, grid.Height);

            // The starting buildings were added before this presenter existed, so they are drawn by reading the list.
            foreach (Building building in _registry.Buildings)
            {
                Track(building);
            }

            _registry.BuildingAdded += Track;
            _production.BuildingProduced += HandleBuildingProduced;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _registry.BuildingAdded -= Track;
            _production.BuildingProduced -= HandleBuildingProduced;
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

        private void HandleBuildingProduced(Building building)
        {
            // A building of another village is not on this board.
            int id = _shown.IndexOf(building);
            if (id < 0)
            {
                return;
            }

            // The collection is drawn art: a placeholder square does not suddenly turn into a picture.
            BuildingArt art = _catalog.GetArt(building.Definition);
            if (art.CollectFrames.Count == 0 || art.GetFrames(building.Level, building.Status).Count == 0)
            {
                return;
            }

            _view.PlayCollect(id, art.CollectFrames);
        }

        private void Show(Building building)
        {
            // With art, the picture says which building it is and only the level (or the work) is written under it.
            IReadOnlyList<Sprite> frames = _catalog.GetArt(building.Definition).GetFrames(building.Level, building.Status);
            string label = frames.Count == 0
                ? UiText.BuildingMarker(_catalog.GetDisplayName(building.Definition), building.Level, building.Status)
                : UiText.BuildingLevelTag(building.Level, building.Status);
            var marker = new BuildingMarker(
                building.Origin,
                building.Definition.Footprint,
                label,
                _catalog.GetPlaceholderColor(building.Definition),
                IsFaded(building, frames),
                frames);

            _view.ShowBuilding(_shown.IndexOf(building), marker);
        }

        private static bool IsFaded(Building building, IReadOnlyList<Sprite> frames)
        {
            // An upgrade shows the current level's picture, faded; a new building with its own "under construction"
            // picture shows it as it is (the picture already says it is not ready); without it, the faded placeholder.
            switch (building.Status)
            {
                case BuildingStatus.Upgrading:
                    return true;
                case BuildingStatus.UnderConstruction:
                    return frames.Count == 0;
                default:
                    return false;
            }
        }
    }
}
