using System.Collections.Generic;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.HUD;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: keeps the last text of each resource and counts the draws; icons are set by each test
    /// (none by default).
    /// </summary>
    internal sealed class FakeResourceBarView : IResourceBarView
    {
        private readonly HashSet<ResourceType> _icons = new HashSet<ResourceType>();

        public Dictionary<ResourceType, string> Texts { get; } = new Dictionary<ResourceType, string>();

        public int SetCount { get; private set; }

        public FakeResourceBarView WithIcon(ResourceType type)
        {
            _icons.Add(type);
            return this;
        }

        public bool HasIcon(ResourceType type)
        {
            return _icons.Contains(type);
        }

        public void SetResourceText(ResourceType type, string text)
        {
            Texts[type] = text;
            SetCount++;
        }
    }
}
