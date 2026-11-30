using System;

namespace TheFirstKing.Domain.Units
{
    /// <summary>
    /// A counter of one kind of troop (doc 03): its damage against units of
    /// <see cref="TargetClass"/> is scaled by <see cref="Percent"/>. Immutable.
    /// </summary>
    /// <remarks>
    /// Percentages keep the arithmetic in whole numbers: ×1,25 is 125, ×2 is 200.
    /// </remarks>
    public readonly struct DamageModifier : IEquatable<DamageModifier>
    {
        /// <summary>
        /// The percentage that leaves damage unchanged (×1). Also the "no charge" value of
        /// <see cref="IUnitDefinition.ChargeDamagePercent"/>.
        /// </summary>
        public const int NeutralPercent = 100;

        /// <summary>
        /// Creates a counter.
        /// </summary>
        /// <param name="targetClass">The class the bonus applies to.</param>
        /// <param name="percent">Damage against that class, in percent of the base damage. At least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="percent"/> is less than 1.</exception>
        public DamageModifier(UnitClass targetClass, int percent)
        {
            // 0 would silently turn a troop harmless against a class: almost always an empty Inspector row.
            if (percent < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(percent), percent, "A damage modifier must be at least 1%.");
            }

            TargetClass = targetClass;
            Percent = percent;
        }

        /// <summary>
        /// The class the bonus applies to.
        /// </summary>
        public UnitClass TargetClass { get; }

        /// <summary>
        /// Damage against <see cref="TargetClass"/>, in percent of the base damage (150 = ×1,5).
        /// </summary>
        public int Percent { get; }

        /// <summary>
        /// Two counters are equal when they have the same class and percentage.
        /// </summary>
        public static bool operator ==(DamageModifier left, DamageModifier right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Two counters differ when the class or the percentage differs.
        /// </summary>
        public static bool operator !=(DamageModifier left, DamageModifier right)
        {
            return !left.Equals(right);
        }

        /// <inheritdoc />
        public bool Equals(DamageModifier other)
        {
            return TargetClass == other.TargetClass && Percent == other.Percent;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is DamageModifier other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(TargetClass, Percent);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"{Percent}% vs {TargetClass}";
        }
    }
}
