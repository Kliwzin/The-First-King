using System;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// The main menu (GDD §4), on screen when the game starts: "Jogar" closes it and shows the map, "Como jogar" shows
    /// the how-to-play page and "Créditos" the credits (each "Voltar" brings the buttons back; only one page is on at a
    /// time), "Sair" asks to close the game through
    /// <see cref="QuitRequested"/>; closing it is the Composition Root's job.
    /// </summary>
    /// <remarks>
    /// The campaign is already set up behind the menu: nothing happens in it until the player clicks, because the
    /// days only pass with "Passar o dia". "Sair" is hidden where a game cannot close itself (a browser tab).
    /// </remarks>
    public sealed class MainMenuPresenter : IDisposable
    {
        private readonly IMainMenuView _view;
        private readonly bool _canQuit;

        /// <param name="canQuit"><c>false</c> where the game cannot close itself (WebGL): "Sair" is hidden.</param>
        public MainMenuPresenter(IMainMenuView view, bool canQuit)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _canQuit = canQuit;

            _view.SetQuitVisible(_canQuit);
            _view.SetCreditsVisible(false);
            _view.SetHowToPlayVisible(false);
            _view.SetVisible(true);

            _view.PlayClicked += HandlePlayClicked;
            _view.HowToPlayClicked += HandleHowToPlayClicked;
            _view.HowToPlayBackClicked += HandleHowToPlayBackClicked;
            _view.CreditsClicked += HandleCreditsClicked;
            _view.CreditsBackClicked += HandleCreditsBackClicked;
            _view.QuitClicked += HandleQuitClicked;
        }

        /// <summary>
        /// Raised when the player clicks "Sair" where the game can close itself.
        /// </summary>
        public event Action QuitRequested;

        public void Dispose()
        {
            _view.PlayClicked -= HandlePlayClicked;
            _view.HowToPlayClicked -= HandleHowToPlayClicked;
            _view.HowToPlayBackClicked -= HandleHowToPlayBackClicked;
            _view.CreditsClicked -= HandleCreditsClicked;
            _view.CreditsBackClicked -= HandleCreditsBackClicked;
            _view.QuitClicked -= HandleQuitClicked;
        }

        private void HandlePlayClicked()
        {
            _view.SetVisible(false);
        }

        private void HandleHowToPlayClicked()
        {
            _view.SetCreditsVisible(false);
            _view.SetHowToPlayVisible(true);
        }

        private void HandleHowToPlayBackClicked()
        {
            _view.SetHowToPlayVisible(false);
        }

        private void HandleCreditsClicked()
        {
            _view.SetHowToPlayVisible(false);
            _view.SetCreditsVisible(true);
        }

        private void HandleCreditsBackClicked()
        {
            _view.SetCreditsVisible(false);
        }

        private void HandleQuitClicked()
        {
            // The button is hidden where quitting is impossible; this guards a click that still gets through.
            if (!_canQuit)
            {
                return;
            }

            QuitRequested?.Invoke();
        }
    }
}
