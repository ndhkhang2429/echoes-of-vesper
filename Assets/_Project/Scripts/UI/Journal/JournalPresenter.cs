using System.Collections.Generic;
using EchoGame.Core.Audio;
using EchoGame.Core.Events;
using EchoGame.Core.Save;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Narrative;
using EchoGame.UI.Menu;
using UnityEngine;

namespace EchoGame.UI.Journal
{
    /// <summary>
    /// Presenter of Iris's journal (MVP). J / Tab opens it during play; W / S choose a page; J / Tab / Esc close.
    /// Lists every fragment of the catalog, found or not, reading what was found from the save
    /// (ISaveService). Raises EVT_JournalToggled so LevelManager pauses the level while it is open, the
    /// same way as the dialogue box. Also shows a short "fragment found" notice when EVT_FragmentCollected
    /// arrives. Runs on unscaled time because the level is paused. Never changes gameplay itself.
    /// Open() is public so the menus (task 2.13) can open it too. The view has fewer row slots than the
    /// catalog has pages (13 slots, 19 pages): the list scrolls like the level select (MenuMath.FirstVisibleRow,
    /// task 3.9, fixes 07 backlog #22).
    /// </summary>
    public class JournalPresenter : MonoBehaviour
    {
        private const string MissingTitle = "? ? ?";
        private const string MissingBody = "This page is still lost somewhere in the city.";

        [Header("References")]
        [SerializeField] private JournalView _view;
        [SerializeField] private InputReaderSO _inputReader;
        [SerializeField] private MemoryFragmentCatalogSO _catalog;

        [Header("Listening to")]
        [Tooltip("Optional. EVT_FragmentCollected: shows the \"fragment found\" notice.")]
        [SerializeField] private FragmentEventChannelSO _fragmentCollected;

        [Header("Broadcasting on")]
        [Tooltip("True when the journal opens, false the frame after it closes. LevelManager pauses on it.")]
        [SerializeField] private BoolEventChannelSO _journalToggled;

        [Header("Feel")]
        [Tooltip("Seconds the \"fragment found\" notice stays fully visible.")]
        [SerializeField, Min(0f)] private float _toastHold = 3f;
        [Tooltip("Seconds the notice takes to fade out.")]
        [SerializeField, Min(0f)] private float _toastFade = 0.5f;
        [Tooltip("Optional. Played when the journal opens.")]
        [SerializeField] private AudioCueSO _openCue;
        [Tooltip("Optional. Played when the journal closes.")]
        [SerializeField] private AudioCueSO _closeCue;
        [Tooltip("Optional. Played when another page is chosen.")]
        [SerializeField] private AudioCueSO _selectCue;

        // Without a save service (Play From Boot off), pages found during this visit are kept here.
        private readonly List<string> _foundWithoutSave = new List<string>();
        private ISaveService _save;
        private IAudioService _audio;
        private MemoryFragmentSO _lastFound;
        private int _pageCount;
        private int _slotCount;
        private int _firstVisible;
        private int _selected;
        private float _toastTimeLeft;
        private bool _isOpen;
        private bool _isResumePending;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (_view == null || _inputReader == null || _catalog == null || _journalToggled == null)
            {
                Debug.LogError($"{nameof(JournalPresenter)} needs the View, the Input Reader, the Fragment Catalog and EVT_JournalToggled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            // Both optional: missing when Play From Boot is off.
            ServiceLocator.TryGet(out _save);
            ServiceLocator.TryGet(out _audio);
            _inputReader.OnOpenJournalPressed += Open;
            _inputReader.OnPreviousEntryPressed += HandlePreviousPressed;
            _inputReader.OnNextEntryPressed += HandleNextPressed;
            _inputReader.OnCloseJournalPressed += Close;
            if (_fragmentCollected != null)
            {
                _fragmentCollected.OnRaised += HandleFragmentCollected;
            }
        }

        private void OnDisable()
        {
            _inputReader.OnOpenJournalPressed -= Open;
            _inputReader.OnPreviousEntryPressed -= HandlePreviousPressed;
            _inputReader.OnNextEntryPressed -= HandleNextPressed;
            _inputReader.OnCloseJournalPressed -= Close;
            if (_fragmentCollected != null)
            {
                _fragmentCollected.OnRaised -= HandleFragmentCollected;
            }

            if (_isOpen)
            {
                // The level is going away; LevelManager restores the time scale itself.
                _inputReader.DisableJournalInput();
                _isOpen = false;
            }

            _isResumePending = false;
        }

        private void Update()
        {
            if (_isResumePending)
            {
                // One frame after closing: the key that closed the journal has been fully handled,
                // so turning gameplay input back on cannot reopen it or reach Wren.
                _isResumePending = false;
                _journalToggled.Raise(false);
            }

            if (_toastTimeLeft > 0f)
            {
                _toastTimeLeft -= Time.unscaledDeltaTime;
                _view.SetToastAlpha(JournalMath.ToastAlpha(_toastTimeLeft, _toastFade));
            }
        }

        /// <summary>Opens the journal on the newest page found. Does nothing if it is already open.</summary>
        public void Open()
        {
            if (_isOpen || _isResumePending)
            {
                return;
            }

            _isOpen = true;
            // Pause first: gameplay input goes off before the journal map comes on.
            _journalToggled.Raise(true);
            _inputReader.EnableJournalInput();
            HideToast();
            FillList();
            Select(DefaultSelection());
            _view.ShowBook();
            PlayCue(_openCue);
        }

        /// <summary>Closes the journal. The level resumes one frame later.</summary>
        public void Close()
        {
            if (!_isOpen)
            {
                return;
            }

            _isOpen = false;
            _view.HideBook();
            _inputReader.DisableJournalInput();
            _isResumePending = true;
            PlayCue(_closeCue);
        }

        private void HandlePreviousPressed()
        {
            ChangeSelection(-1);
        }

        private void HandleNextPressed()
        {
            ChangeSelection(1);
        }

        private void ChangeSelection(int delta)
        {
            if (!_isOpen || _pageCount <= 1)
            {
                return;
            }

            Select(JournalMath.Step(_selected, delta, _pageCount));
            PlayCue(_selectCue);
        }

        private void HandleFragmentCollected(MemoryFragmentSO fragment)
        {
            if (fragment == null)
            {
                return;
            }

            if (!_foundWithoutSave.Contains(fragment.Id))
            {
                _foundWithoutSave.Add(fragment.Id);
            }

            _lastFound = fragment;
            if (!_isOpen)
            {
                _view.SetToastTitle(fragment.Title);
                _toastTimeLeft = _toastHold + _toastFade;
                _view.SetToastAlpha(1f);
            }
        }

        // Counts the pages found and sizes the list. Runs once per opening, never per frame.
        private void FillList()
        {
            _pageCount = _catalog.Count;
            _slotCount = Mathf.Min(_pageCount, _view.RowCapacity);
            _firstVisible = 0;
            _view.SetRowCount(_slotCount);

            int foundCount = 0;
            for (int i = 0; i < _pageCount; i++)
            {
                if (IsFound(_catalog.Get(i)))
                {
                    foundCount++;
                }
            }

            _view.SetCount(foundCount + "/" + _pageCount);
            FillRows();
        }

        // Writes the pages from _firstVisible into the row slots. Runs on opening and when the list scrolls.
        private void FillRows()
        {
            for (int slot = 0; slot < _slotCount; slot++)
            {
                MemoryFragmentSO fragment = _catalog.Get(_firstVisible + slot);
                bool isFound = IsFound(fragment);
                string number = fragment != null ? fragment.Number.ToString("00") : "--";
                string title = isFound ? fragment.Title : MissingTitle;
                _view.SetRow(slot, number + " " + title, isFound);
            }

            _view.SetMoreArrows(_firstVisible > 0, _firstVisible + _slotCount < _pageCount);
        }

        private void Select(int index)
        {
            _selected = index;
            int first = MenuMath.FirstVisibleRow(index, _firstVisible, _slotCount, _pageCount);
            if (first != _firstVisible)
            {
                _firstVisible = first;
                FillRows();
            }

            _view.SelectRow(index - _firstVisible);
            MemoryFragmentSO fragment = index < _pageCount ? _catalog.Get(index) : null;
            if (fragment == null)
            {
                _view.SetPage(MissingTitle, string.Empty, string.Empty);
                return;
            }

            string meta = "LEVEL " + JournalMath.FormatLevel(fragment.LevelId);
            if (IsFound(fragment))
            {
                _view.SetPage(fragment.Title.ToUpperInvariant(), meta, fragment.Body);
                if (_view.IsPageOverflowing)
                {
                    Debug.LogWarning($"{fragment.name}: the page text is too long for the journal. Shorten it.", fragment);
                }
            }
            else
            {
                _view.SetPage(MissingTitle, meta, MissingBody);
            }
        }

        // The page just found, else the first found page, else the first page.
        private int DefaultSelection()
        {
            int lastIndex = _lastFound != null ? _catalog.IndexOf(_lastFound) : -1;
            if (lastIndex >= 0 && lastIndex < _pageCount)
            {
                return lastIndex;
            }

            for (int i = 0; i < _pageCount; i++)
            {
                if (IsFound(_catalog.Get(i)))
                {
                    return i;
                }
            }

            return 0;
        }

        private bool IsFound(MemoryFragmentSO fragment)
        {
            if (fragment == null)
            {
                return false;
            }

            return _save != null ? _save.Data.HasFragment(fragment.Id) : _foundWithoutSave.Contains(fragment.Id);
        }

        private void HideToast()
        {
            _toastTimeLeft = 0f;
            _view.SetToastAlpha(0f);
        }

        private void PlayCue(AudioCueSO cue)
        {
            if (_audio != null && cue != null)
            {
                _audio.Play(cue);
            }
        }
    }
}
