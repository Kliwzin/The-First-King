using NUnit.Framework;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Map;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class RegionMarkerTests
    {
        [TestCase(RegionStatus.Owned, MapMarkerKind.Owned)]
        [TestCase(RegionStatus.Attackable, MapMarkerKind.Attackable)]
        [TestCase(RegionStatus.Locked, MapMarkerKind.Locked)]
        public void Kind_NotTheVillage_FollowsTheStatus(RegionStatus status, MapMarkerKind expected)
        {
            var marker = new RegionMarker("Porto", status, Vector2.zero, new Vector2Int(58, 49), false);

            Assert.That(marker.Kind, Is.EqualTo(expected));
        }

        [Test]
        public void Kind_TheVillage_IsTheVillageMarker()
        {
            var marker = new RegionMarker("Guimarães", RegionStatus.Owned, Vector2.zero, new Vector2Int(66, 39), true);

            Assert.That(marker.Kind, Is.EqualTo(MapMarkerKind.Village));
        }

        [Test]
        public void Constructor_PlaceholderOnly_HasNoMapPixelAndIsNotTheVillage()
        {
            var marker = new RegionMarker("Beja", RegionStatus.Locked, new Vector2(10f, -20f));

            Assert.That(marker.MapPixel, Is.EqualTo(Vector2Int.zero));
            Assert.That(marker.IsVillage, Is.False);
            Assert.That(marker.Position, Is.EqualTo(new Vector2(10f, -20f)));
        }
    }
}
