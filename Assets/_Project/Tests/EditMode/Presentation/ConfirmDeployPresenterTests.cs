using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class ConfirmDeployPresenterTests
    {
        private TestDeploy _deploy;
        private BattleDeployment _deployment;
        private IBattleUnitFactory _factory;
        private FakeActionButtonView _button;
        private ConfirmDeployPresenter _presenter;
        private IReadOnlyList<BattleUnit> _confirmedUnits;
        private int _confirmedCount;

        [SetUp]
        public void SetUp()
        {
            _deploy = new TestDeploy();
            _deployment = _deploy.Deployment;
            _factory = new BattleUnitFactory(new BaseDamageCalculator());
            _button = new FakeActionButtonView();
            _presenter = new ConfirmDeployPresenter(_deployment, _factory, _button);
            _confirmedCount = 0;
            _presenter.Confirmed += units =>
            {
                _confirmedUnits = units;
                _confirmedCount++;
            };
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullDeployment_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConfirmDeployPresenter(null, _factory, _button));
        }

        [Test]
        public void Constructor_NullFactory_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConfirmDeployPresenter(_deployment, null, _button));
        }

        [Test]
        public void Constructor_NullButton_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConfirmDeployPresenter(_deployment, _factory, null));
        }

        [Test]
        public void Constructor_NoTroopDeployed_DisablesButton()
        {
            Assert.That(_button.IsInteractable, Is.False);
        }

        [Test]
        public void TroopDeployed_EnablesButton()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            Assert.That(_button.IsInteractable, Is.True);
        }

        [Test]
        public void LastTroopReturned_DisablesButtonAgain()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _deployment.ReturnToReserve(new GridPosition(0, 0));

            Assert.That(_button.IsInteractable, Is.False);
        }

        [Test]
        public void Click_WithTroops_ConfirmsAndHandsOverUnitsPlayerFirst()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _button.Click();

            Assert.That(_deployment.IsConfirmed, Is.True);
            Assert.That(_confirmedCount, Is.EqualTo(1));
            Assert.That(_confirmedUnits.Count, Is.EqualTo(3));
            Assert.That(_confirmedUnits[0].Side, Is.EqualTo(BattleSide.Attacker));
        }

        [Test]
        public void Click_WithTroops_DisablesButton()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _button.Click();

            Assert.That(_button.IsInteractable, Is.False);
        }

        [Test]
        public void Click_WithoutTroops_DoesNothing()
        {
            _button.Click();

            Assert.That(_deployment.IsConfirmed, Is.False);
            Assert.That(_confirmedCount, Is.EqualTo(0));
        }

        [Test]
        public void Click_Twice_ConfirmsOnce()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _button.Click();
            _button.Click();

            Assert.That(_confirmedCount, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_StopsListeningToButton()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _presenter.Dispose();
            _button.Click();

            Assert.That(_deployment.IsConfirmed, Is.False);
        }
    }
}
