using System;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Sounds of the deploy (T118, T121): a troop placed on the grid or moved to another tile plays its "select" sound;
    /// a troop sent back to the reserve (dragged off the grid or right-clicked) plays the click. A new troop is noticed in
    /// the deploy itself (it is always added at the end of the deploy order — T55); moves and removals come from the
    /// presenter that reads the pointer (<see cref="IDeployFeedback"/>), so "Voltar", which returns everyone at once,
    /// only plays its button click.
    /// </summary>
    public sealed class DeploySoundPresenter : IDisposable
    {
        private readonly BattleDeployment _deployment;
        private readonly IDeployFeedback _feedback;
        private readonly IUnitSounds _units;
        private readonly IInterfaceSounds _interface;
        private readonly ISfxPlayer _sfx;
        private int _placed;
        private bool _isDisposed;

        public DeploySoundPresenter(
            BattleDeployment deployment,
            IDeployFeedback feedback,
            IUnitSounds units,
            IInterfaceSounds interfaceSounds,
            ISfxPlayer sfx)
        {
            _deployment = deployment ?? throw new ArgumentNullException(nameof(deployment));
            _feedback = feedback ?? throw new ArgumentNullException(nameof(feedback));
            _units = units ?? throw new ArgumentNullException(nameof(units));
            _interface = interfaceSounds ?? throw new ArgumentNullException(nameof(interfaceSounds));
            _sfx = sfx ?? throw new ArgumentNullException(nameof(sfx));

            _placed = _deployment.Attackers.Count;
            _deployment.Changed += HandleChanged;
            _feedback.TroopMoved += HandleTroopMoved;
            _feedback.TroopRemoved += HandleTroopRemoved;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _deployment.Changed -= HandleChanged;
            _feedback.TroopMoved -= HandleTroopMoved;
            _feedback.TroopRemoved -= HandleTroopRemoved;
            _isDisposed = true;
        }

        private void HandleChanged()
        {
            int placed = _deployment.Attackers.Count;
            if (placed > _placed && !_deployment.IsConfirmed)
            {
                _sfx.Play(_units.GetSelect(_deployment.Attackers[placed - 1].Unit));
            }

            _placed = placed;
        }

        private void HandleTroopMoved(IUnitDefinition unit)
        {
            _sfx.Play(_units.GetSelect(unit));
        }

        private void HandleTroopRemoved(IUnitDefinition unit)
        {
            _sfx.Play(_interface.Click);
        }
    }
}
