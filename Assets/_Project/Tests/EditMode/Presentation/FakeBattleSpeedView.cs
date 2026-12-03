using System;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the speed button shows and lets the test click it.
    /// </summary>
    internal sealed class FakeBattleSpeedView : IBattleSpeedView
    {
        public event Action Clicked;

        public bool IsVisible { get; private set; }

        public string Label { get; private set; }

        public void SetVisible(bool visible)
        {
            IsVisible = visible;
        }

        public void SetLabel(string text)
        {
            Label = text;
        }

        public void Click()
        {
            Clicked?.Invoke();
        }
    }
}
