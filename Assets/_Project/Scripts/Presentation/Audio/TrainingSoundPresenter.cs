using System;
using TheFirstKing.Domain.Army;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Plays a troop's "select" sound when it joins the training queue (a click in the barracks).
    /// Troops leaving the queue when the day passes are silent.
    /// </summary>
    public sealed class TrainingSoundPresenter : IDisposable
    {
        private readonly IReadOnlyTrainingQueue _queue;
        private readonly IUnitSounds _units;
        private readonly ISfxPlayer _sfx;
        private int _pending;
        private bool _isDisposed;

        public TrainingSoundPresenter(IReadOnlyTrainingQueue queue, IUnitSounds units, ISfxPlayer sfx)
        {
            _queue = queue ?? throw new ArgumentNullException(nameof(queue));
            _units = units ?? throw new ArgumentNullException(nameof(units));
            _sfx = sfx ?? throw new ArgumentNullException(nameof(sfx));

            _pending = _queue.Pending.Count;
            _queue.Changed += HandleChanged;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _queue.Changed -= HandleChanged;
            _isDisposed = true;
        }

        private void HandleChanged()
        {
            int pending = _queue.Pending.Count;
            if (pending > _pending)
            {
                // The queue is FIFO: the troop just trained is the last one.
                _sfx.Play(_units.GetSelect(_queue.Pending[pending - 1]));
            }

            _pending = pending;
        }
    }
}
