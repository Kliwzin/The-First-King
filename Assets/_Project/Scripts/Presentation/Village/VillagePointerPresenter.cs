using System;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Village;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Turns pointer input on the village grid into actions. While a building is being placed,
    /// the ghost (with the building's picture) follows the pointer and a click builds it; otherwise a click selects the
    /// building under the pointer. Right click or ESC cancels. A click on a red ghost is reported (<see cref="PlacementRejected"/>).
    /// </summary>
    public sealed class VillagePointerPresenter : IDisposable, IPlacementFeedback
    {
        private readonly ConstructionService _constructionService;
        private readonly IReadOnlyBuildingRegistry _registry;
        private readonly IBuildingCatalog _catalog;
        private readonly VillageSelection _selection;
        private readonly IVillagePointer _pointer;
        private readonly IPlacementGhostView _ghost;

        private GridPosition _hoveredCell;
        private bool _isHovering;
        private bool _isDisposed;

        /// <summary>The player clicked a red ghost: nothing was built and the placement goes on.</summary>
        public event Action PlacementRejected;

        public VillagePointerPresenter(
            ConstructionService constructionService,
            IReadOnlyBuildingRegistry registry,
            IBuildingCatalog catalog,
            VillageSelection selection,
            IVillagePointer pointer,
            IPlacementGhostView ghost)
        {
            _constructionService = constructionService ?? throw new ArgumentNullException(nameof(constructionService));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _pointer = pointer ?? throw new ArgumentNullException(nameof(pointer));
            _ghost = ghost ?? throw new ArgumentNullException(nameof(ghost));

            _pointer.CellHovered += HandleCellHovered;
            _pointer.PointerExited += HandlePointerExited;
            _pointer.CellClicked += HandleCellClicked;
            _pointer.CancelRequested += HandleCancelRequested;
            _selection.Changed += RefreshGhost;
            RefreshGhost();
        }

        /// <summary>
        /// The origin of a building placed with the pointer on <paramref name="cell"/>: the footprint is
        /// centred on the pointer (a 3×3 building has the pointer on its middle tile; a 2×2 one on its bottom-left tile).
        /// </summary>
        public static GridPosition GetOriginUnderPointer(GridPosition cell, Footprint footprint)
        {
            return new GridPosition(cell.X - ((footprint.Width - 1) / 2), cell.Y - ((footprint.Height - 1) / 2));
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _pointer.CellHovered -= HandleCellHovered;
            _pointer.PointerExited -= HandlePointerExited;
            _pointer.CellClicked -= HandleCellClicked;
            _pointer.CancelRequested -= HandleCancelRequested;
            _selection.Changed -= RefreshGhost;
            _isDisposed = true;
        }

        private void HandleCellHovered(GridPosition cell)
        {
            _hoveredCell = cell;
            _isHovering = true;
            RefreshGhost();
        }

        private void HandlePointerExited()
        {
            _isHovering = false;
            RefreshGhost();
        }

        private void HandleCellClicked(GridPosition cell)
        {
            if (_selection.IsPlacing)
            {
                Place(_selection.PlacingDefinition, cell);
                return;
            }

            if (_registry.TryGetAt(cell, out Building building))
            {
                _selection.Select(building);
            }
            else
            {
                _selection.Clear();
            }
        }

        private void HandleCancelRequested()
        {
            _selection.Clear();
        }

        private void Place(IBuildingDefinition definition, GridPosition cell)
        {
            GridPosition origin = GetOriginUnderPointer(cell, definition.Footprint);

            // A click on a red ghost does nothing: the player keeps placing until a valid cell or a cancel.
            if (_constructionService.ValidatePlacement(definition, origin) != PlacementStatus.Valid)
            {
                PlacementRejected?.Invoke();
                return;
            }

            // The build menu only starts a placement the player can afford, and resources do not drop while
            // placing, so TryPlace is expected to succeed. If it ever fails, nothing was charged; the placement ends either way.
            _ = _constructionService.TryPlace(definition, origin);
            _selection.Clear();
        }

        private void RefreshGhost()
        {
            if (!_selection.IsPlacing || !_isHovering)
            {
                _ghost.HideGhost();
                return;
            }

            IBuildingDefinition definition = _selection.PlacingDefinition;
            GridPosition origin = GetOriginUnderPointer(_hoveredCell, definition.Footprint);
            bool isValid = _constructionService.ValidatePlacement(definition, origin) == PlacementStatus.Valid;
            _ghost.ShowGhost(origin, definition.Footprint, _catalog.GetArt(definition).GhostSprite, isValid);
        }
    }
}
