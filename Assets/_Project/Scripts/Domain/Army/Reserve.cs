using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// The single army reserve, kept in Guimarães: how many troops of each kind are ready for battle.
    /// It only counts troops: it does not know how they were trained or where they will fight.
    /// </summary>
    public sealed class Reserve : IReserve
    {
        private readonly Dictionary<IUnitDefinition, int> _counts = new Dictionary<IUnitDefinition, int>();

        /// <inheritdoc />
        public event Action<IUnitDefinition, int> CountChanged;

        /// <inheritdoc />
        public int GetCount(IUnitDefinition unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            return _counts.TryGetValue(unit, out int count) ? count : 0;
        }

        /// <inheritdoc />
        public void Add(IUnitDefinition unit, int count)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Cannot add a negative number of troops.");
            }

            if (count == 0)
            {
                return;
            }

            int newCount = GetCount(unit) + count;
            _counts[unit] = newCount;
            CountChanged?.Invoke(unit, newCount);
        }

        /// <inheritdoc />
        public bool TryRemove(IUnitDefinition unit, int count)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Cannot remove a negative number of troops.");
            }

            int currentCount = GetCount(unit);
            if (count > currentCount)
            {
                return false;
            }

            if (count == 0)
            {
                return true;
            }

            int newCount = currentCount - count;
            _counts[unit] = newCount;
            CountChanged?.Invoke(unit, newCount);
            return true;
        }
    }
}
