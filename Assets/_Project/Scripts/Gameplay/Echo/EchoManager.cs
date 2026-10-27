using System;
using System.Collections.Generic;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Actors;
using EchoGame.Gameplay.Commands;
using UnityEngine;

namespace EchoGame.Gameplay.Echo
{
    /// <summary>
    /// Keeps the level's echoes (GDD 4.3): up to MaxEchoes slots, oldest first.
    /// A new echo replaces the oldest one when the slots are full (FIFO).
    /// Only changes slots when LevelManager tells it to, on a tick boundary,
    /// so every echo always starts its replay on the same tick as the new run.
    /// </summary>
    public class EchoManager : MonoBehaviour
    {
        /// <summary>One remembered run: the echo showing it, what to replay and where it started.</summary>
        private struct EchoSlot
        {
            public EchoController Echo;
            public Recording Recording;
            public MotorSnapshot StartState;
        }

        [Header("Config")]
        [SerializeField] private EchoController _echoPrefab;
        [Tooltip("Optional. Parent of the spawned echoes. Empty = this object.")]
        [SerializeField] private Transform _echoParent;

        [Header("Broadcasting on")]
        [Tooltip("Optional. Raised with the new echo count.")]
        [SerializeField] private IntEventChannelSO _echoCountChanged;

        private readonly List<EchoSlot> _slots = new List<EchoSlot>(4);
        private EchoFactory _factory;

        /// <summary>Raised with the new echo count whenever an echo is added or removed.</summary>
        public event Action<int> OnEchoCountChanged;

        /// <summary>Raised when an echo has replayed its whole recording.</summary>
        public event Action<EchoController> OnEchoFinished;

        /// <summary>Raised when an echo touches a hazard and vanishes for the rest of the run.</summary>
        public event Action<EchoController> OnEchoVanished;

        /// <summary>
        /// Raised just before a visible echo is replaced (FIFO) or removed (Q / R),
        /// while it still shows its last pose. Vanished echoes are already hidden and are skipped.
        /// </summary>
        public event Action<EchoController> OnEchoRemoved;

        public int Count => _slots.Count;
        public int MaxEchoes { get; private set; }
        public bool IsInitialized => _factory != null;

        /// <summary>The echo of the most recent kept run, or null.</summary>
        public EchoController Newest => _slots.Count > 0 ? _slots[_slots.Count - 1].Echo : null;

        /// <summary>Echo at <paramref name="index"/>; 0 is the oldest.</summary>
        public EchoController GetEcho(int index)
        {
            return _slots[index].Echo;
        }

        /// <summary>Sets the slot count from the level data and creates every echo up front.</summary>
        public void Initialize(int maxEchoes)
        {
            if (_echoPrefab == null)
            {
                Debug.LogError($"{nameof(EchoManager)} needs the Echo prefab.", this);
                return;
            }

            MaxEchoes = Mathf.Max(1, maxEchoes);
            Transform parent = _echoParent != null ? _echoParent : transform;
            _factory = new EchoFactory(_echoPrefab, parent, MaxEchoes);
            _factory.Prewarm(MaxEchoes);
        }

        /// <summary>
        /// Turns a finished run into the newest echo. When full, the oldest echo goes first.
        /// The echo stays hidden until PlayAll().
        /// </summary>
        public void AddEcho(Recording recording, in MotorSnapshot startState)
        {
            if (_factory == null || recording == null)
            {
                return;
            }

            if (_slots.Count >= MaxEchoes)
            {
                ReleaseSlot(0);
            }

            EchoController echo = _factory.Get();
            echo.OnPlaybackFinished += HandleEchoFinished;
            echo.OnVanished += HandleEchoVanished;
            _slots.Add(new EchoSlot { Echo = echo, Recording = recording, StartState = startState });
            NotifyCountChanged();
        }

        /// <summary>Removes the most recent echo (key Q). False if there is none.</summary>
        public bool RemoveNewest()
        {
            if (_slots.Count == 0)
            {
                return false;
            }

            ReleaseSlot(_slots.Count - 1);
            NotifyCountChanged();
            return true;
        }

        /// <summary>Removes every echo (key R).</summary>
        public void Clear()
        {
            if (_slots.Count == 0)
            {
                return;
            }

            for (int i = _slots.Count - 1; i >= 0; i--)
            {
                ReleaseSlot(i);
            }

            NotifyCountChanged();
        }

        /// <summary>Restarts every echo from tick 0 of its recording. Call on a tick boundary.</summary>
        public void PlayAll()
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                EchoSlot slot = _slots[i];
                slot.Echo.Play(slot.Recording, slot.StartState);
            }
        }

        private void ReleaseSlot(int index)
        {
            EchoController echo = _slots[index].Echo;
            _slots.RemoveAt(index);
            echo.OnPlaybackFinished -= HandleEchoFinished;
            echo.OnVanished -= HandleEchoVanished;
            if (echo.gameObject.activeSelf)
            {
                OnEchoRemoved?.Invoke(echo);
            }

            _factory.Release(echo);
        }

        private void HandleEchoFinished(EchoController echo)
        {
            OnEchoFinished?.Invoke(echo);
        }

        private void HandleEchoVanished(EchoController echo)
        {
            OnEchoVanished?.Invoke(echo);
        }

        private void NotifyCountChanged()
        {
            OnEchoCountChanged?.Invoke(_slots.Count);
            if (_echoCountChanged != null)
            {
                _echoCountChanged.Raise(_slots.Count);
            }
        }
    }
}
