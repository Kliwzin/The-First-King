using System.Collections.Generic;
using TheFirstKing.Presentation.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records every screen shown, in order.
    /// </summary>
    internal sealed class FakeMainScreenView : IMainScreenView
    {
        private readonly List<MainScreen> _shown = new List<MainScreen>();

        public IReadOnlyList<MainScreen> Shown => _shown;

        public MainScreen? Current => _shown.Count == 0 ? (MainScreen?)null : _shown[_shown.Count - 1];

        public void Show(MainScreen screen)
        {
            _shown.Add(screen);
        }
    }
}
