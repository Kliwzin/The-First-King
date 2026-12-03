using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// What the resource bar presenter needs from the screen. Keeping it as an interface
    /// lets the presenter be tested later with a hand-written fake view.
    /// </summary>
    public interface IResourceBarView
    {
        /// <summary>True when the bar shows the resource's icon, so its text needs only the amount.</summary>
        bool HasIcon(ResourceType type);

        void SetResourceText(ResourceType type, string text);
    }
}
