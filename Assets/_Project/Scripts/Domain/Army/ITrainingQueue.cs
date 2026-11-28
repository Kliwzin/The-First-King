using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// The barracks training queue with permission to change it. Used by the training
    /// service (adds troops) and by the training phase (takes the finished ones out).
    /// </summary>
    public interface ITrainingQueue : IReadOnlyTrainingQueue
    {
        /// <summary>
        /// Puts one troop at the end of the queue. Paying for it is the caller's responsibility.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is <c>null</c>.</exception>
        void Enqueue(IUnitDefinition unit);

        /// <summary>
        /// Takes troops out of the front of the queue, first in, first out.
        /// </summary>
        /// <param name="maxCount">The most troops to take. Must be zero or greater.</param>
        /// <returns>Up to <paramref name="maxCount"/> troops; fewer when the queue is shorter.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxCount"/> is negative.</exception>
        IReadOnlyList<IUnitDefinition> DequeueUpTo(int maxCount);
    }
}
