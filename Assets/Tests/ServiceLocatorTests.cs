using EchoGame.Core.Services;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class ServiceLocatorTests
    {
        private interface IFakeService { }

        private class FakeService : IFakeService { }

        [SetUp]
        public void SetUp()
        {
            ServiceLocator.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            ServiceLocator.Clear();
        }

        [Test]
        public void TryGet_ReturnsRegisteredService()
        {
            var service = new FakeService();
            ServiceLocator.Register<IFakeService>(service);

            Assert.IsTrue(ServiceLocator.TryGet(out IFakeService found));
            Assert.AreSame(service, found);
        }

        [Test]
        public void TryGet_ReturnsFalse_WhenNothingRegistered()
        {
            Assert.IsFalse(ServiceLocator.TryGet(out IFakeService found));
            Assert.IsNull(found);
        }

        [Test]
        public void Register_ReplacesPreviousService()
        {
            var first = new FakeService();
            var second = new FakeService();
            ServiceLocator.Register<IFakeService>(first);
            ServiceLocator.Register<IFakeService>(second);

            Assert.AreSame(second, ServiceLocator.Get<IFakeService>());
        }

        [Test]
        public void Unregister_IgnoresInstanceThatIsNotRegistered()
        {
            var real = new FakeService();
            var duplicate = new FakeService();
            ServiceLocator.Register<IFakeService>(real);

            ServiceLocator.Unregister<IFakeService>(duplicate);
            Assert.AreSame(real, ServiceLocator.Get<IFakeService>());

            ServiceLocator.Unregister<IFakeService>(real);
            Assert.IsFalse(ServiceLocator.TryGet(out IFakeService _));
        }
    }
}
