using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>Sounds of the village and of passing the day.</summary>
    public interface IVillageSounds
    {
        /// <summary>A building placed on the grid, or an upgrade started.</summary>
        SoundCue Build { get; }

        /// <summary>At least one work finished when the day passed.</summary>
        SoundCue WorkDone { get; }

        /// <summary>The day passed.</summary>
        SoundCue PassDay { get; }

        /// <summary>The collection of one resource; <see cref="SoundCue.None"/> when the resource has no sound.</summary>
        SoundCue GetCollect(ResourceType resource);

        /// <summary>Seconds between the day passing and the collection sounds.</summary>
        float CollectDelaySeconds { get; }

        /// <summary>Seconds between the day passing and the work-done sound.</summary>
        float WorkDoneDelaySeconds { get; }
    }
}
