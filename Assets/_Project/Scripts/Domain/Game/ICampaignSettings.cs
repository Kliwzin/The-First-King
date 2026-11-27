using System.Collections.Generic;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// Campaign-wide numbers needed to start a new game: what the player owns on day 1
    /// and how many days the campaign lasts.
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by the Data layer, so the rules never
    /// depend on ScriptableObjects or on the engine.
    /// </remarks>
    public interface ICampaignSettings
    {
        /// <summary>Resources the player owns at the start of day 1.</summary>
        IReadOnlyList<ResourceAmount> StartingResources { get; }

        /// <summary>Number of playable days. Must be at least 1.</summary>
        int TotalDays { get; }
    }
}
