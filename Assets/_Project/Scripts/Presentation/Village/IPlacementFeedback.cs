using System;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Tells when the player clicked a red ghost (nothing can be built there). Only listened to, e.g. for the error sound.
    /// </summary>
    public interface IPlacementFeedback
    {
        event Action PlacementRejected;
    }
}
