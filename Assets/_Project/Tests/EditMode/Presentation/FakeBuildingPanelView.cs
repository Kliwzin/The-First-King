using System;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the building panel shows and lets the test click its buttons.
    /// </summary>
    internal sealed class FakeBuildingPanelView : IBuildingPanelView
    {
        public event Action UpgradeClicked;

        public event Action CloseClicked;

        public bool IsVisible { get; private set; }

        public string Title { get; private set; }

        public string Details { get; private set; }

        public string UpgradeLabel { get; private set; }

        public bool IsUpgradeInteractable { get; private set; }

        public void SetVisible(bool visible)
        {
            IsVisible = visible;
        }

        public void SetTitle(string text)
        {
            Title = text;
        }

        public void SetDetails(string text)
        {
            Details = text;
        }

        public void SetUpgrade(string label, bool interactable)
        {
            UpgradeLabel = label;
            IsUpgradeInteractable = interactable;
        }

        public void ClickUpgrade()
        {
            UpgradeClicked?.Invoke();
        }

        public void ClickClose()
        {
            CloseClicked?.Invoke();
        }
    }
}
