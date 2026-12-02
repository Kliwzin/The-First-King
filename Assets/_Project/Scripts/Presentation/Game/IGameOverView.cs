using System;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// The end of the game screen (GDD §4, §12): final victory or defeat, with a button to play again.
    /// It covers the whole screen, so nothing behind it can be clicked.
    /// </summary>
    public interface IGameOverView
    {
        event Action PlayAgainClicked;

        void SetVisible(bool visible);

        void SetTitle(string text);

        void SetDetails(string text);
    }
}
