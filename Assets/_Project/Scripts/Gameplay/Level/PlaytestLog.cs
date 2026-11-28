using System;
using System.IO;
using System.Text;
using EchoGame.Core.Events;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Narrative;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Playtest tool (task 2.16): writes what happens in the level to a CSV file, one row per event
    /// (enter, every run end with its reason and Wren's position, dialogue opened, fragment collected, exit;
    /// the complete row also carries the solve time and stars, task 4.5).
    /// One file per game session in [persistentDataPath]/Playtest. Runs only in the Editor and in
    /// Development builds (Debug.isDebugBuild), so a release build never writes it.
    /// Events are kept in a preallocated array during play (no allocation in a tick); the file is written
    /// when the level is completed and when the level is left (scene change, quit).
    /// Sits next to LevelManager on the LevelRig.
    /// </summary>
    [RequireComponent(typeof(LevelManager))]
    public class PlaytestLog : MonoBehaviour
    {
        private const int Capacity = 512;
        private const string FolderName = "Playtest";

        [Header("Listening to")]
        [Tooltip("Optional. EVT_DialogueToggled: counts terminal reads and level dialogue.")]
        [SerializeField] private BoolEventChannelSO _dialogueToggled;
        [Tooltip("Optional. EVT_FragmentCollected.")]
        [SerializeField] private FragmentEventChannelSO _fragmentCollected;

        // One file for the whole game session, shared by every level loaded in it.
        private static string s_filePath;

        private readonly PlaytestEvent[] _events = new PlaytestEvent[Capacity];
        private int _count;
        private LevelManager _level;
        private float _enterTime;
        private DateTime _enterClock;
        private bool _isActive;
        private bool _hasExited;

        // Domain reload is off: clear the session file between Play sessions in the Editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession()
        {
            s_filePath = null;
        }

        /// <summary>Folder the CSV files go to. Shown in the Console the first time a file is written.</summary>
        public static string FolderPath => Path.Combine(Application.persistentDataPath, FolderName);

        private void Awake()
        {
            _isActive = Debug.isDebugBuild;
            _level = GetComponent<LevelManager>();
            if (!_isActive)
            {
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (!_isActive)
            {
                return;
            }

            _level.OnRunEnded += HandleRunEnded;
            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised += HandleDialogueToggled;
            }

            if (_fragmentCollected != null)
            {
                _fragmentCollected.OnRaised += HandleFragmentCollected;
            }
        }

        private void Start()
        {
            _enterTime = Time.unscaledTime;
            _enterClock = DateTime.Now;
            _hasExited = false;
            Add(PlaytestEventKind.LevelEnter, RunEndReason.DebugReplay, 0f, null);
        }

        private void OnDisable()
        {
            if (!_isActive)
            {
                return;
            }

            _level.OnRunEnded -= HandleRunEnded;
            if (_dialogueToggled != null)
            {
                _dialogueToggled.OnRaised -= HandleDialogueToggled;
            }

            if (_fragmentCollected != null)
            {
                _fragmentCollected.OnRaised -= HandleFragmentCollected;
            }

            // Leaving the level (next level, main menu, F5, quit, or stopping Play).
            if (!_hasExited)
            {
                _hasExited = true;
                Add(PlaytestEventKind.LevelExit, RunEndReason.DebugReplay, 0f, null);
                Flush();
            }
        }

        private void HandleRunEnded(RunEndReason reason, Recording recording)
        {
            float runSeconds = recording != null ? recording.TickCount * Time.fixedDeltaTime : 0f;
            Add(PlaytestEventKind.RunEnd, reason, runSeconds, null);

            // A completed level is the moment most worth keeping; write it now in case the game is closed later.
            if (reason == RunEndReason.LevelCompleted)
            {
                // Task 4.5: the real solve time (the star clock) and the stars, for the Level Balance window.
                // The clock has already stopped here, so this is the final time.
                float solveSeconds = _level.SolveTime;
                _events[_count - 1].SolveSeconds = solveSeconds;
                _events[_count - 1].Stars = _level.LevelData != null ? _level.LevelData.RateStars(solveSeconds) : 0;
                Flush();
            }
        }

        private void HandleDialogueToggled(bool isOpen)
        {
            if (isOpen)
            {
                Add(PlaytestEventKind.DialogueOpened, RunEndReason.DebugReplay, 0f, null);
            }
        }

        private void HandleFragmentCollected(MemoryFragmentSO fragment)
        {
            Add(PlaytestEventKind.FragmentCollected, RunEndReason.DebugReplay, 0f, fragment != null ? fragment.Id : null);
        }

        private void Add(PlaytestEventKind kind, RunEndReason reason, float runSeconds, string detail)
        {
            if (!_isActive)
            {
                return;
            }

            if (_count == Capacity)
            {
                // Very long stay in one level: write what we have and keep going.
                Flush();
            }

            Vector2 position = _level.PlayerPosition;
            _events[_count++] = new PlaytestEvent
            {
                Kind = kind,
                Reason = reason,
                LevelSeconds = Time.unscaledTime - _enterTime,
                Run = _level.RunNumber,
                RunSeconds = runSeconds,
                X = position.x,
                Y = position.y,
                Echoes = _level.Echoes != null ? _level.Echoes.Count : 0,
                Detail = detail,
            };
        }

        // Runs on completion and on exit only, so the string work and file write here are fine.
        private void Flush()
        {
            if (_count == 0)
            {
                return;
            }

            try
            {
                bool isNewFile = s_filePath == null;
                if (isNewFile)
                {
                    Directory.CreateDirectory(FolderPath);
                    s_filePath = Path.Combine(FolderPath, "playtest_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".csv");
                    Debug.Log($"[Playtest] Logging to {s_filePath}");
                }

                var builder = new StringBuilder(_count * 64);
                if (isNewFile)
                {
                    builder.Append(PlaytestCsv.Header).Append('\n');
                }

                string levelId = _level.LevelData != null ? _level.LevelData.LevelId : gameObject.scene.name;
                for (int i = 0; i < _count; i++)
                {
                    string clock = _enterClock.AddSeconds(_events[i].LevelSeconds).ToString("HH:mm:ss");
                    PlaytestCsv.AppendRow(builder, clock, levelId, _events[i]);
                }

                File.AppendAllText(s_filePath, builder.ToString());
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Playtest] Could not write the log: {exception.Message}");
            }

            _count = 0;
        }
    }
}
