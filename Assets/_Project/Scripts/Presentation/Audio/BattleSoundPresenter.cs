using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The sounds of a battle, decided from the replay's events (T118): the horn when it starts, each troop's attack
    /// and death, and the victory or defeat jingle (with the music stopped) when it ends. In one tick, the same sound
    /// starts at most <see cref="IBattleSounds.MaxSameSoundPerTick"/> times; an area attack (the Manganela) hits
    /// several troops but sounds once — the shot, and the impact a moment later.
    /// </summary>
    /// <remarks>Created when the battle starts ("Confirmar"), so the horn plays right away.</remarks>
    public sealed class BattleSoundPresenter : IDisposable
    {
        private readonly BattlePlayback _playback;
        private readonly IUnitSounds _units;
        private readonly IBattleSounds _battle;
        private readonly GameMusic _music;
        private readonly ISfxPlayer _sfx;
        private readonly SoundVoiceLimiter _limiter;
        private readonly HashSet<BattleUnit> _areaShotsThisTick = new HashSet<BattleUnit>();
        private bool _isDisposed;

        public BattleSoundPresenter(BattlePlayback playback, IUnitSounds units, IBattleSounds battle, GameMusic music, ISfxPlayer sfx)
        {
            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
            _units = units ?? throw new ArgumentNullException(nameof(units));
            _battle = battle ?? throw new ArgumentNullException(nameof(battle));
            _music = music ?? throw new ArgumentNullException(nameof(music));
            _sfx = sfx ?? throw new ArgumentNullException(nameof(sfx));
            _limiter = new SoundVoiceLimiter(_battle.MaxSameSoundPerTick);

            _playback.Ticked += HandleTicked;
            _playback.Finished += HandleFinished;
            _sfx.Play(_battle.BattleStart);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _playback.Ticked -= HandleTicked;
            _playback.Finished -= HandleFinished;
            _isDisposed = true;
        }

        private void HandleTicked(IReadOnlyList<BattleEvent> events)
        {
            _limiter.StartBatch();
            _areaShotsThisTick.Clear();

            foreach (BattleEvent battleEvent in events)
            {
                switch (battleEvent)
                {
                    case UnitAttackedEvent attacked:
                        PlayAttack(attacked.Unit);
                        break;
                    case UnitDiedEvent died:
                        PlayLimited(_units.GetDeath(died.Unit.Definition), 0f);
                        break;
                }
            }
        }

        private void PlayAttack(BattleUnit attacker)
        {
            if (attacker.AreaRadius > 0)
            {
                // One event per victim (T73): the shot and the impact sound once per attacker and tick.
                if (!_areaShotsThisTick.Add(attacker))
                {
                    return;
                }

                PlayLimited(_units.GetAttack(attacker.Definition), 0f);
                PlayLimited(_units.GetAreaImpact(attacker.Definition), _battle.AreaImpactDelaySeconds);
                return;
            }

            PlayLimited(_units.GetAttack(attacker.Definition), 0f);
        }

        private void PlayLimited(SoundCue cue, float delaySeconds)
        {
            if (cue.IsEmpty || !_limiter.TryAcquire(cue))
            {
                return;
            }

            if (delaySeconds > 0f)
            {
                _sfx.PlayDelayed(cue, delaySeconds);
            }
            else
            {
                _sfx.Play(cue);
            }
        }

        private void HandleFinished(BattleOutcome outcome)
        {
            _music.Stop();
            _sfx.Play(outcome == BattleOutcome.AttackerVictory ? _battle.Victory : _battle.Defeat);
        }
    }
}
