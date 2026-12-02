using System;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Game;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// The enemy growth line of the HUD (GDD §4): how much stronger the Moors already are and how many days are left
    /// until they grow again ("Mouros +10% · mais fortes em 7 dias"), or their final strength when they will not grow
    /// again before the campaign ends.
    /// </summary>
    /// <remarks>
    /// Redrawn on <see cref="IReadOnlyGameCalendar.DayAdvanced"/>, which comes after every phase of the day,
    /// so the growth of the new day and the new day number are both in place.
    /// </remarks>
    public sealed class EnemyGrowthPresenter : IDisposable
    {
        private readonly IReadOnlyGameCalendar _calendar;
        private readonly IReadOnlyEnemyGrowth _growth;
        private readonly ITextView _view;
        private bool _isDisposed;

        public EnemyGrowthPresenter(IReadOnlyGameCalendar calendar, IReadOnlyEnemyGrowth growth, ITextView view)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _growth = growth ?? throw new ArgumentNullException(nameof(growth));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _calendar.DayAdvanced += HandleDayAdvanced;
            Refresh();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _calendar.DayAdvanced -= HandleDayAdvanced;
            _isDisposed = true;
        }

        private void HandleDayAdvanced(int newDay)
        {
            Refresh();
        }

        private void Refresh()
        {
            // A growth scheduled after the last day never happens: from then on the strength is final.
            if (_growth.TryGetNextGrowthDay(out int nextGrowthDay) && nextGrowthDay <= _calendar.TotalDays)
            {
                _view.SetText(UiText.EnemyGrowthCountdown(_growth.StrengthPercent, nextGrowthDay - _calendar.CurrentDay));
            }
            else
            {
                _view.SetText(UiText.EnemyGrowthFinal(_growth.StrengthPercent));
            }
        }
    }
}
