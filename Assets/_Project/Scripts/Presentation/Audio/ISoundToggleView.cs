using System;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The sound on/off button: shows a label and reports clicks.
    /// </summary>
    public interface ISoundToggleView
    {
        event Action Clicked;

        void SetLabel(string text);
    }
}
