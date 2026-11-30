using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records what the barracks panel shows.
    /// </summary>
    internal sealed class FakeTrainingPanelView : ITrainingPanelView
    {
        public bool IsVisible { get; private set; }

        public string QueueText { get; private set; }

        public string ReserveText { get; private set; }

        public void SetVisible(bool visible)
        {
            IsVisible = visible;
        }

        public void SetQueueText(string text)
        {
            QueueText = text;
        }

        public void SetReserveText(string text)
        {
            ReserveText = text;
        }
    }
}
