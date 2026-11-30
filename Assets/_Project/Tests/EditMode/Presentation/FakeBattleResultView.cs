using System;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the result panel shows and lets the test click "Continuar".
    /// </summary>
    internal sealed class FakeBattleResultView : IBattleResultView
    {
        public event Action ContinueClicked;

        public bool IsVisible { get; private set; }

        public string Title { get; private set; }

        public string Details { get; private set; }

        public void SetVisible(bool visible)
        {
            IsVisible = visible;
        }

        public void SetTitle(string text)
        {
            Title = text;
        }

        public void SetDetails(string text)
        {
            Details = text;
        }

        public void ClickContinue()
        {
            ContinueClicked?.Invoke();
        }
    }
}
