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

        /// <summary>
        /// Sets how many buttons the list has, before <see cref="SetOption"/>. It can be called again when the list
        /// changes (a troop unlocked for the barracks): the buttons already there are kept, missing ones are added
        /// at the end and extra ones are removed from the end.
        /// </summary>
        void SetOptionCount(int count);

        void SetOption(int index, string label, bool interactable);
    }
}
