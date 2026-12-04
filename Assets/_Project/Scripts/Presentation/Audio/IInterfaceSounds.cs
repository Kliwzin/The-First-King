namespace TheFirstKing.Presentation.Audio
{
    /// <summary>Sounds of the interface itself.</summary>
    public interface IInterfaceSounds
    {
        /// <summary>Any button.</summary>
        SoundCue Click { get; }

        /// <summary>A click where nothing can be done (red ghost).</summary>
        SoundCue Error { get; }
    }
}
