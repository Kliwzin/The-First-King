using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class VillageSelectionTests
    {
        private TestVillage _village;
        private VillageSelection _selection;
        private int _changedCount;

        [SetUp]
        public void SetUp()
        {
            _village = new TestVillage();
            _selection = new VillageSelection();
            _changedCount = 0;
            _selection.Changed += () => _changedCount++;
        }

        [Test]
        public void NewSelection_HasNothingInHand()
        {
            Assert.That(_selection.SelectedBuilding, Is.Null);
            Assert.That(_selection.PlacingDefinition, Is.Null);
            Assert.That(_selection.IsPlacing, Is.False);
        }

        [Test]
        public void StartPlacing_Definition_StartsPlacingAndRaisesChanged()
        {
            _selection.StartPlacing(_village.Farm);

            Assert.That(_selection.IsPlacing, Is.True);
            Assert.That(_selection.PlacingDefinition, Is.SameAs(_village.Farm));
            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void StartPlacing_WithBuildingSelected_DeselectsIt()
        {
            _selection.Select(CreateFarm());

            _selection.StartPlacing(_village.Farm);

            Assert.That(_selection.SelectedBuilding, Is.Null);
        }

        [Test]
        public void Select_WhilePlacing_CancelsThePlacement()
        {
            Building farm = CreateFarm();
            _selection.StartPlacing(_village.Farm);

            _selection.Select(farm);

            Assert.That(_selection.SelectedBuilding, Is.SameAs(farm));
            Assert.That(_selection.IsPlacing, Is.False);
            Assert.That(_changedCount, Is.EqualTo(2));
        }

        [Test]
        public void Clear_WithBuildingSelected_ClearsAndRaisesChanged()
        {
            _selection.Select(CreateFarm());

            _selection.Clear();

            Assert.That(_selection.SelectedBuilding, Is.Null);
            Assert.That(_changedCount, Is.EqualTo(2));
        }

        [Test]
        public void Clear_NothingSelected_RaisesNoEvent()
        {
            _selection.Clear();

            Assert.That(_changedCount, Is.EqualTo(0));
        }

        [Test]
        public void StartPlacingAndSelect_Null_ThrowArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _selection.StartPlacing(null));
            Assert.Throws<ArgumentNullException>(() => _selection.Select(null));
        }

        private Building CreateFarm()
        {
            return Building.CreateReady(_village.Farm, new GridPosition(0, 0));
        }
    }
}
