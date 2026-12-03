using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Texts of the art: the small tag under a building drawn with its sprite.
    /// </summary>
    public sealed class UiTextArtTests
    {
        [TestCase(1, "Nv 1")]
        [TestCase(2, "Nv 2")]
        [TestCase(3, "Nv 3")]
        public void BuildingLevelTag_Ready_ShowsTheLevel(int level, string expected)
        {
            Assert.That(UiText.BuildingLevelTag(level, BuildingStatus.Ready), Is.EqualTo(expected));
        }

        [Test]
        public void BuildingLevelTag_UnderConstruction_SaysEmObra()
        {
            Assert.That(UiText.BuildingLevelTag(1, BuildingStatus.UnderConstruction), Is.EqualTo("Em obra"));
        }

        [Test]
        public void BuildingLevelTag_Upgrading_SaysMelhorando()
        {
            Assert.That(UiText.BuildingLevelTag(1, BuildingStatus.Upgrading), Is.EqualTo("Melhorando"));
        }

        [Test]
        public void BuildingLevelTag_HasNoBuildingName()
        {
            // The picture says which building it is; the full label is only for the placeholder.
            Assert.That(UiText.BuildingLevelTag(2, BuildingStatus.Ready), Is.Not.EqualTo(UiText.BuildingMarker("Fazenda", 2, BuildingStatus.Ready)));
        }

        [Test]
        public void ResourceAmount_ShowsOnlyTheNumber()
        {
            Assert.That(UiText.ResourceAmount(150), Is.EqualTo("150"));
            Assert.That(UiText.ResourceAmount(0), Is.EqualTo("0"));
        }
    }
}
