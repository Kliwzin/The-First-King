using System;
using NUnit.Framework;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class VillageBoardLayoutTests
    {
        // The board position used in the Main scene: bottom-left corner of the grid.
        private static readonly Vector3 BoardOrigin = new Vector3(-9.75f, -4.375f, 0f);

        [Test]
        public void CellToWorld_Cell_ReturnsItsBottomLeftCorner()
        {
            var layout = new VillageBoardLayout(BoardOrigin, 1f);

            Vector3 world = layout.CellToWorld(new GridPosition(2, 3));

            Assert.That(world.x, Is.EqualTo(-7.75f));
            Assert.That(world.y, Is.EqualTo(-1.375f));
        }

        [Test]
        public void WorldToCell_PointInsideCell_ReturnsThatCell()
        {
            var layout = new VillageBoardLayout(BoardOrigin, 1f);

            GridPosition cell = layout.WorldToCell(new Vector3(-7.5f, -1f, 0f));

            Assert.That(cell, Is.EqualTo(new GridPosition(2, 3)));
        }

        [Test]
        public void WorldToCell_PointJustLeftOfTheGrid_ReturnsColumnMinusOne()
        {
            var layout = new VillageBoardLayout(BoardOrigin, 1f);

            GridPosition cell = layout.WorldToCell(new Vector3(-9.8f, -4.3f, 0f));

            Assert.That(cell, Is.EqualTo(new GridPosition(-1, 0)));
        }

        [Test]
        public void WorldToCell_CellSizeTwo_DividesByTheCellSize()
        {
            var layout = new VillageBoardLayout(Vector3.zero, 2f);

            GridPosition cell = layout.WorldToCell(new Vector3(3.9f, 0.1f, 0f));

            Assert.That(cell, Is.EqualTo(new GridPosition(1, 0)));
        }

        [Test]
        public void Constructor_CellSizeZero_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new VillageBoardLayout(Vector3.zero, 0f));
        }
    }
}
