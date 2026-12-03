using System;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// The main menu (GDD §4): "Jogar", "Como jogar", "Créditos" and "Sair"; the how-to-play page and the credits,
    /// each with a "Voltar" button. It covers the whole screen, so nothing behind it can be clicked.
    /// </summary>
    public interface IMainMenuView
    {
        event Action PlayClicked;

        event Action HowToPlayClicked;

        event Action CreditsClicked;

        event Action QuitClicked;

        /// <summary>The "Voltar" button of the credits.</summary>
        event Action CreditsBackClicked;

        /// <summary>The "Voltar" button of the how-to-play page.</summary>
        event Action HowToPlayBackClicked;

        void SetVisible(bool visible);

        /// <summary>Shows the credits instead of the menu buttons, or the other way round.</summary>
        void SetCreditsVisible(bool visible);

        /// <summary>Shows the how-to-play page instead of the menu buttons, or the other way round.</summary>
        void SetHowToPlayVisible(bool visible);

        void SetQuitVisible(bool visible);
    }
}
