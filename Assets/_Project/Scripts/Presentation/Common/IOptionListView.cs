using System;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// A vertical or horizontal list of buttons, one per option (buildings in the build menu,
    /// troops in the barracks). The presenter decides the labels; options are identified by index.
    /// </summary>
    public interface IOptionListView
    {
        /// <summary>Raised when the player clicks an option. The argument is its index.</summary>
        event Action<int> OptionClicked;

        /// <summary>Creates the buttons. Called once, before <see cref="SetOption"/>.</summary>
        void SetOptionCount(int count);

        void SetOption(int index, string label, bool interactable);
    }
}
