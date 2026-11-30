using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Tests.EditMode.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class MapSelectionTests
    {
        private MapSelection _selection;
        private int _changedCount;

        [SetUp]
        public void SetUp()
        {
            _selection = new MapSelection();
            _changedCount = 0;
            _selection.Changed += () => _changedCount++;
        }

        [Test]
        public void New_HasNoSelection()
        {
            Assert.That(_selection.SelectedRegion, Is.Null);
            Assert.That(_selection.HasSelection, Is.False);
        }

        [Test]
        public void Select_Region_KeepsItAndRaisesChanged()
        {
            var region = new FakeRegionDefinition();

            _selection.Select(region);

            Assert.That(_selection.SelectedRegion, Is.SameAs(region));
            Assert.That(_selection.HasSelection, Is.True);
            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void Select_SameRegionAgain_DoesNotRaiseChanged()
        {
            var region = new FakeRegionDefinition();
            _selection.Select(region);

            _selection.Select(region);

            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void Select_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _selection.Select(null));
        }

        [Test]
        public void Clear_WithSelection_ForgetsItAndRaisesChanged()
        {
            _selection.Select(new FakeRegionDefinition());

            _selection.Clear();

            Assert.That(_selection.SelectedRegion, Is.Null);
            Assert.That(_changedCount, Is.EqualTo(2));
        }

        [Test]
        public void Clear_NothingSelected_DoesNotRaiseChanged()
        {
            _selection.Clear();

            Assert.That(_changedCount, Is.EqualTo(0));
        }
    }
}
