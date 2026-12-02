using System;
using TheFirstKing.Presentation.Game;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the end of the game screen shows and lets the test click "Jogar de novo".
    /// </summary>
    internal sealed class FakeGameOverView : IGameOverView
    {
        public event Action PlayAgainClicked;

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

        public void ClickPlayAgain()
        {
            PlayAgainClicked?.Invoke();
        }
    }
}
