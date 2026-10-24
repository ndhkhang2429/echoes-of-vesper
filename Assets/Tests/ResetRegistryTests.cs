using System;
using System.Collections.Generic;
using EchoGame.Gameplay.Level;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class ResetRegistryTests
    {
        /// <summary>Fake resettable that writes each call into a shared log.</summary>
        private class LoggingResettable : IResettable
        {
            private readonly string _name;
            private readonly List<string> _log;

            public LoggingResettable(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public void CaptureState() => _log.Add($"{_name}:Capture");
            public void RestoreState() => _log.Add($"{_name}:Restore");
        }

        private ResetRegistry _registry;
        private List<string> _log;

        [SetUp]
        public void SetUp()
        {
            _registry = new ResetRegistry();
            _log = new List<string>();
        }

        [Test]
        public void CaptureAll_And_RestoreAll_CallEveryItem_InRegistrationOrder()
        {
            _registry.Register(new LoggingResettable("A", _log));
            _registry.Register(new LoggingResettable("B", _log));

            _registry.CaptureAll();
            _registry.RestoreAll();

            CollectionAssert.AreEqual(new[] { "A:Capture", "B:Capture", "A:Restore", "B:Restore" }, _log);
        }

        [Test]
        public void Register_SameItemTwice_IsKeptOnce()
        {
            var item = new LoggingResettable("A", _log);

            _registry.Register(item);
            _registry.Register(item);
            _registry.RestoreAll();

            Assert.AreEqual(1, _registry.Count);
            CollectionAssert.AreEqual(new[] { "A:Restore" }, _log);
        }

        [Test]
        public void Unregister_RemovesItem()
        {
            var a = new LoggingResettable("A", _log);
            var b = new LoggingResettable("B", _log);
            _registry.Register(a);
            _registry.Register(b);

            _registry.Unregister(a);
            _registry.RestoreAll();

            CollectionAssert.AreEqual(new[] { "B:Restore" }, _log);
        }

        [Test]
        public void Clear_RemovesEverything()
        {
            _registry.Register(new LoggingResettable("A", _log));

            _registry.Clear();
            _registry.RestoreAll();

            Assert.AreEqual(0, _registry.Count);
            Assert.IsEmpty(_log);
        }

        [Test]
        public void Register_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _registry.Register(null));
        }
    }
}
