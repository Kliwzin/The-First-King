namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// How a tile of the battle grid is painted: the deploy zone of each side or the open field between them.
    /// </summary>
    public enum BattleTileKind
    {
        Field = 0,
        AttackerZone = 1,
        DefenderZone = 2
    }
}
