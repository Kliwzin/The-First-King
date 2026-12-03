namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Which marker the map draws for a region: the village region, another region of the player's,
    /// an enemy region the player can attack, or one still locked (GDD §4).
    /// </summary>
    public enum MapMarkerKind
    {
        Village = 0,
        Owned = 1,
        Attackable = 2,
        Locked = 3
    }
}
