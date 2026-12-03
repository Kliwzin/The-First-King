using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Map;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class MapPixelLayoutTests
    {
        // The map picture of the art pack: 160×220.
        private static readonly Vector2Int Picture = new Vector2Int(160, 220);

        [Test]
        public void PixelCentre_TopLeftPixel_IsHalfAPixelInsideTheTopLeftCorner()
        {
            Assert.That(MapPixelLayout.PixelCentre(Picture, new Vector2Int(0, 0)), Is.EqualTo(new Vector2(-79.5f, 109.5f)));
        }

        [Test]
        public void PixelCentre_BottomRightPixel_IsHalfAPixelInsideTheBottomRightCorner()
        {
            Assert.That(MapPixelLayout.PixelCentre(Picture, new Vector2Int(159, 219)), Is.EqualTo(new Vector2(79.5f, -109.5f)));
        }

        [Test]
        public void PixelCentre_RowsGrowDownLikeAnImageEditor()
        {
            // Guimarães (66, 39) is above Beja (79, 162) on the picture, so it has the bigger Y on the screen.
            Vector2 guimaraes = MapPixelLayout.PixelCentre(Picture, new Vector2Int(66, 39));
            Vector2 beja = MapPixelLayout.PixelCentre(Picture, new Vector2Int(79, 162));

            Assert.That(guimaraes, Is.EqualTo(new Vector2(-13.5f, 70.5f)));
            Assert.That(guimaraes.y, Is.GreaterThan(beja.y));
        }

        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        [TestCase(160, 0)]
        [TestCase(0, 220)]
        public void PixelCentre_PixelOutsideThePicture_ThrowsArgumentOutOfRange(int x, int y)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MapPixelLayout.PixelCentre(Picture, new Vector2Int(x, y)));
        }

        [Test]
        public void PixelCentre_EmptyPicture_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MapPixelLayout.PixelCentre(new Vector2Int(0, 10), Vector2Int.zero));
        }

        [Test]
        public void AnchorToCentre_FlagPoleFoot_PointsUpAndRight()
        {
            // A 12×16 flag stands on the foot of its pole: pixel (2, 0) from the bottom-left corner.
            Assert.That(MapPixelLayout.AnchorToCentre(new Vector2Int(12, 16), new Vector2Int(2, 0)), Is.EqualTo(new Vector2(3.5f, 7.5f)));
        }

        [Test]
        public void AnchorToCentre_RegionPixelPlusOffset_LinesTheMarkerUpWithThePicturePixels()
        {
            // The marker's centre lands on whole reference pixels, so its pixels cover the picture's exactly.
            Vector2 centre = MapPixelLayout.PixelCentre(Picture, new Vector2Int(58, 49))
                + MapPixelLayout.AnchorToCentre(new Vector2Int(12, 16), new Vector2Int(2, 0));

            Assert.That(centre, Is.EqualTo(new Vector2(-18f, 68f)));
        }

        [TestCase(12, 0)]
        [TestCase(0, 16)]
        [TestCase(-1, 0)]
        public void AnchorToCentre_AnchorOutsideTheMarker_ThrowsArgumentOutOfRange(int x, int y)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MapPixelLayout.AnchorToCentre(new Vector2Int(12, 16), new Vector2Int(x, y)));
        }
    }
}
