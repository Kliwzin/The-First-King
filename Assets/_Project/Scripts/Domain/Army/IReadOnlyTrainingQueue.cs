using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// Read-only view of the barracks training queue. Used by whoever only displays it.
    /// </summary>
    public interface IReadOnlyTrainingQueue
    {
        /// <summary>
        /// Raised after troops join or leave the queue.
        /// </summary>
        event Action Changed;

        /// <summary>
        /// The troops waiting to be trained, one entry per troop, in the order they will finish.
        /// </summary>
        IReadOnlyList<IUnitDefinition> Pending { get; }
    }
}
