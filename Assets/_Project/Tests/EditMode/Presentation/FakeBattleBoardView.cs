using System.Collections.Generic;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records the grid size, the kind of each tile and the last troops shown.
    /// Like the real view, <see cref="ShowGrid"/> starts a new drawing of the tiles.
    /// </summary>
    internal sealed class FakeBattleBoardView : IBattleBoardView
    {
        private readonly Dictionary<GridPosition, BattleTileKind> _tiles = new Dictionary<GridPosition, BattleTileKind>();

        public int GridWidth { get; private set; }

        public int GridHeight { get; private set; }

        public IReadOnlyDictionary<GridPosition, BattleTileKind> Tiles => _tiles;

        public IReadOnlyList<UnitMarker> Units { get; private set; } = new List<UnitMarker>();

        public int ShowUnitsCallCount { get; private set; }

        public int ShowGridCallCount { get; private set; }

        public void ShowGrid(int width, int height)
        {
            GridWidth = width;
            GridHeight = height;
            ShowGridCallCount++;
            _tiles.Clear();
        }

        public void ShowTile(GridPosition cell, BattleTileKind kind)
        {
            _tiles[cell] = kind;
        }

        public void ShowUnits(IReadOnlyList<UnitMarker> units)
        {
            // A copy: the presenter may build the next list in the same object.
            Units = new List<UnitMarker>(units);
            ShowUnitsCallCount++;
        }
    }
}
