using System;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: a screen where one pixel is one cell, so screen (2.5, 1.5) is cell (2, 1).
    /// Lets the test drag and right-click, and records the drop highlight.
    /// </summary>
    internal sealed class FakeBattleBoardPointer : IBattleBoardPointer
    {
        private readonly int _width;
        private readonly int _height;

        public FakeBattleBoardPointer(int width, int height)
        {
            _width = width;
            _height = height;
        }

        public event Action<GridPosition> DragStarted;

        public event Action<Vector2> Dragged;

        public event Action<Vector2> DragEnded;

        public event Action<GridPosition> CellRightClicked;

        public bool IsDropTargetVisible { get; private set; }

        public GridPosition DropTargetCell { get; private set; }

        public bool IsDropTargetValid { get; private set; }

        /// <summary>The screen position at the middle of a cell.</summary>
        public static Vector2 ScreenOf(int x, int y)
        {
            return new Vector2(x + 0.5f, y + 0.5f);
        }

        public bool TryGetCellAt(Vector2 screenPosition, out GridPosition cell)
        {
            cell = new GridPosition((int)Math.Floor(screenPosition.x), (int)Math.Floor(screenPosition.y));
            return cell.X >= 0 && cell.X < _width && cell.Y >= 0 && cell.Y < _height;
        }

        public void ShowDropTarget(GridPosition cell, bool isValid)
        {
            IsDropTargetVisible = true;
            DropTargetCell = cell;
            IsDropTargetValid = isValid;
        }

        public void HideDropTarget()
        {
            IsDropTargetVisible = false;
        }

        public void StartDrag(GridPosition cell)
        {
            DragStarted?.Invoke(cell);
        }

        public void DragTo(Vector2 screenPosition)
        {
            Dragged?.Invoke(screenPosition);
        }

        public void EndDrag(Vector2 screenPosition)
        {
            DragEnded?.Invoke(screenPosition);
        }

        public void RightClick(GridPosition cell)
        {
            CellRightClicked?.Invoke(cell);
        }
    }
}
