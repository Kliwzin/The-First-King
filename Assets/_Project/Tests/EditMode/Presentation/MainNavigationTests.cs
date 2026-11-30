using NUnit.Framework;
using TheFirstKing.Presentation.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class MainNavigationTests
    {
        private MainNavigation _navigation;
        private int _changedCount;

        [SetUp]
        public void SetUp()
        {
            _navigation = new MainNavigation();
            _changedCount = 0;
            _navigation.Changed += () => _changedCount++;
        }

        [Test]
        public void New_StartsOnTheMap()
        {
            Assert.That(_navigation.Current, Is.EqualTo(MainScreen.Map));
        }

        [Test]
        public void ShowVillage_FromMap_ChangesScreenAndRaisesChanged()
        {
            _navigation.ShowVillage();

            Assert.That(_navigation.Current, Is.EqualTo(MainScreen.Village));
            Assert.That(_changedCount, Is.EqualTo(1));
        }

        [Test]
        public void ShowMap_FromVillage_ChangesScreenBack()
        {
            _navigation.ShowVillage();

            _navigation.ShowMap();

            Assert.That(_navigation.Current, Is.EqualTo(MainScreen.Map));
            Assert.That(_changedCount, Is.EqualTo(2));
        }

        [Test]
        public void ShowMap_AlreadyOnMap_DoesNotRaiseChanged()
        {
            _navigation.ShowMap();

            Assert.That(_changedCount, Is.EqualTo(0));
        }
    }
}
