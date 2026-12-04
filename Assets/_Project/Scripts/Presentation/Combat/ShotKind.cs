namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// What a ranged shot throws, so the board can draw it (T120). The presenter decides; the view only picks the picture.
    /// </summary>
    public enum ShotKind
    {
        /// <summary>A single-target shot (archers, crossbowmen): a straight projectile turned towards the target.</summary>
        Arrow = 0,

        /// <summary>An area shot (siege engine): a stone thrown in an arc, once per shot, at the main target.</summary>
        Stone = 1
    }
}
