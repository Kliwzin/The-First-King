using System;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Converts between cells of a board (the village grid or the battle grid) and world positions.
    /// The origin is the bottom-left corner of cell (0, 0); cells grow right (X) and up (Y), as in the domain.
    /// </summary>
    public readonly struct BoardLayout
    {
        public BoardLayout(Vector3 origin, float cellSize)
        {
            if (cellSize <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(cellSize), cellSize, "The cell size must be positive.");
            }

            Origin = origin;
            CellSize = cellSize;
        }

        public Vector3 Origin { get; }

        public float CellSize { get; }

        /// <summary>The world position of the bottom-left corner of a cell.</summary>
        public Vector3 CellToWorld(GridPosition cell)
        {
            return new Vector3(Origin.x + (cell.X * CellSize), Origin.y + (cell.Y * CellSize), Origin.z);
        }

        /// <summary>The cell that contains a world position. Positions left of or below the grid give negative cells.</summary>
        public GridPosition WorldToCell(Vector3 world)
        {
            // Floor, not a cast: a cast truncates towards zero and would put -0.5 in cell 0.
            int x = Mathf.FloorToInt((world.x - Origin.x) / CellSize);
            int y = Mathf.FloorToInt((world.y - Origin.y) / CellSize);
            return new GridPosition(x, y);
        }
    }
}
