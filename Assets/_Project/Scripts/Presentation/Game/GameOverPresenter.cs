using System;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Game;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// Shows the end of the game screen when the campaign ends (T74): the final victory (every region conquered, and
    /// in how many days) or the defeat (time up, and how many regions were the player's). "Jogar de novo" only asks
    /// for a new campaign through <see cref="PlayAgainRequested"/>; starting it is the Composition Root's job.
    /// </summary>
    /// <remarks>
    /// The panel lives in the Main scene. A victory ends the campaign during the battle, while the Main scene is hidden:
    /// the panel is switched on then, but only shows up when "Continuar" brings the Main scene back. A defeat ends it
    /// while the day passes, and the panel shows up at once.
    /// </remarks>
    public sealed class GameOverPresenter : IDisposable
    {
        private readonly IReadOnlyGameSession _session;
        private readonly IReadOnlyConquest _conquest;
        private readonly IReadOnlyGameCalendar _calendar;
        private readonly IGameOverView _view;
        private bool _isDisposed;

        public GameOverPresenter(IReadOnlyGameSession session, IReadOnlyConquest conquest, IReadOnlyGameCalendar calendar, IGameOverView view)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _conquest = conquest ?? throw new ArgumentNullException(nameof(conquest));
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _session.Ended += HandleEnded;
            _view.PlayAgainClicked += HandlePlayAgainClicked;

            if (_session.IsOver)
            {
                Show(_session.Outcome);
            }
            else
            {
                _view.SetVisible(false);
            }
        }

        /// <summary>Raised when the player asks for a new campaign, only after the campaign has ended.</summary>
        public event Action PlayAgainRequested;

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _session.Ended -= HandleEnded;
            _view.PlayAgainClicked -= HandlePlayAgainClicked;
            _isDisposed = true;
        }

        private void HandleEnded(GameOutcome outcome)
        {
            Show(outcome);
        }

        private void HandlePlayAgainClicked()
        {
            if (_session.IsOver)
            {
                PlayAgainRequested?.Invoke();
            }
        }

        private void Show(GameOutcome outcome)
        {
            _view.SetTitle(UiText.GameOverTitle(outcome));
            if (outcome == GameOutcome.Victory)
            {
                // The campaign is won during a day, so the current day is the number of days it took.
                _view.SetDetails(UiText.GameOverVictoryDetails(_conquest.Regions.Count, _calendar.CurrentDay));
            }
            else
            {
                _view.SetDetails(UiText.GameOverDefeatDetails(_conquest.OwnedRegions.Count, _conquest.Regions.Count, _calendar.TotalDays));
            }

            _view.SetVisible(true);
        }
    }
}
