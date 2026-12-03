using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// How a troop looks on the battle grid: its standing sprite and which way the drawing looks.
    /// <see cref="Sprite"/> is a plain C# null when the troop has no art yet (the board draws the placeholder).
    /// </summary>
    public readonly struct UnitArt
    {
        public UnitArt(Sprite sprite, bool facesLeft)
        {
            // Unity's own null check: an empty Inspector slot becomes a plain null here, so nobody after this has to care.
            Sprite = sprite == null ? null : sprite;
            FacesLeft = facesLeft;
        }

        /// <summary>No art: the placeholder square.</summary>
        public static UnitArt None => new UnitArt(null, false);

        public Sprite Sprite { get; }

        /// <summary><c>true</c> when the drawing looks to the left.</summary>
        public bool FacesLeft { get; }

        public bool HasSprite => !ReferenceEquals(Sprite, null);
    }
}
