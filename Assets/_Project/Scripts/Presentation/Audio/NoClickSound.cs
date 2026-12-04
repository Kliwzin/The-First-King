using UnityEngine;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Marker: a button with this component does not play the generic click, because it has a sound of its own
    /// (e.g. "Passar o dia", which rings the bell). Nothing else.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class NoClickSound : MonoBehaviour
    {
    }
}
