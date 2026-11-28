using System;
using System.Globalization;
using System.IO;
using EchoGame.Gameplay.Level;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// One table for balancing every level (task 4.5): echo rules and star times of each LevelDataSO in the
    /// LevelCatalog, next to what the playtest logs (PlaytestLog CSV files) say about it. Edits go straight to
    /// the assets, with Undo. "Stars" sets the three star times from the fastest logged solve
    /// (StarRating.SuggestTimes: gold = fastest clean solve × 1.25, silver 2 ×, bronze 3.4 × but at least gold + 2 min,
    /// rounded up to 5 s).
    /// Menu: EchoGame → Level → Balance Table.
    /// </summary>
    public class LevelBalanceWindow : EditorWindow
    {
        private const string CatalogPath = "Assets/_Project/Data/Levels/LevelCatalog.asset";
        private const string FolderPrefKey = "EchoGame.LevelBalance.Folder";
        private const string SincePrefKey = "EchoGame.LevelBalance.Since";
        private const string FilePrefix = "playtest_";

        private static readonly Color WarnColour = new Color(1f, 0.55f, 0.35f);

        private LevelCatalogSO _catalog;
        private PlaytestSummary _summary = new PlaytestSummary();
        private string _folder;
        private string _since;
        private Vector2 _scroll;

        [MenuItem("EchoGame/Level/Balance Table")]
        private static void Open()
        {
            var window = GetWindow<LevelBalanceWindow>("Level Balance");
            window.minSize = new Vector2(900f, 300f);
        }

        private void OnEnable()
        {
            _catalog = AssetDatabase.LoadAssetAtPath<LevelCatalogSO>(CatalogPath);
            _folder = EditorPrefs.GetString(FolderPrefKey, PlaytestLog.FolderPath);
            _since = EditorPrefs.GetString(SincePrefKey, string.Empty);
            ReadLogs();
        }

        private void OnGUI()
        {
            DrawLogBar();
            if (_catalog == null)
            {
                EditorGUILayout.HelpBox($"No LevelCatalog at {CatalogPath}.", MessageType.Error);
                return;
            }

            EditorGUILayout.HelpBox(
                "Max / Par / Run s / Gold / Silver / Bronze edit the Level_ assets (Ctrl+Z undoes). Clears, Fastest (clean: runs since the last R), 1st med "
                + "(median first solve per player), Deaths, Time up, Gave up and Longest run come from the logs. "
                + "Orange: the median first solve is slower than Bronze (most new players get 0 stars), or the longest run "
                + "is within 5 s of the run limit. \"Stars\" = gold from Fastest × 1.25, silver 2 ×, bronze 3.4 × (at least gold + 2 min).",
                MessageType.None);

            DrawHeader();
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            for (int i = 0; i < _catalog.Count; i++)
            {
                DrawRow(_catalog.Get(i));
            }

            EditorGUILayout.EndScrollView();
            DrawFooter();
        }

        private void DrawLogBar()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Logs", GUILayout.Width(36f));
                string folder = EditorGUILayout.TextField(_folder);
                if (folder != _folder)
                {
                    _folder = folder;
                    EditorPrefs.SetString(FolderPrefKey, _folder);
                }

                if (GUILayout.Button("Browse…", GUILayout.Width(70f)))
                {
                    string picked = EditorUtility.OpenFolderPanel("Playtest logs", _folder, string.Empty);
                    if (!string.IsNullOrEmpty(picked))
                    {
                        _folder = picked;
                        EditorPrefs.SetString(FolderPrefKey, _folder);
                        ReadLogs();
                    }
                }

                if (GUILayout.Button("Default", GUILayout.Width(60f)))
                {
                    _folder = PlaytestLog.FolderPath;
                    EditorPrefs.SetString(FolderPrefKey, _folder);
                    ReadLogs();
                }

                EditorGUILayout.LabelField(new GUIContent("From", "Only files from this date on (yyyy-MM-dd). Empty = all."), GUILayout.Width(36f));
                string since = EditorGUILayout.TextField(_since, GUILayout.Width(80f));
                if (since != _since)
                {
                    _since = since;
                    EditorPrefs.SetString(SincePrefKey, _since);
                }

                if (GUILayout.Button("Reload", GUILayout.Width(60f)))
                {
                    ReadLogs();
                }
            }

            EditorGUILayout.LabelField($"{_summary.FileCount} log file(s) read.", EditorStyles.miniLabel);
        }

        private static void DrawHeader()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                Head("Level", 38f);
                Head("Name", 110f);
                Head("Max", 36f);
                Head("Par", 36f);
                Head("Run s", 46f);
                Head("Gold", 46f);
                Head("Silver", 46f);
                Head("Bronze", 46f);
                Head("Clears", 44f);
                Head("Fastest", 52f);
                Head("1st med", 52f);
                Head("Deaths", 46f);
                Head("Time up", 50f);
                Head("Gave up", 50f);
                Head("Longest", 52f);
                Head(string.Empty, 50f);
            }
        }

        private static void Head(string text, float width)
        {
            GUILayout.Label(text, EditorStyles.miniBoldLabel, GUILayout.Width(width));
        }

        private void DrawRow(LevelDataSO level)
        {
            if (level == null)
            {
                return;
            }

            var so = new SerializedObject(level);
            SerializedProperty maxEchoes = so.FindProperty("_maxEchoes");
            SerializedProperty par = so.FindProperty("_par");
            SerializedProperty runDuration = so.FindProperty("_maxRunDuration");
            SerializedProperty gold = so.FindProperty("_goldTime");
            SerializedProperty silver = so.FindProperty("_silverTime");
            SerializedProperty bronze = so.FindProperty("_bronzeTime");
            PlaytestLevelStats stats = _summary.Get(level.LevelId);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(level.LevelId, EditorStyles.label, GUILayout.Width(38f)))
                {
                    EditorGUIUtility.PingObject(level);
                }

                GUILayout.Label(level.DisplayName, GUILayout.Width(110f));
                maxEchoes.intValue = Mathf.Clamp(EditorGUILayout.IntField(maxEchoes.intValue, GUILayout.Width(36f)), 0, LevelDataSO.MaxEchoesLimit);
                par.intValue = Mathf.Clamp(EditorGUILayout.IntField(par.intValue, GUILayout.Width(36f)), 0, LevelDataSO.MaxEchoesLimit);
                runDuration.floatValue = Mathf.Max(1f, EditorGUILayout.FloatField(runDuration.floatValue, GUILayout.Width(46f)));
                gold.floatValue = Mathf.Max(0f, EditorGUILayout.FloatField(gold.floatValue, GUILayout.Width(46f)));
                silver.floatValue = Mathf.Max(0f, EditorGUILayout.FloatField(silver.floatValue, GUILayout.Width(46f)));
                bronze.floatValue = Mathf.Max(0f, EditorGUILayout.FloatField(bronze.floatValue, GUILayout.Width(46f)));

                if (stats == null)
                {
                    GUILayout.Label("no log", EditorStyles.miniLabel, GUILayout.Width(44f));
                }
                else
                {
                    float firstMedian = stats.MedianFirstClear;
                    bool isHard = firstMedian > bronze.floatValue && bronze.floatValue > 0f;
                    bool isTight = level.UsesEchoes && stats.LongestRun > runDuration.floatValue - 5f;
                    Cell(stats.Clears.ToString(CultureInfo.InvariantCulture), 44f, false);
                    Cell(Seconds(stats.Fastest), 52f, false);
                    Cell(Seconds(firstMedian), 52f, isHard);
                    Cell(stats.Deaths.ToString(CultureInfo.InvariantCulture), 46f, false);
                    Cell(stats.TimeUps.ToString(CultureInfo.InvariantCulture), 50f, stats.TimeUps > 0);
                    Cell(stats.GaveUp.ToString(CultureInfo.InvariantCulture), 50f, stats.GaveUp > 0);
                    Cell(Seconds(stats.LongestRun), 52f, isTight);

                    using (new EditorGUI.DisabledScope(stats.Fastest <= 0f))
                    {
                        if (GUILayout.Button(new GUIContent("Stars", "Gold / Silver / Bronze from Fastest"), EditorStyles.miniButton, GUILayout.Width(50f)))
                        {
                            StarRating.SuggestTimes(stats.Fastest, out float g, out float s, out float b);
                            gold.floatValue = g;
                            silver.floatValue = s;
                            bronze.floatValue = b;
                        }
                    }
                }
            }

            // Records Undo and runs LevelDataSO.OnValidate (silver ≥ gold, par ≤ max echoes).
            so.ApplyModifiedProperties();
        }

        private void DrawFooter()
        {
            float totalGold = 0f;
            float totalFastest = 0f;
            for (int i = 0; i < _catalog.Count; i++)
            {
                LevelDataSO level = _catalog.Get(i);
                if (level == null)
                {
                    continue;
                }

                totalGold += level.GoldTime;
                PlaytestLevelStats stats = _summary.Get(level.LevelId);
                if (stats != null)
                {
                    totalFastest += stats.Fastest;
                }
            }

            EditorGUILayout.LabelField(
                $"All gold times: {Minutes(totalGold)}   ·   all fastest solves: {Minutes(totalFastest)}",
                EditorStyles.miniLabel);
        }

        private static void Cell(string text, float width, bool isWarning)
        {
            Color previous = GUI.contentColor;
            if (isWarning)
            {
                GUI.contentColor = WarnColour;
            }

            GUILayout.Label(text, GUILayout.Width(width));
            GUI.contentColor = previous;
        }

        private static string Seconds(float seconds)
        {
            return seconds > 0f ? seconds.ToString("0.0", CultureInfo.InvariantCulture) : "-";
        }

        private static string Minutes(float seconds)
        {
            int total = Mathf.RoundToInt(seconds);
            return $"{total / 60}:{total % 60:00}";
        }

        private void ReadLogs()
        {
            _summary = new PlaytestSummary();
            if (string.IsNullOrEmpty(_folder) || !Directory.Exists(_folder))
            {
                Repaint();
                return;
            }

            foreach (string path in Directory.GetFiles(_folder, "*.csv", SearchOption.AllDirectories))
            {
                if (!IsOnOrAfterSince(Path.GetFileName(path)))
                {
                    continue;
                }

                try
                {
                    _summary.AddFile(File.ReadAllText(path));
                }
                catch (Exception exception)
                {
                    Debug.LogWarning($"[LevelBalance] Could not read {path}: {exception.Message}");
                }
            }

            Repaint();
        }

        // Files are named playtest_yyyy-MM-dd_HH-mm-ss.csv. Other names are always read.
        private bool IsOnOrAfterSince(string fileName)
        {
            if (string.IsNullOrEmpty(_since) || !fileName.StartsWith(FilePrefix, StringComparison.Ordinal)
                || fileName.Length < FilePrefix.Length + 10)
            {
                return true;
            }

            string date = fileName.Substring(FilePrefix.Length, 10);
            return string.CompareOrdinal(date, _since.Trim()) >= 0;
        }
    }
}
