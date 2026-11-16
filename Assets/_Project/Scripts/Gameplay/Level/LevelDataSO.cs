using EchoGame.Core.Audio;
using EchoGame.Gameplay.Narrative;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Everything that makes one level different from another: its id, name and echo rules.
    /// One asset per level, in Data/Levels, named Level_&lt;area&gt;-&lt;number&gt;.
    /// </summary>
    [CreateAssetMenu(fileName = "Level_", menuName = "EchoGame/Level/Level Data")]
    public class LevelDataSO : ScriptableObject
    {
        // 0 = a level without echoes (1-1): F does nothing and runs never time out.
        private const int MinEchoes = 0;
        /// <summary>Most echoes any level may allow. Debug tools size their buffers with it.</summary>
        public const int MaxEchoesLimit = 4;

        [Header("Identity")]
        [Tooltip("Stable id used by the save file, e.g. \"1-02\". Never change it after release.")]
        [SerializeField] private string _levelId = "";
        [Tooltip("Name shown to the player, in English.")]
        [SerializeField] private string _displayName = "";
        [Tooltip("Scene file of this level, by name (e.g. \"Level_1-2\"). Must be in File → Build Profiles → Scene List.")]
        [SerializeField] private string _sceneName = "";

        [Header("Echo rules")]
        [Tooltip("Most echoes alive at once (GDD 4.3). The oldest is replaced when full. 0 = no echoes: F does nothing and runs never time out.")]
        [SerializeField, Range(MinEchoes, MaxEchoesLimit)] private int _maxEchoes = 3;
        [Tooltip("Fewest echoes the designer needed. The results screen compares the player's echoes with it.")]
        [SerializeField, Range(0, MaxEchoesLimit)] private int _par = 1;
        [Tooltip("A run ends by itself after this many seconds (GDD 4.1). Ignored when Max Echoes is 0.")]
        [SerializeField, Min(1f)] private float _maxRunDuration = 60f;

        [Header("Audio")]
        [Tooltip("Music for this level (Cue_Music_...). Levels of the same area share one cue, so it keeps playing between them.")]
        [SerializeField] private AudioCueSO _music;

        [Header("Story")]
        [Tooltip("Optional. Wren and ARC's opening lines (DLG_<level>_Intro), shown once when the first run starts.")]
        [SerializeField] private DialogueSO _introDialogue;
        [Tooltip("Optional. Wren and ARC's closing lines (DLG_<level>_Outro), shown after Wren reaches the exit gate, before the results screen.")]
        [SerializeField] private DialogueSO _outroDialogue;
        [Tooltip("True only for the last level (3-F): reaching the exit plays the ending (EndingDirector in the scene) "
                 + "instead of the outro and the results screen. The completion is still saved.")]
        [SerializeField] private bool _isFinale;

        public string LevelId => _levelId;
        public string DisplayName => _displayName;
        public string SceneName => _sceneName;
        public int MaxEchoes => _maxEchoes;
        /// <summary>False for a level without echoes (Max Echoes 0): no F, no run time limit, no echo HUD.</summary>
        public bool UsesEchoes => _maxEchoes > 0;
        public int Par => _par;
        public float MaxRunDuration => _maxRunDuration;
        public AudioCueSO Music => _music;
        public DialogueSO IntroDialogue => _introDialogue;
        public DialogueSO OutroDialogue => _outroDialogue;
        /// <summary>True for 3-F: the ending replaces the results screen (task 3.8).</summary>
        public bool IsFinale => _isFinale;

        private void OnValidate()
        {
            // A level that needs more echoes than it allows cannot be solved.
            if (_par > _maxEchoes)
            {
                _par = _maxEchoes;
            }
        }
    }
}