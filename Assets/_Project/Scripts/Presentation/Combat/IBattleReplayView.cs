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

        /// <summary>Sends a projectile from one troop to another (a shot of a ranged troop).</summary>
        void ShowShot(int attackerIndex, int targetIndex);

        /// <summary>Flashes the troop and sets its health bar (0 = empty, 1 = full).</summary>
        void ShowHit(int index, float healthFraction);

        /// <summary>Takes a dead troop off the board (with the death spark, when there is art for it).</summary>
        void RemoveUnit(int index);
    }
}
