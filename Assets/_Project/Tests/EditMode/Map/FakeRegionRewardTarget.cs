using System.Collections.Generic;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Tests.EditMode.Map
{
    /// <summary>
    /// Hand-written fake: records what the rewards asked for.
    /// </summary>
    internal sealed class FakeRegionRewardTarget : IRegionRewardTarget
    {
        public List<ResourceAmount> Incomes { get; } = new List<ResourceAmount>();

        public List<IUnitDefinition> UnlockedUnits { get; } = new List<IUnitDefinition>();

        public void AddDailyIncome(ResourceAmount income)
        {
            Incomes.Add(income);
        }

        public void UnlockUnit(IUnitDefinition unit)
        {
            UnlockedUnits.Add(unit);
        }
    }
}
