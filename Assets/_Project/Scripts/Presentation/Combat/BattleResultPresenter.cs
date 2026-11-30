using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The end of a battle against a region (GDD §4 and §11): as soon as the battle ends, applies the result
    /// (survivors back to the reserve, the region conquered on a victory) and shows the result panel —
    /// victory or defeat, the reward, who came back and who was lost. "Continuar" raises <see cref="Continued"/>;
    /// closing the battle scene is the Composition Root's job.
    /// </summary>
    /// <remarks>
    /// The result is applied when the battle ends, not when the player clicks "Continuar", so the game is
    /// already up to date while the panel is on screen.
    /// </remarks>
    public sealed class BattleResultPresenter : IDisposable
    {
        private readonly IRegionDefinition _region;
        private readonly BattlePlayback _playback;
        private readonly BattleResultService _results;
        private readonly IRegionCatalog _regions;
        private readonly IUnitCatalog _units;
        private readonly IBattleResultView _view;

        /// <param name="region">The region being attacked.</param>
        /// <param name="units">Names the player's troops.</param>
        public BattleResultPresenter(
            IRegionDefinition region,
            BattlePlayback playback,
            BattleResultService results,
            IRegionCatalog regions,
            IUnitCatalog units,
            IBattleResultView view)
        {
            _region = region ?? throw new ArgumentNullException(nameof(region));
            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
            _results = results ?? throw new ArgumentNullException(nameof(results));
            _regions = regions ?? throw new ArgumentNullException(nameof(regions));
            _units = units ?? throw new ArgumentNullException(nameof(units));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _view.SetVisible(false);
            _playback.Finished += HandleFinished;
            _view.ContinueClicked += HandleContinueClicked;
        }

        /// <summary>
        /// Raised when the player clicks "Continuar" after the battle ended.
        /// </summary>
        public event Action Continued;

        /// <summary>
        /// What came out of the battle. <c>null</c> until it ends.
        /// </summary>
        public BattleReport Report { get; private set; }

        public void Dispose()
        {
            _playback.Finished -= HandleFinished;
            _view.ContinueClicked -= HandleContinueClicked;
        }

        private void HandleFinished(BattleOutcome outcome)
        {
            Report = _results.Apply(_region, _playback.Simulation);

            string regionName = _regions.GetDisplayName(_region);
            var lines = new List<string>();
            if (Report.IsVictory)
            {
                lines.Add(UiText.RegionConquered(regionName));
                lines.Add(UiText.RegionReward(_regions.GetRewardText(_region)));
            }
            else
            {
                lines.Add(UiText.RegionHeld(regionName));
            }

            lines.Add(UiText.Survivors(Names(Report.Survivors)));
            lines.Add(UiText.Losses(Names(Report.Losses)));

            _view.SetTitle(UiText.BattleResult(outcome));
            _view.SetDetails(UiText.Lines(lines));
            _view.SetVisible(true);
        }

        private List<string> Names(IReadOnlyList<UnitCount> counts)
        {
            var names = new List<string>(counts.Count);
            foreach (UnitCount count in counts)
            {
                names.Add(UiText.UnitCount(_units.GetDisplayName(count.Unit), count.Count));
            }

            return names;
        }

        private void HandleContinueClicked()
        {
            // Only once the battle has ended: before that the panel is hidden.
            if (Report == null)
            {
                return;
            }

            Continued?.Invoke();
        }
    }
}
