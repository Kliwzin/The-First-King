using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// The troops ordered at the barracks and not trained yet, in order.
    /// It only keeps the order: it does not charge prices or know the daily capacity.
    /// </summary>
    public sealed class TrainingQueue : ITrainingQueue
    {
        private readonly List<IUnitDefinition> _pending = new List<IUnitDefinition>();

        /// <inheritdoc />
        public event Action Changed;

        /// <inheritdoc />
        public IReadOnlyList<IUnitDefinition> Pending => _pending;

        /// <inheritdoc />
        public void Enqueue(IUnitDefinition unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            _pending.Add(unit);
            Changed?.Invoke();
        }

        /// <inheritdoc />
        public IReadOnlyList<IUnitDefinition> DequeueUpTo(int maxCount)
        {
            if (maxCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxCount), maxCount, "Cannot take a negative number of troops.");
            }

            int count = Math.Min(maxCount, _pending.Count);
            if (count == 0)
            {
                return Array.Empty<IUnitDefinition>();
            }

            IUnitDefinition[] taken = _pending.GetRange(0, count).ToArray();
            _pending.RemoveRange(0, count);
            Changed?.Invoke();
            return taken;
        }
    }
}
