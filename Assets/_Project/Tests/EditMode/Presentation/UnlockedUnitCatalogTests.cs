using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Village;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class UnlockedUnitCatalogTests
    {
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _knight;
        private UnitUnlocks _unlocks;
        private FakeUnitCatalog _names;
        private UnlockedUnitCatalog _catalog;

        [SetUp]
        public void SetUp()
        {
            _swordsman = new FakeUnitDefinition();
            _knight = new FakeUnitDefinition();
            _unlocks = new UnitUnlocks(new IUnitDefinition[] { _swordsman });
            _names = new FakeUnitCatalog().Add(_swordsman, "Espadachim").Add(_knight, "Cavaleiro");
            _catalog = new UnlockedUnitCatalog(_unlocks, _names);
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnlockedUnitCatalog(null, _names));
            Assert.Throws<ArgumentNullException>(() => new UnlockedUnitCatalog(_unlocks, null));
        }

        [Test]
        public void Units_OnlyTheUnlockedTroops()
        {
            Assert.That(_catalog.Units, Is.EqualTo(new IUnitDefinition[] { _swordsman }));
        }

        [Test]
        public void Units_TroopUnlockedLater_IsListedAtTheEnd()
        {
            _unlocks.Unlock(_knight);

            Assert.That(_catalog.Units, Is.EqualTo(new IUnitDefinition[] { _swordsman, _knight }));
        }

        [Test]
        public void GetDisplayName_AnyPlayerTroop_ComesFromTheNames()
        {
            Assert.That(_catalog.GetDisplayName(_knight), Is.EqualTo("Cavaleiro"));
        }
    }
}
