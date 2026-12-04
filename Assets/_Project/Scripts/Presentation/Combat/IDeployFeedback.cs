using System;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// What the player did with a troop already on the deploy grid (T121). Raised by the presenter that reads the pointer,
    /// so others (the deploy sounds) can react to the gesture without knowing how it was made.
    /// </summary>
    public interface IDeployFeedback
    {
        /// <summary>A troop went back to the reserve: dragged off the grid or right-clicked. Not raised by "Voltar".</summary>
        event Action<IUnitDefinition> TroopRemoved;

        /// <summary>A troop was dragged to another free tile of the player's zone. Not raised when dropped on its own tile.</summary>
        event Action<IUnitDefinition> TroopMoved;
    }
}
