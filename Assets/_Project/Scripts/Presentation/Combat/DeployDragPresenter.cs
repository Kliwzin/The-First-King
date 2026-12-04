using System;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The only interpreter of the pointer during the deploy (same idea as the village pointer, T43):
    /// drag a troop from the reserve onto a free tile of the player's zone to deploy it, drag a deployed
    /// troop to another free tile to move it, drag it off the grid or right-click it to send it back.
    /// While dragging, the tile under the pointer is highlighted green (can land) or red (cannot).
    /// A drop on a tile where the troop cannot land does nothing: the troop stays where it was.
    /// </summary>
    public sealed class DeployDragPresenter : IDeployFeedback, IDisposable
    {
        private readonly BattleDeployment _deployment;
        private readonly IReadOnlyReserve _reserve;
        private readonly IUnitCatalog _playerUnits;
        private readonly IOptionDragSource _reserveList;
        private readonly IBattleBoardPointer _board;

        // At most one is set: the troop dragged out of the reserve, or the tile of the deployed troop being dragged.
        private IUnitDefinition _draggedFromReserve;
        private GridPosition? _draggedFromTile;

        /// <inheritdoc />
        public event Action<IUnitDefinition> TroopRemoved;

        /// <inheritdoc />
        public event Action<IUnitDefinition> TroopMoved;

        public DeployDragPresenter(
            BattleDeployment deployment,
            IReadOnlyReserve reserve,
            IUnitCatalog playerUnits,
            IOptionDragSource reserveList,
            IBattleBoardPointer board)
        {
            _deployment = deployment ?? throw new ArgumentNullException(nameof(deployment));
            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));
            _playerUnits = playerUnits ?? throw new ArgumentNullException(nameof(playerUnits));
            _reserveList = reserveList ?? throw new ArgumentNullException(nameof(reserveList));
            _board = board ?? throw new ArgumentNullException(nameof(board));

            _reserveList.OptionDragStarted += HandleReserveDragStarted;
            _reserveList.OptionDragged += HandleDragged;
            _reserveList.OptionDragEnded += HandleDragEnded;
            _board.DragStarted += HandleBoardDragStarted;
            _board.Dragged += HandleDragged;
            _board.DragEnded += HandleDragEnded;
            _board.CellRightClicked += HandleCellRightClicked;
        }

        public void Dispose()
        {
            _reserveList.OptionDragStarted -= HandleReserveDragStarted;
            _reserveList.OptionDragged -= HandleDragged;
            _reserveList.OptionDragEnded -= HandleDragEnded;
            _board.DragStarted -= HandleBoardDragStarted;
            _board.Dragged -= HandleDragged;
            _board.DragEnded -= HandleDragEnded;
            _board.CellRightClicked -= HandleCellRightClicked;
        }

        private void HandleReserveDragStarted(int index)
        {
            IUnitDefinition unit = _playerUnits.Units[index];

            // A greyed-out entry still receives the drag from the EventSystem, so the count is checked here.
            if (_deployment.IsConfirmed || _reserve.GetCount(unit) == 0)
            {
                return;
            }

            _draggedFromReserve = unit;
        }

        private void HandleBoardDragStarted(GridPosition cell)
        {
            // Dragging an empty tile or a Moorish soldier does nothing.
            if (_deployment.IsConfirmed || !_deployment.TryGetAttackerAt(cell, out _))
            {
                return;
            }

            _draggedFromTile = cell;
        }

        private bool IsDragging => _draggedFromReserve != null || _draggedFromTile.HasValue;

        private void HandleDragged(Vector2 screenPosition)
        {
            if (!IsDragging)
            {
                return;
            }

            if (_board.TryGetCellAt(screenPosition, out GridPosition cell))
            {
                _board.ShowDropTarget(cell, CanLandOn(cell));
            }
            else
            {
                _board.HideDropTarget();
            }
        }

        private void HandleDragEnded(Vector2 screenPosition)
        {
            if (!IsDragging)
            {
                return;
            }

            _board.HideDropTarget();
            bool isOverGrid = _board.TryGetCellAt(screenPosition, out GridPosition cell);

            if (_draggedFromReserve != null)
            {
                if (isOverGrid && CanLandOn(cell))
                {
                    _deployment.TryDeploy(_draggedFromReserve, cell);
                }
            }
            else if (!isOverGrid)
            {
                Remove(_draggedFromTile.Value);
            }
            else if (cell != _draggedFromTile.Value && _deployment.CanDeployAt(cell))
            {
                // Dropped on its own tile, the troop simply stays there: no move to report.
                IUnitDefinition unit = UnitAt(_draggedFromTile.Value);
                _deployment.Move(_draggedFromTile.Value, cell);
                TroopMoved?.Invoke(unit);
            }

            _draggedFromReserve = null;
            _draggedFromTile = null;
        }

        private void HandleCellRightClicked(GridPosition cell)
        {
            if (!_deployment.IsConfirmed && !IsDragging && _deployment.TryGetAttackerAt(cell, out _))
            {
                Remove(cell);
            }
        }

        private void Remove(GridPosition cell)
        {
            IUnitDefinition unit = UnitAt(cell);
            _deployment.ReturnToReserve(cell);
            TroopRemoved?.Invoke(unit);
        }

        private IUnitDefinition UnitAt(GridPosition cell)
        {
            _deployment.TryGetAttackerAt(cell, out UnitPlacement placement);
            return placement.Unit;
        }

        private bool CanLandOn(GridPosition cell)
        {
            // A troop dragged back onto its own tile simply stays there.
            return cell == _draggedFromTile || _deployment.CanDeployAt(cell);
        }
    }
}
