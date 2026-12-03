using System;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// The main menu (GDD §4): "Jogar", "Créditos" and "Sair", and the credits with a "Voltar" button.
    /// It covers the whole screen, so nothing behind it can be clicked.
    /// </summary>
    public interface IMainMenuView
    {
        event Action PlayClicked;

        event Action CreditsClicked;

        event Action QuitClicked;

        /// <summary>The "Voltar" button of the credits.</summary>
        event Action CreditsBackClicked;

        void SetVisible(bool visible);

        /// <summary>Shows the credits instead of the menu buttons, or the other way round.</summary>
        void SetCreditsVisible(bool visible);

        void SetQuitVisible(bool visible);
    }
}
