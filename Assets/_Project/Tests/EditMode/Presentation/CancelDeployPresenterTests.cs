using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class CancelDeployPresenterTests
    {
        private TestDeploy _deploy;
        private BattleDeployment _deployment;
        private FakeActionButtonView _button;
        private CancelDeployPresenter _presenter;
        private int _cancelledCount;

        [SetUp]
        public void SetUp()
        {
            _deploy = new TestDeploy();
            _deployment = _deploy.Deployment;
            _button = new FakeActionButtonView();
            _presenter = new CancelDeployPresenter(_deployment, _button);
            _cancelledCount = 0;
            _presenter.Cancelled += () => _cancelledCount++;
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new CancelDeployPresenter(null, _button));
            Assert.Throws<ArgumentNullException>(() => new CancelDeployPresenter(_deployment, null));
        }

        [Test]
        public void Constructor_Deploy_ShowsAnEnabledButton()
        {
            Assert.That(_button.IsVisible, Is.True);
            Assert.That(_button.IsInteractable, Is.True);
        }

        [Test]
        public void Click_WithTroopsDeployed_GivesThemAllBackToTheReserve()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            _deployment.TryDeploy(_deploy.Archer, new GridPosition(1, 0));

            _button.Click();

            Assert.That(_deployment.Attackers, Is.Empty);
            Assert.That(_deploy.Reserve.GetCount(_deploy.Swordsman), Is.EqualTo(4));
            Assert.That(_deploy.Reserve.GetCount(_deploy.Archer), Is.EqualTo(2));
        }

        [Test]
        public void Click_WithTroopsDeployed_AsksToLeaveOnceTheReserveIsBack()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            int swordsmenWhenCancelled = -1;
            _presenter.Cancelled += () => swordsmenWhenCancelled = _deploy.Reserve.GetCount(_deploy.Swordsman);

            _button.Click();

            Assert.That(_cancelledCount, Is.EqualTo(1));
            Assert.That(swordsmenWhenCancelled, Is.EqualTo(4));
        }

        [Test]
        public void Click_NoTroopDeployed_AsksToLeave()
        {
            _button.Click();

            Assert.That(_cancelledCount, Is.EqualTo(1));
        }

        [Test]
        public void Click_NeverConfirmsTheBattle()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _button.Click();

            Assert.That(_deployment.IsConfirmed, Is.False);
        }

        [Test]
        public void Click_Twice_AsksToLeaveOnceAndDisablesTheButton()
        {
            _button.Click();
            _button.Click();

            Assert.That(_cancelledCount, Is.EqualTo(1));
            Assert.That(_button.IsInteractable, Is.False);
        }

        [Test]
        public void BattleConfirmed_HidesTheButton()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));

            Assert.That(_button.IsVisible, Is.False);
        }

        [Test]
        public void Click_AfterConfirm_DoesNothing()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));
            _deployment.Confirm(new BattleUnitFactory(new BaseDamageCalculator()));

            _button.Click();

            Assert.That(_cancelledCount, Is.EqualTo(0));
            Assert.That(_deploy.Reserve.GetCount(_deploy.Swordsman), Is.EqualTo(3));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _deployment.TryDeploy(_deploy.Swordsman, new GridPosition(0, 0));

            _presenter.Dispose();
            _button.Click();

            Assert.That(_cancelledCount, Is.EqualTo(0));
            Assert.That(_deployment.Attackers.Count, Is.EqualTo(1));
        }
    }
}
