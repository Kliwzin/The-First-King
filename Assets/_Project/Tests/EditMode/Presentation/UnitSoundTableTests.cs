using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class UnitSoundTableTests
    {
        private TestSounds _sounds;
        private SoundCue _melee;
        private SoundCue _ranged;
        private SoundCue _select;
        private SoundCue _death;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _melee = _sounds.Cue("melee");
            _ranged = _sounds.Cue("ranged");
            _select = _sounds.Cue("select");
            _death = _sounds.Cue("death");
        }

        [TearDown]
        public void TearDown()
        {
            _sounds.DestroyAll();
        }

        [Test]
        public void Get_TroopWithItsOwnSounds_ReturnsThem()
        {
            FakeUnitDefinition mangonel = TestBattle.Mangonel();
            var own = new UnitSounds(_sounds.Cue("shot"), _sounds.Cue("impact"), _sounds.Cue("ratchet"), _sounds.Cue("wood"));
            UnitSoundTable table = Table(Pair(mangonel, own));

            Assert.That(table.GetAttack(mangonel), Is.SameAs(own.Attack));
            Assert.That(table.GetAreaImpact(mangonel), Is.SameAs(own.AreaImpact));
            Assert.That(table.GetSelect(mangonel), Is.SameAs(own.Select));
            Assert.That(table.GetDeath(mangonel), Is.SameAs(own.Death));
        }

        [Test]
        public void GetAttack_MeleeTroopWithoutSound_DefaultMelee()
        {
            Assert.That(Table().GetAttack(TestBattle.Swordsman()), Is.SameAs(_melee));
        }

        [Test]
        public void GetAttack_RangedTroopWithoutSound_DefaultRanged()
        {
            Assert.That(Table().GetAttack(TestBattle.Archer()), Is.SameAs(_ranged));
        }

        [Test]
        public void Get_TroopListedWithEmptySounds_FallsBackToTheDefaults()
        {
            FakeUnitDefinition archer = TestBattle.Archer();
            UnitSoundTable table = Table(Pair(archer, new UnitSounds(SoundCue.None, SoundCue.None, SoundCue.None, SoundCue.None)));

            Assert.That(table.GetAttack(archer), Is.SameAs(_ranged));
            Assert.That(table.GetSelect(archer), Is.SameAs(_select));
            Assert.That(table.GetDeath(archer), Is.SameAs(_death));
        }

        [Test]
        public void GetAreaImpact_TroopWithoutOne_IsNone()
        {
            Assert.That(Table().GetAreaImpact(TestBattle.Swordsman()).IsEmpty, Is.True);
        }

        [Test]
        public void Get_NullTroop_ThrowsArgumentNull()
        {
            UnitSoundTable table = Table();

            Assert.Throws<ArgumentNullException>(() => table.GetAttack(null));
            Assert.Throws<ArgumentNullException>(() => table.GetSelect(null));
            Assert.Throws<ArgumentNullException>(() => table.GetDeath(null));
            Assert.Throws<ArgumentNullException>(() => table.GetAreaImpact(null));
        }

        [Test]
        public void Constructor_TroopTwice_ThrowsArgument()
        {
            FakeUnitDefinition swordsman = TestBattle.Swordsman();
            var none = new UnitSounds(SoundCue.None, SoundCue.None, SoundCue.None, SoundCue.None);

            Assert.Throws<ArgumentException>(() => Table(Pair(swordsman, none), Pair(swordsman, none)));
        }

        [Test]
        public void Constructor_NullArguments_ThrowArgumentNull()
        {
            var empty = Array.Empty<KeyValuePair<IUnitDefinition, UnitSounds>>();

            Assert.Throws<ArgumentNullException>(() => new UnitSoundTable(null, _melee, _ranged, _select, _death));
            Assert.Throws<ArgumentNullException>(() => new UnitSoundTable(empty, null, _ranged, _select, _death));
            Assert.Throws<ArgumentNullException>(() => new UnitSoundTable(empty, _melee, null, _select, _death));
            Assert.Throws<ArgumentNullException>(() => new UnitSoundTable(empty, _melee, _ranged, null, _death));
            Assert.Throws<ArgumentNullException>(() => new UnitSoundTable(empty, _melee, _ranged, _select, null));
            Assert.Throws<ArgumentNullException>(() => Table(Pair(TestBattle.Swordsman(), null)));
        }

        [Test]
        public void UnitSounds_NullSound_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitSounds(null, SoundCue.None, SoundCue.None, SoundCue.None));
            Assert.Throws<ArgumentNullException>(() => new UnitSounds(SoundCue.None, null, SoundCue.None, SoundCue.None));
            Assert.Throws<ArgumentNullException>(() => new UnitSounds(SoundCue.None, SoundCue.None, null, SoundCue.None));
            Assert.Throws<ArgumentNullException>(() => new UnitSounds(SoundCue.None, SoundCue.None, SoundCue.None, null));
        }

        private UnitSoundTable Table(params KeyValuePair<IUnitDefinition, UnitSounds>[] units)
        {
            return new UnitSoundTable(units, _melee, _ranged, _select, _death);
        }

        private static KeyValuePair<IUnitDefinition, UnitSounds> Pair(IUnitDefinition unit, UnitSounds sounds)
        {
            return new KeyValuePair<IUnitDefinition, UnitSounds>(unit, sounds);
        }
    }
}
