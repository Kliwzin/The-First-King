using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BuildingSpritePickerTests
    {
        private static readonly string[] AllLevels = { "nv1", "nv2", "nv3" };

        [TestCase(1, "nv1")]
        [TestCase(2, "nv2")]
        [TestCase(3, "nv3")]
        public void Pick_ReadyWithEveryLevel_PicksItsLevel(int level, string expected)
        {
            Assert.That(BuildingSpritePicker.Pick(AllLevels, "obra", level, BuildingStatus.Ready), Is.EqualTo(expected));
        }

        [TestCase(2)]
        [TestCase(3)]
        public void Pick_LevelWithoutItsOwnPicture_KeepsTheLevelBelow(int level)
        {
            // Arte, bloco 1: only level 1 has official art for now.
            Assert.That(BuildingSpritePicker.Pick(new[] { "nv1", null, null }, "obra", level, BuildingStatus.Ready), Is.EqualTo("nv1"));
        }

        [Test]
        public void Pick_GapInTheMiddle_TakesTheNearestLevelBelow()
        {
            Assert.That(BuildingSpritePicker.Pick(new[] { "nv1", "nv2", null }, "obra", 3, BuildingStatus.Ready), Is.EqualTo("nv2"));
        }

        [Test]
        public void Pick_LevelAboveTheList_TakesTheLastPicture()
        {
            Assert.That(BuildingSpritePicker.Pick(new[] { "nv1" }, "obra", 3, BuildingStatus.Ready), Is.EqualTo("nv1"));
        }

        [Test]
        public void Pick_NoPictureAtOrBelowTheLevel_GivesThePlaceholder()
        {
            Assert.That(BuildingSpritePicker.Pick(new string[] { null, "nv2" }, "obra", 1, BuildingStatus.Ready), Is.Null);
            Assert.That(BuildingSpritePicker.Pick(Array.Empty<string>(), "obra", 1, BuildingStatus.Ready), Is.Null);
        }

        [Test]
        public void Pick_UnderConstruction_PicksTheConstructionPicture()
        {
            Assert.That(BuildingSpritePicker.Pick(AllLevels, "obra", 1, BuildingStatus.UnderConstruction), Is.EqualTo("obra"));
        }

        [Test]
        public void Pick_UnderConstructionWithoutItsPicture_GivesThePlaceholderNotTheLevel()
        {
            // A building that does not exist yet must not look finished.
            Assert.That(BuildingSpritePicker.Pick(AllLevels, null, 1, BuildingStatus.UnderConstruction), Is.Null);
        }

        [Test]
        public void Pick_Upgrading_KeepsTheCurrentLevel()
        {
            Assert.That(BuildingSpritePicker.Pick(AllLevels, "obra", 2, BuildingStatus.Upgrading), Is.EqualTo("nv2"));
        }

        [Test]
        public void Pick_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => BuildingSpritePicker.Pick<string>(null, "obra", 1, BuildingStatus.Ready));
        }

        [Test]
        public void Pick_LevelZero_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => BuildingSpritePicker.Pick(AllLevels, "obra", 0, BuildingStatus.Ready));
        }
    }
}
