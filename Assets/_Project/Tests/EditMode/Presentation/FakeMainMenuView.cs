using System;
using TheFirstKing.Presentation.Game;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the main menu shows and lets the test click its buttons.
    /// </summary>
    internal sealed class FakeMainMenuView : IMainMenuView
    {
        public event Action PlayClicked;

        public event Action CreditsClicked;

        public event Action QuitClicked;

        public event Action CreditsBackClicked;

        public bool IsVisible { get; private set; }

        public bool AreCreditsVisible { get; private set; }

        public bool IsQuitVisible { get; private set; }

        public void SetVisible(bool visible)
        {
            IsVisible = visible;
        }

        public void SetCreditsVisible(bool visible)
        {
            AreCreditsVisible = visible;
        }

        public void SetQuitVisible(bool visible)
        {
            IsQuitVisible = visible;
        }

        public void ClickPlay()
        {
            PlayClicked?.Invoke();
        }

        public void ClickCredits()
        {
            CreditsClicked?.Invoke();
        }

        public void ClickQuit()
        {
            QuitClicked?.Invoke();
        }

        public void ClickCreditsBack()
        {
            CreditsBackClicked?.Invoke();
        }
    }
}
