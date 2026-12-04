using System;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    internal sealed class FakeDeployFeedback : IDeployFeedback
    {
        public event Action<IUnitDefinition> TroopRemoved;

        public event Action<IUnitDefinition> TroopMoved;

        public void Remove(IUnitDefinition unit)
        {
            TroopRemoved?.Invoke(unit);
        }

        public void Move(IUnitDefinition unit)
        {
            TroopMoved?.Invoke(unit);
        }
    }
}
