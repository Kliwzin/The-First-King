using System;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// Enemy growth phase of "Passar o dia" (GDD §8): on entering the configured days, the enemy garrisons
    /// grow stronger, cumulatively over their base and up to a limit (doc 03: +10% on days 11, 21, 31, 41 and 51).
    /// </summary>
    /// <remarks>
    /// This class only counts the growths and tells the strength of the day. The strength is applied when a
    /// battle opens, to the copies of the garrison's stats (<c>BattleUnit</c>, T50): the troop assets never change,
    /// and a region that holds out keeps growing with the others.
    /// The settings are read once, when the phase is created.
    /// </remarks>
    public sealed class EnemyGrowthPhase : IDayTickable, IReadOnlyEnemyGrowth
    {
        private readonly int _intervalDays;
        private readonly int _percent;
        private readonly int _maxCount;

        /// <summary>
        /// Creates the phase with the enemies at their base strength.
        /// </summary>
        /// <param name="settings">Interval, percentage and limit of the growth.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when a setting is out of range.</exception>
        public EnemyGrowthPhase(IEnemyGrowthSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (settings.EnemyGrowthIntervalDays < 1)
            {
                throw new ArgumentException($"{nameof(IEnemyGrowthSettings.EnemyGrowthIntervalDays)} is {settings.EnemyGrowthIntervalDays}; the minimum is 1.", nameof(settings));
            }

            if (settings.EnemyGrowthPercent < 0)
            {
                throw new ArgumentException($"{nameof(IEnemyGrowthSettings.EnemyGrowthPercent)} is {settings.EnemyGrowthPercent}; it cannot be negative.", nameof(settings));
            }

            if (settings.EnemyGrowthMaxCount < 0)
            {
                throw new ArgumentException($"{nameof(IEnemyGrowthSettings.EnemyGrowthMaxCount)} is {settings.EnemyGrowthMaxCount}; it cannot be negative.", nameof(settings));
            }

            _intervalDays = settings.EnemyGrowthIntervalDays;
            _percent = settings.EnemyGrowthPercent;
            _maxCount = settings.EnemyGrowthMaxCount;
        }

        /// <inheritdoc />
        public event Action<int> Grew;

        /// <inheritdoc />
        public DayPhase Phase => DayPhase.EnemyGrowth;

        /// <inheritdoc />
        public int GrowthCount { get; private set; }

        /// <inheritdoc />
        public int StrengthPercent => DamageModifier.NeutralPercent + GrowthCount * _percent;

        /// <inheritdoc />
        public bool TryGetNextGrowthDay(out int day)
        {
            if (GrowthCount >= _maxCount)
            {
                day = 0;
                return false;
            }

            day = GrowthDay(GrowthCount + 1);
            return true;
        }

        /// <inheritdoc />
        public void OnDayAdvanced(int newDay)
        {
            // Days passed since the first one, in whole intervals: day 11 → 1, day 20 → 1, day 21 → 2.
            int reached = Math.Max(0, newDay - GameCalendar.FirstDay) / _intervalDays;
            int growthCount = Math.Min(reached, _maxCount);
            if (growthCount <= GrowthCount)
            {
                return;
            }

            GrowthCount = growthCount;
            Grew?.Invoke(StrengthPercent);
        }

        private int GrowthDay(int growthNumber)
        {
            return GameCalendar.FirstDay + growthNumber * _intervalDays;
        }
    }
}
