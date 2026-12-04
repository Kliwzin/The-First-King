using System;
using TheFirstKing.Domain.Game;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The end of the campaign by time (the 60 days are over): the music stops and the defeat jingle plays.
    /// A victory needs nothing here — it happens inside the last battle, whose victory jingle is already playing (T74).
    /// </summary>
    public sealed class GameOverSoundPresenter : IDisposable
    {
        private readonly IReadOnlyGameSession _session;
        private readonly GameMusic _music;
        private readonly IBattleSounds _battle;
        private readonly ISfxPlayer _sfx;
        private bool _isDisposed;

        public GameOverSoundPresenter(IReadOnlyGameSession session, GameMusic music, IBattleSounds battle, ISfxPlayer sfx)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _music = music ?? throw new ArgumentNullException(nameof(music));
            _battle = battle ?? throw new ArgumentNullException(nameof(battle));
            _sfx = sfx ?? throw new ArgumentNullException(nameof(sfx));

            _session.Ended += HandleEnded;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _session.Ended -= HandleEnded;
            _isDisposed = true;
        }

        private void HandleEnded(GameOutcome outcome)
        {
            if (outcome != GameOutcome.Defeat)
            {
                return;
            }

            _music.Stop();
            _sfx.Play(_battle.Defeat);
        }
    }
}
