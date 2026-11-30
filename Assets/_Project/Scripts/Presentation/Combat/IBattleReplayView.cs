using TheFirstKing.Domain.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The troop markers of the battle board, animated while the battle plays.
    /// Markers are identified by index, in the order of the last list shown by <see cref="IBattleBoardView.ShowUnits"/>.
    /// </summary>
    public interface IBattleReplayView
    {
        /// <summary>Slides the troop to a neighbouring cell.</summary>
        void MoveUnit(int index, GridPosition to);

        /// <summary>Flashes the troop and sets its health bar (0 = empty, 1 = full).</summary>
        void ShowHit(int index, float healthFraction);

        void RemoveUnit(int index);
    }
}
