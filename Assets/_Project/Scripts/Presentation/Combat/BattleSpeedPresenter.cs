using System;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The speed button while a battle plays: applies the chosen speed to the playback, shows it ("1x", "2x")
    /// and goes to the next speed on each click. Hidden when there is a single speed and when the battle ends.
    /// </summary>
    public sealed class BattleSpeedPresenter : IDisposable
    {
        private readonly BattleSpeed _speed;
        private readonly BattlePlayback _playback;
        private readonly IBattleSpeedView _view;

        /// <param name="speed">The speed of the campaign; the choice outlives this battle.</param>
        /// <param name="playback">The battle being played.</param>
        public BattleSpeedPresenter(BattleSpeed speed, BattlePlayback playback, IBattleSpeedView view)
        {
            _speed = speed ?? throw new ArgumentNullException(nameof(speed));
            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            ApplySpeed();
            _view.SetVisible(_speed.CanChange && !_playback.IsFinished);
            _view.Clicked += HandleClicked;
            _playback.Finished += HandleFinished;
        }

        public void Dispose()
        {
            _view.Clicked -= HandleClicked;
            _playback.Finished -= HandleFinished;
        }

        private void ApplySpeed()
        {
            _playback.SetSpeedMultiplier(_speed.Multiplier);
            _view.SetLabel(UiText.BattleSpeed(_speed.Multiplier));
        }

        private void HandleClicked()
        {
            // The button can still report a click in the same frame it is hidden.
            if (!_speed.CanChange || _playback.IsFinished)
            {
                return;
            }

            _speed.Next();
            ApplySpeed();
        }

        private void HandleFinished(BattleOutcome outcome)
        {
            _view.SetVisible(false);
        }
    }
}
