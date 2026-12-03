using System;
using TheFirstKing.Domain.Buildings;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// What the village produced when the day passed, for whoever shows it (the collection animation on the board).
    /// Read only: listening never changes the production.
    /// </summary>
    public interface IVillageProduction
    {
        /// <summary>
        /// Raised once for each building that added resources in the production phase, in the order of the village's
        /// buildings, right after its resources were added.
        /// </summary>
        event Action<Building> BuildingProduced;
    }
}
