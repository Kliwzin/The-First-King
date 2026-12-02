using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The player's troops as the barracks and the reserve see them: the list is the unlocked troops (it grows when
    /// a conquered region unlocks one — T75), and the names come from a catalog of every troop the player can ever have.
    /// </summary>
    public sealed class UnlockedUnitCatalog : IUnitCatalog
    {
        private readonly IReadOnlyUnitUnlocks _unlocks;
        private readonly IUnitCatalog _names;

        /// <param name="unlocks">Which troops are unlocked, in display order.</param>
        /// <param name="names">Names of every troop the player can unlock (the starting ones and the region rewards).</param>
        public UnlockedUnitCatalog(IReadOnlyUnitUnlocks unlocks, IUnitCatalog names)
        {
            _unlocks = unlocks ?? throw new ArgumentNullException(nameof(unlocks));
            _names = names ?? throw new ArgumentNullException(nameof(names));
        }

        /// <summary>The unlocked troops, read live: starting ones first, then in the order they were unlocked.</summary>
        public IReadOnlyList<IUnitDefinition> Units => _unlocks.Units;

        public string GetDisplayName(IUnitDefinition unit)
        {
            return _names.GetDisplayName(unit);
        }
    }
}
