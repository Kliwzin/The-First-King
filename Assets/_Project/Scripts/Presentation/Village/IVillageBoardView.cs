namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// What the board presenter needs from the screen: draw the grid and the buildings.
    /// </summary>
    public interface IVillageBoardView
    {
        void ShowGrid(int width, int height);

        /// <summary>Draws a building, or redraws it when <paramref name="id"/> was shown before.</summary>
        void ShowBuilding(int id, BuildingMarker marker);
    }
}
