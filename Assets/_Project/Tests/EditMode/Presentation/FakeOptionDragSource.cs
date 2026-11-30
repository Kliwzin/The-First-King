using System;
using TheFirstKing.Presentation.Common;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: lets the test drag an option out of the list.
    /// </summary>
    internal sealed class FakeOptionDragSource : IOptionDragSource
    {
        public event Action<int> OptionDragStarted;

        public event Action<Vector2> OptionDragged;

        public event Action<Vector2> OptionDragEnded;

        public void StartDrag(int index)
        {
            OptionDragStarted?.Invoke(index);
        }

        public void DragTo(Vector2 screenPosition)
        {
            OptionDragged?.Invoke(screenPosition);
        }

        public void EndDrag(Vector2 screenPosition)
        {
            OptionDragEnded?.Invoke(screenPosition);
        }
    }
}
