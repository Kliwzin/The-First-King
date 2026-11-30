using System;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Scales damage by a percentage in whole numbers, rounding to the nearest point (a half goes up):
    /// 9 × 150% = 13,5 → 14. Shared by the counters and the charge so both round the same way.
    /// </summary>
    internal static class DamageScaling
    {
        // 100% = ×1; half of it decides the rounding. Arithmetic, not balance numbers.
        private const int Whole = 100;
        private const int Half = Whole / 2;

        /// <summary>
        /// <paramref name="damage"/> × <paramref name="percent"/>%, rounded to the nearest whole number.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when an argument is negative.</exception>
        public static int Apply(int damage, int percent)
        {
            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), damage, "Damage cannot be negative.");
            }

            if (percent < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(percent), percent, "A percentage cannot be negative.");
            }

            // long: a large damage times a large percentage must not overflow before the division.
            return checked((int)(((long)damage * percent + Half) / Whole));
        }
    }
}
