namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// Something a region gives the player once conquered (GDD §5): a permanent bonus or a troop unlocked at the barracks.
    /// </summary>
    /// <remarks>
    /// A new kind of reward is a new implementation of this interface, with no change to the conquest rules.
    /// A reward only holds its data (which resource, how much, which troop) and asks the
    /// <see cref="IRegionRewardTarget"/> to change the game, so it can live in a region asset.
    /// </remarks>
    public interface IRegionReward
    {
        /// <summary>
        /// Gives the reward. Called once, right after the region is conquered.
        /// </summary>
        /// <param name="target">The game systems a reward can change.</param>
        void Grant(IRegionRewardTarget target);
    }
}
