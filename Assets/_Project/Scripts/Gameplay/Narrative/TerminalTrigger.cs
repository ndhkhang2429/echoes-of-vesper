using EchoGame.Core.Events;
using EchoGame.Gameplay.Actors;
using UnityEngine;

namespace EchoGame.Gameplay.Narrative
{
    /// <summary>
    /// ARC terminal (GDD 6, 02_Story 6): Wren presses E inside its trigger area and the terminal asks
    /// the dialogue box to show its DialogueSO. Echoes replay the same E but are ignored (layer filter),
    /// so a recorded press never opens the box twice. The level pauses while the box is open
    /// (LevelManager), so reading costs no run time and echoes cannot drift.
    /// Visual only otherwise: the screen flickers until read once, animates while ARC talks, and an
    /// "E" prompt shows while Wren stands in range. Not resettable: a read terminal stays read.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TerminalTrigger : MonoBehaviour, IInteractable
    {
        // Alpha of the unread screen at the dim end of its flicker.
        private const float UnreadDimAlpha = 0.45f;

        [Header("Content")]
        [SerializeField] private DialogueSO _dialogue;

        [Header("Who can read")]
        [Tooltip("Layers that may open the terminal: Player only, so echoes replaying E do nothing.")]
        [SerializeField] private LayerMask _readerLayers;

        [Header("Broadcasting on")]
        [SerializeField] private DialogueEventChannelSO _dialogueRequested;

        [Header("Listening to")]
        [Tooltip("EVT_DialogueToggled: tells the screen when ARC stops talking.")]
        [SerializeField] private BoolEventChannelSO _dialogueToggled;

        [Header("Visuals")]
        [Tooltip("Screen with ARC's face (child Screen).")]
        [SerializeField] private SpriteRenderer _screen;
        [Tooltip("Face frames (monitor-face 1–4). Frame 0 is the resting face.")]
        [SerializeField] private Sprite[] _faceFrames = new Sprite[0];
        [Tooltip("Face frames per second while ARC talks.")]
        [SerializeField, Min(1f)] private float _talkFramesPerSecond = 8f;
        [Tooltip("Flickers per second of the screen until the terminal has been read once.")]
        [SerializeField, Min(0.1f)] private float _unreadFlickerRate = 1.2f;
        [Tooltip("Optional \"E\" sign shown while Wren is in range (child Prompt).")]
        [SerializeField] private GameObject _prompt;

        private int _readersInside;
        private bool _isTalking;
        private bool _isRead;
        private int _shownFrame = -1;
        private float _shownAlpha = -1f;

        public bool IsRead => _isRead;

        private void Awake()
        {
            if (!GetComponent<Collider2D>().isTrigger)
            {
                Debug.LogWarning($"{name}: the terminal's collider should be a trigger.", this);
            }

            if (_dialogue == null || _dialogueRequested == null)
            {
                Debug.LogWarning($"{name}: {nameof(TerminalTrigger)} needs a Dialogue and EVT_DialogueRequested.", this);
            }

            SetPromptVisible(false);
        }

        // Unity calls this when the component is added: make the area a trigger right away.
        private void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void OnEnable()
        {
            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised += HandleDialogueToggled;
            }
        }

        private void OnDisable()
        {
            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised -= HandleDialogueToggled;
            }
        }

        // Unscaled time: the level is paused (time scale 0) while ARC talks.
        private void Update()
        {
            if (_screen == null || _faceFrames.Length == 0)
            {
                return;
            }

            float time = Time.unscaledTime;
            int frame = _isTalking ? Mathf.FloorToInt(time * _talkFramesPerSecond) % _faceFrames.Length : 0;
            float alpha = 1f;
            if (!_isRead && !_isTalking)
            {
                // Smooth pulse between dim and full, so an unread terminal catches the eye.
                float wave = 0.5f + 0.5f * Mathf.Cos(time * _unreadFlickerRate * 2f * Mathf.PI);
                alpha = Mathf.Lerp(UnreadDimAlpha, 1f, wave);
            }

            if (frame != _shownFrame)
            {
                _shownFrame = frame;
                _screen.sprite = _faceFrames[frame];
            }

            if (!Mathf.Approximately(alpha, _shownAlpha))
            {
                _shownAlpha = alpha;
                Color color = _screen.color;
                color.a = alpha;
                _screen.color = color;
            }
        }

        /// <inheritdoc />
        public void Interact(CharacterInteractor interactor)
        {
            // Echoes replay Wren's E on the same tick and spot: only Wren reads.
            if (!IsReader(interactor.gameObject.layer) || _dialogue == null || _dialogueRequested == null)
            {
                return;
            }

            _isTalking = true;
            SetPromptVisible(false);
            _dialogueRequested.Raise(_dialogue);
        }

        // Only drives the prompt, so trigger messages (not part of the tick logic) are enough here.
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsReader(other.gameObject.layer))
            {
                return;
            }

            _readersInside++;
            SetPromptVisible(!_isTalking);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsReader(other.gameObject.layer))
            {
                return;
            }

            _readersInside = Mathf.Max(0, _readersInside - 1);
            SetPromptVisible(_readersInside > 0 && !_isTalking);
        }

        private void HandleDialogueToggled(bool isOpen)
        {
            if (isOpen || !_isTalking)
            {
                return;
            }

            _isTalking = false;
            _isRead = true;
            SetPromptVisible(_readersInside > 0);
        }

        private bool IsReader(int layer)
        {
            return (_readerLayers.value & (1 << layer)) != 0;
        }

        private void SetPromptVisible(bool isVisible)
        {
            if (_prompt != null && _prompt.activeSelf != isVisible)
            {
                _prompt.SetActive(isVisible);
            }
        }
    }
}
