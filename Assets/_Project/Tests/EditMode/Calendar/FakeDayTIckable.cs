using System;
using TheFirstKing.Domain.Calendar;

namespace TheFirstKing.Tests.EditMode.Calendar
{
    /// <summary>
    /// Hand-written fake: runs a callback when the day advances, so each test decides what to record.
    /// </summary>
    internal sealed class FakeDayTickable : IDayTickable
    {
        private readonly Action<int> _onDayAdvanced;

        public FakeDayTickable(DayPhase phase, Action<int> onDayAdvanced)
        {
            Phase = phase;
            _onDayAdvanced = onDayAdvanced ?? throw new ArgumentNullException(nameof(onDayAdvanced));
        }

        public DayPhase Phase { get; }

        public void OnDayAdvanced(int newDay)
        {
            _onDayAdvanced(newDay);
        }
    }
}
