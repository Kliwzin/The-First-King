namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The game's whole sound output (music and effects): on or muted.
    /// </summary>
    public interface ISoundOutput
    {
        bool IsMuted { get; }

        void SetMuted(bool muted);
    }
}
