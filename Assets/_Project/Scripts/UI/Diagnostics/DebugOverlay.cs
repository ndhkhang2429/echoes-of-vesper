using System.Text;
using EchoGame.Core.Scenes;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Commands;
using EchoGame.Gameplay.Echo;
using EchoGame.Gameplay.Input;
using EchoGame.Gameplay.Level;
using EchoGame.Gameplay.Player;
using UnityEngine;

namespace EchoGame.UI.Diagnostics
{
    /// <summary>
    /// Development-only text panel showing the run's tick, recorded command count,
    /// run state, player state, the playback of every echo and the frame rate (task 4.3, to check VSync
    /// in a build). Toggled with the Dev/ToggleOverlay action (F3).
    /// Dev/ReloadScene (F5) reloads the scene through the scene service.
    /// Only reads gameplay objects, never changes them, so it cannot cause echo desync.
    /// The text is rebuilt only when a shown value changes, never in OnGUI.
    /// Removes itself in release builds.
    /// </summary>
    public class DebugOverlay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputReaderSO _inputReader;
        [SerializeField] private CommandRecorder _recorder;
        [Tooltip("Optional. Shows the run number and level state instead of Recording / Stopped.")]
        [SerializeField] private LevelManager _levelManager;
        [Tooltip("Optional.")]
        [SerializeField] private PlayerController _player;
        [Tooltip("Optional. Lists every echo with its replay tick.")]
        [SerializeField] private EchoManager _echoManager;

        [Header("Settings")]
        [SerializeField] private bool _visibleOnStart = true;
        [Tooltip("Text height as a fraction of the screen height.")]
        [SerializeField, Range(0.01f, 0.06f)] private float _fontScale = 0.025f;
        [SerializeField] private Color _backgroundColor = new Color(0f, 0f, 0f, 0.6f);

        private const float Margin = 8f;
        private const float PanelWidthFraction = 0.28f;
        private const int UnsetValue = int.MinValue;
        private const int VanishedValue = int.MinValue + 1;
        // Frame rate is averaged over this many seconds (unscaled), so the number is readable.
        private const float FpsWindow = 0.5f;

        private readonly StringBuilder _builder = new StringBuilder(256);
        private readonly GUIContent _content = new GUIContent();
        private GUIStyle _style;
        private Texture2D _background;
        private bool _isVisible;

        // Last shown values; the text is rebuilt only when one of them changes.
        private bool _shownRecording;
        private int _shownLevelState = UnsetValue;
        private int _shownRunNumber = UnsetValue;
        // Solve clock in tenths of a second (task 4.4b), so the text only rebuilds when the shown value changes.
        private int _shownSolveTenths = UnsetValue;
        private int _shownTick = UnsetValue;
        private int _shownCommands = UnsetValue;
        private int _shownPlayerState = UnsetValue;
        private int _shownEchoCount = UnsetValue;
        private readonly int[] _shownEchoTicks = new int[LevelDataSO.MaxEchoesLimit];
        private int _shownFps = UnsetValue;
        private int _fpsFrames;
        private float _fpsTime;

        private void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                Destroy(this);
                return;
            }

            _isVisible = _visibleOnStart;
        }

        private void OnEnable()
        {
            _inputReader.EnableDevInput();
            _inputReader.OnToggleOverlayPressed += HandleTogglePressed;
            _inputReader.OnReloadScenePressed += HandleReloadScenePressed;
        }

        private void OnDisable()
        {
            _inputReader.OnToggleOverlayPressed -= HandleTogglePressed;
            _inputReader.OnReloadScenePressed -= HandleReloadScenePressed;
        }

        private void OnDestroy()
        {
            if (_background != null)
            {
                Destroy(_background);
            }
        }

        private void HandleTogglePressed()
        {
            _isVisible = !_isVisible;
        }

        private void HandleReloadScenePressed()
        {
            if (ServiceLocator.TryGet(out ISceneService scenes))
            {
                scenes.ReloadActiveScene();
            }
            else
            {
                Debug.LogWarning("F5 needs the Boot scene: turn on EchoGame → Play From Boot.", this);
            }
        }

        // LateUpdate runs after this frame's physics steps, so the values are final for the frame.
        private void LateUpdate()
        {
            if (!_isVisible)
            {
                return;
            }

            int fps = MeasureFps();

            bool recording = _recorder != null && _recorder.IsRecording;
            int tick = _recorder != null ? _recorder.CurrentTick : 0;
            int commands = _recorder != null ? _recorder.CommandCount : 0;
            int levelState = _levelManager != null ? (int)_levelManager.CurrentStateId : UnsetValue;
            int runNumber = _levelManager != null ? _levelManager.RunNumber : UnsetValue;
            int solveTenths = _levelManager != null ? Mathf.FloorToInt(_levelManager.SolveTime * 10f) : UnsetValue;
            int playerState = _player != null ? (int)_player.CurrentStateId : UnsetValue;
            int echoCount = _echoManager != null ? Mathf.Min(_echoManager.Count, _shownEchoTicks.Length) : UnsetValue;
            bool echoesChanged = echoCount != _shownEchoCount;
            for (int i = 0; i < echoCount; i++)
            {
                int echoTick = ReadEchoTick(i);
                if (echoTick != _shownEchoTicks[i])
                {
                    _shownEchoTicks[i] = echoTick;
                    echoesChanged = true;
                }
            }

            if (!echoesChanged && recording == _shownRecording && levelState == _shownLevelState
                && runNumber == _shownRunNumber && tick == _shownTick && commands == _shownCommands
                && playerState == _shownPlayerState && fps == _shownFps && solveTenths == _shownSolveTenths)
            {
                return;
            }

            _shownRecording = recording;
            _shownLevelState = levelState;
            _shownRunNumber = runNumber;
            _shownSolveTenths = solveTenths;
            _shownTick = tick;
            _shownCommands = commands;
            _shownPlayerState = playerState;
            _shownEchoCount = echoCount;
            _shownFps = fps;
            RebuildText();
        }

        /// <summary>Frames per second over the last FpsWindow; keeps the last value between windows.</summary>
        private int MeasureFps()
        {
            _fpsFrames++;
            _fpsTime += Time.unscaledDeltaTime;
            if (_fpsTime < FpsWindow)
            {
                return _shownFps;
            }

            int fps = Mathf.RoundToInt(_fpsFrames / _fpsTime);
            _fpsFrames = 0;
            _fpsTime = 0f;
            return fps;
        }

        /// <summary>
        /// Replay tick of echo <paramref name="index"/>, UnsetValue once it stands still,
        /// or VanishedValue after it touched a hazard.
        /// </summary>
        private int ReadEchoTick(int index)
        {
            EchoController echo = _echoManager.GetEcho(index);
            if (echo.IsVanished)
            {
                return VanishedValue;
            }

            return echo.IsPlaying ? echo.CurrentTick : UnsetValue;
        }

        private void RebuildText()
        {
            _builder.Clear();
            _builder.Append("DEBUG (F3)\n");
            if (_shownFps != UnsetValue)
            {
                _builder.Append("FPS: ").Append(_shownFps).Append('\n');
            }

            if (_levelManager != null)
            {
                _builder.Append("Run ").Append(_shownRunNumber).Append(": ")
                    .Append(_levelManager.CurrentStateId.ToString()).Append('\n');
                // Whole level so far (task 4.4b); ints only, so the text costs no allocation.
                _builder.Append("Solve: ").Append(_shownSolveTenths / 10).Append('.').Append(_shownSolveTenths % 10).Append(" s\n");
            }
            else
            {
                _builder.Append("Run: ").Append(_shownRecording ? "Recording" : "Stopped").Append('\n');
            }

            _builder.Append("Tick: ").Append(_shownTick).Append('\n');
            _builder.Append("Commands: ").Append(_shownCommands).Append('\n');

            if (_player != null)
            {
                _builder.Append("Player: ").Append(_player.CurrentStateId.ToString()).Append('\n');
            }

            if (_echoManager != null)
            {
                _builder.Append("Echoes: ").Append(_shownEchoCount).Append('/')
                    .Append(_echoManager.MaxEchoes).Append('\n');
                for (int i = 0; i < _shownEchoCount; i++)
                {
                    // 1 is the oldest echo, the last one is the newest.
                    _builder.Append("  ").Append(i + 1).Append(": ");
                    if (_shownEchoTicks[i] == UnsetValue)
                    {
                        _builder.Append("done");
                    }
                    else if (_shownEchoTicks[i] == VanishedValue)
                    {
                        _builder.Append("vanished");
                    }
                    else
                    {
                        _builder.Append("tick ").Append(_shownEchoTicks[i]);
                    }

                    _builder.Append('\n');
                }
            }

            // Drop the last line break so the panel has no empty row.
            _builder.Length--;
            _content.text = _builder.ToString();
        }

        private void OnGUI()
        {
            if (!_isVisible || Event.current.type != EventType.Repaint)
            {
                return;
            }

            if (_style == null)
            {
                CreateStyle();
            }

            int fontSize = Mathf.Max(10, Mathf.RoundToInt(Screen.height * _fontScale));
            if (_style.fontSize != fontSize)
            {
                _style.fontSize = fontSize;
            }

            float width = Screen.width * PanelWidthFraction;
            float height = _style.CalcHeight(_content, width);
            // Bottom left, so it never covers the HUD's echo slots in the top left corner.
            GUI.Label(new Rect(Margin, Screen.height - height - Margin, width, height), _content, _style);
        }

        // GUI.skin can only be read inside OnGUI, so the style is created on the first draw.
        private void CreateStyle()
        {
            _background = new Texture2D(1, 1);
            _background.SetPixel(0, 0, _backgroundColor);
            _background.Apply();

            _style = new GUIStyle(GUI.skin.label)
            {
                wordWrap = false,
                richText = false,
                padding = new RectOffset(8, 8, 6, 6),
            };
            _style.normal.background = _background;
            _style.normal.textColor = Color.white;
        }
    }
}