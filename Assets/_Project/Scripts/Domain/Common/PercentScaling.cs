using System;

namespace TheFirstKing.Domain.Common
{
    /// <summary>
    /// Scales a whole number by a percentage, rounding to the nearest whole number (a half goes up):
    /// 9 × 150% = 13,5 → 14. Shared by the counters, the charge and the enemy growth, so all of them
    /// round the same way.
    /// </summary>
    /// <remarks>
    /// Whole-number arithmetic, never <c>float</c>, so the same battle always gives the same numbers.
    /// Building prices round up instead and keep their own arithmetic in <c>BuildingCostCalculator</c>.
    /// </remarks>
    internal static class PercentScaling
    {
        // 100% = ×1; half of it decides the rounding. Arithmetic, not balance numbers.
        private const int Whole = 100;
        private const int Half = Whole / 2;

        /// <summary>
        /// <paramref name="value"/> × <paramref name="percent"/>%, rounded to the nearest whole number.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when an argument is negative.</exception>
        public static int Apply(int value, int percent)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The value cannot be negative.");
            }

            if (percent < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(percent), percent, "A percentage cannot be negative.");
            }

            // long: a large value times a large percentage must not overflow before the division.
            return checked((int)(((long)value * percent + Half) / Whole));
        }
    }
}
