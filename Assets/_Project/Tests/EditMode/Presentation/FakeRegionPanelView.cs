using System;
using TheFirstKing.Presentation.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the region panel shows and lets the test click its buttons.
    /// </summary>
    internal sealed class FakeRegionPanelView : IRegionPanelView
    {
        public event Action AttackClicked;

        public event Action CloseClicked;

        public bool IsVisible { get; private set; }

        public string Title { get; private set; }

        public string Details { get; private set; }

        public bool IsAttackVisible { get; private set; }

        public bool IsAttackInteractable { get; private set; }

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

        public void SetAttack(bool visible, bool interactable)
        {
            IsAttackVisible = visible;
            IsAttackInteractable = interactable;
        }

        public void ClickAttack()
        {
            AttackClicked?.Invoke();
        }

        public void ClickClose()
        {
            CloseClicked?.Invoke();
        }
    }
}
