using System;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// Shows "Dia X/60" and turns a click on the button into a day advance.
    /// It receives the full calendar interface, not the read-only one,
    /// because this panel is the one that passes the day.
    /// </summary>
    public sealed class DayPanelPresenter : IDisposable
    {
        private readonly IGameCalendar _calendar;
        private readonly IDayPanelView _view;
        private bool _isDisposed;

        public DayPanelPresenter(IGameCalendar calendar, IDayPanelView view)
        {
            _calendar = calendar ?? throw new ArgumentNullException(nameof(calendar));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _calendar.DayAdvanced += HandleDayAdvanced;
            _view.PassDayClicked += HandlePassDayClicked;
            Refresh();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _calendar.DayAdvanced -= HandleDayAdvanced;
            _view.PassDayClicked -= HandlePassDayClicked;
            _isDisposed = true;
        }

        private void HandlePassDayClicked()
        {
            // Returns false once time is up; by then the button is already disabled.
            _ = _calendar.TryAdvanceDay();
        }

        private void HandleDayAdvanced(int newDay)
        {
            Refresh();
        }

        private void Refresh()
        {
            // After the last day the calendar moves to TotalDays + 1 and flags IsTimeUp (T28).
            // The HUD keeps showing the last playable day instead of "61/60".
            int shownDay = Math.Min(_calendar.CurrentDay, _calendar.TotalDays);
            _view.SetDayText(UiText.Day(shownDay, _calendar.TotalDays));
            _view.SetPassDayInteractable(!_calendar.IsTimeUp);
        }
    }
}
