using System;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records whether the button is enabled and visible and lets the test click it.
    /// </summary>
    internal sealed class FakeActionButtonView : IActionButtonView
    {
        public event Action Clicked;

        public bool IsInteractable { get; private set; }

        // A button in a scene starts visible.
        public bool IsVisible { get; private set; } = true;

        public void SetInteractable(bool interactable)
        {
            IsInteractable = interactable;
        }

        public void SetVisible(bool visible)
        {
            IsVisible = visible;
        }

        public void Click()
        {
            Clicked?.Invoke();
        }
    }
}
