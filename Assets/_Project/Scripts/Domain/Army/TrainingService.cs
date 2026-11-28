using System;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// Orders troops at the barracks: charges the training price and puts the troop in the queue.
    /// The troop joins the reserve when the training phase reaches it.
    /// </summary>
    public sealed class TrainingService
    {
        private readonly IResourceWallet _wallet;
        private readonly ITrainingQueue _queue;

        /// <summary>
        /// Creates the service.
        /// </summary>
        /// <param name="wallet">The player's resources, used to pay.</param>
        /// <param name="queue">Where the ordered troops wait.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is <c>null</c>.</exception>
        public TrainingService(IResourceWallet wallet, ITrainingQueue queue)
        {
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _queue = queue ?? throw new ArgumentNullException(nameof(queue));
        }

        /// <summary>
        /// Pays for one troop and puts it at the end of the training queue.
        /// </summary>
        /// <param name="unit">The kind of troop to train.</param>
        /// <returns><c>true</c> when the troop was ordered; <c>false</c> when the player cannot
        /// afford it, in which case nothing changes.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is <c>null</c>.</exception>
        public bool TryTrain(IUnitDefinition unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (!_wallet.TrySpend(unit.TrainingCost))
            {
                return false;
            }

            _queue.Enqueue(unit);
            return true;
        }
    }
}
