using System;
using NUnit.Framework;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.HUD;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class ResourceBarPresenterTests
    {
        private ResourceWallet _wallet;
        private FakeResourceBarView _view;
        private ResourceBarPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            // Starting resources from doc 03.
            _wallet = new ResourceWallet(new[]
            {
                new ResourceAmount(ResourceType.Wood, 150), new ResourceAmount(ResourceType.Stone, 100),
                new ResourceAmount(ResourceType.Food, 120), new ResourceAmount(ResourceType.Gold, 80)
            });
            _view = new FakeResourceBarView();

            // NUnit reuses this object for every test of the class: anything a test changes must start over here.
            _presenter = null;
        }

        [TearDown]
        public void TearDown()
        {
            _presenter?.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ResourceBarPresenter(null, _view));
            Assert.Throws<ArgumentNullException>(() => new ResourceBarPresenter(_wallet, null));
        }

        [Test]
        public void Constructor_NoIcons_ShowsEveryResourceWithItsName()
        {
            _presenter = new ResourceBarPresenter(_wallet, _view);

            Assert.That(_view.Texts[ResourceType.Wood], Is.EqualTo(UiText.Resource(ResourceType.Wood, 150)));
            Assert.That(_view.Texts[ResourceType.Gold], Is.EqualTo(UiText.Resource(ResourceType.Gold, 80)));
            Assert.That(_view.SetCount, Is.EqualTo(4));
        }

        [Test]
        public void Constructor_ResourceWithIcon_ShowsOnlyTheAmount()
        {
            _view.WithIcon(ResourceType.Gold);

            _presenter = new ResourceBarPresenter(_wallet, _view);

            Assert.That(_view.Texts[ResourceType.Gold], Is.EqualTo(UiText.ResourceAmount(80)));
            Assert.That(_view.Texts[ResourceType.Wood], Is.EqualTo(UiText.Resource(ResourceType.Wood, 150)));
        }

        [Test]
        public void AmountChanged_RedrawsThatResource()
        {
            _view.WithIcon(ResourceType.Food);
            _presenter = new ResourceBarPresenter(_wallet, _view);

            _wallet.Add(ResourceType.Food, 25);

            Assert.That(_view.Texts[ResourceType.Food], Is.EqualTo(UiText.ResourceAmount(145)));
            Assert.That(_view.SetCount, Is.EqualTo(5));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter = new ResourceBarPresenter(_wallet, _view);
            _presenter.Dispose();

            _wallet.Add(ResourceType.Wood, 10);

            Assert.That(_view.SetCount, Is.EqualTo(4));
        }
    }
}
