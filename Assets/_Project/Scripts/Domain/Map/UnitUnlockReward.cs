using System;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// A region reward that lets the barracks train a new kind of troop
    /// (GDD §5: Viseu → Machadeiro, Coimbra → Cavaleiro, Leiria → Besteiro, Santarém → Templário, Lisboa → Manganela).
    /// </summary>
    /// <remarks>
    /// Only holds the troop; the target decides how the unlocked troops are kept.
    /// </remarks>
    public sealed class UnitUnlockReward : IRegionReward
    {
        /// <summary>
        /// Creates the reward.
        /// </summary>
        /// <param name="unit">The troop to unlock.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        public UnitUnlockReward(IUnitDefinition unit)
        {
            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
        }

        /// <summary>
        /// The troop to unlock.
        /// </summary>
        public IUnitDefinition Unit { get; }

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="target"/> is null.</exception>
        public void Grant(IRegionRewardTarget target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            target.UnlockUnit(Unit);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"Unlock {Unit}";
        }
    }
}
