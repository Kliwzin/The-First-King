using System;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Tests.EditMode.Army
{
    /// <summary>
    /// Hand-written fake: a troop definition whose training cost each test sets directly.
    /// </summary>
    internal sealed class FakeUnitDefinition : IUnitDefinition
    {
        public FakeUnitDefinition(ResourceCost trainingCost)
        {
            TrainingCost = trainingCost ?? throw new ArgumentNullException(nameof(trainingCost));
        }

        public ResourceCost TrainingCost { get; }
    }
}
