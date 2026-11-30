using System;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records whether the button is enabled and lets the test click it.
    /// </summary>
    internal sealed class FakeActionButtonView : IActionButtonView
    {
        public event Action Clicked;

        public bool IsInteractable { get; private set; }

        public void SetInteractable(bool interactable)
        {
            IsInteractable = interactable;
        }

        public void Click()
        {
            Clicked?.Invoke();
        }
    }
}
