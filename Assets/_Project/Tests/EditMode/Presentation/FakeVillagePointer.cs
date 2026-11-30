using System;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: lets the test move, click and cancel as if it were the player.
    /// </summary>
    internal sealed class FakeVillagePointer : IVillagePointer
    {
        public event Action<GridPosition> CellHovered;

        public event Action PointerExited;

        public event Action<GridPosition> CellClicked;

        public event Action CancelRequested;

        public void Hover(int x, int y)
        {
            CellHovered?.Invoke(new GridPosition(x, y));
        }

        public void Exit()
        {
            PointerExited?.Invoke();
        }

        public void Click(int x, int y)
        {
            CellClicked?.Invoke(new GridPosition(x, y));
        }

        public void Cancel()
        {
            CancelRequested?.Invoke();
        }
    }
}
