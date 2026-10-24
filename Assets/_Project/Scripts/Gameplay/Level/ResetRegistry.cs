using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// The list of every IResettable in a level. LevelManager owns one, fills it once
    /// when the level loads, then captures and restores everything with one call.
    /// Plain C# (no MonoBehaviour) so it can be tested in EditMode.
    /// </summary>
    public sealed class ResetRegistry
    {
        private const int InitialCapacity = 64;

        private readonly List<IResettable> _items = new List<IResettable>(InitialCapacity);
        private readonly List<GameObject> _rootBuffer = new List<GameObject>(InitialCapacity);
        private readonly List<IResettable> _componentBuffer = new List<IResettable>(InitialCapacity);

        /// <summary>Number of registered objects.</summary>
        public int Count => _items.Count;

        /// <summary>
        /// Registers every IResettable component in the scene, inactive ones included,
        /// in hierarchy order. Call once at level load, never during play (it walks the whole scene).
        /// </summary>
        public void CollectFromScene(Scene scene)
        {
            scene.GetRootGameObjects(_rootBuffer);
            for (int i = 0; i < _rootBuffer.Count; i++)
            {
                _rootBuffer[i].GetComponentsInChildren(true, _componentBuffer);
                for (int j = 0; j < _componentBuffer.Count; j++)
                {
                    Register(_componentBuffer[j]);
                }
            }

            _rootBuffer.Clear();
            _componentBuffer.Clear();
        }

        /// <summary>Adds one object, e.g. something spawned after the level loaded. Duplicates are ignored.</summary>
        public void Register(IResettable item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (!_items.Contains(item))
            {
                _items.Add(item);
            }
        }

        /// <summary>Removes one object, e.g. before it is destroyed.</summary>
        public void Unregister(IResettable item)
        {
            _items.Remove(item);
        }

        /// <summary>Removes every object.</summary>
        public void Clear()
        {
            _items.Clear();
        }

        /// <summary>Calls CaptureState on every object, in registration order.</summary>
        public void CaptureAll()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].CaptureState();
            }
        }

        /// <summary>Calls RestoreState on every object, in registration order.</summary>
        public void RestoreAll()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].RestoreState();
            }
        }
    }
}
