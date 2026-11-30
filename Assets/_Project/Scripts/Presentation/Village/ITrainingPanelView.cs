namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The barracks panel: the training queue and the reserve. The "train" buttons are a separate option list.
    /// </summary>
    public interface ITrainingPanelView
    {
        void SetVisible(bool visible);

        void SetQueueText(string text);

        void SetReserveText(string text);
    }
}
