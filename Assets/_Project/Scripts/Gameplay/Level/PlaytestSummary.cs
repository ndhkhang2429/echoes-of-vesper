using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace EchoGame.Gameplay.Level
{
    /// <summary>What the playtest logs say about one level (task 4.5). Filled by PlaytestSummary.</summary>
    public class PlaytestLevelStats
    {
        public readonly string LevelId;
        /// <summary>Solve time of every completion, in seconds (the star clock: every run since entering, R included).</summary>
        public readonly List<float> ClearTimes = new List<float>();
        /// <summary>
        /// Clean time of every completion: only the runs since the last R, so the tries before a restart are left out.
        /// This is how long the solution itself takes; gold is set from the fastest one.
        /// </summary>
        public readonly List<float> CleanTimes = new List<float>();
        /// <summary>Solve time of the first completion in each log file. One file = one sitting of one player.</summary>
        public readonly List<float> FirstClearTimes = new List<float>();
        public int Visits;
        public int Deaths;
        public int TimeUps;
        public int Restarts;
        public int Deletes;
        /// <summary>Log files where the level was entered but never completed (the player gave up or ran out of time).</summary>
        public int GaveUp;
        /// <summary>Longest single run seen, in seconds. Close to Max Run Duration = the time limit is tight.</summary>
        public float LongestRun;

        public PlaytestLevelStats(string levelId)
        {
            LevelId = levelId;
        }

        public int Clears => ClearTimes.Count;

        /// <summary>Fastest clean solve seen (see CleanTimes), or 0 when the level was never completed.</summary>
        public float Fastest
        {
            get
            {
                float best = 0f;
                for (int i = 0; i < CleanTimes.Count; i++)
                {
                    if (CleanTimes[i] > 0f && (best <= 0f || CleanTimes[i] < best))
                    {
                        best = CleanTimes[i];
                    }
                }

                return best;
            }
        }

        /// <summary>Median solve time of first completions (how long a new player needs), or 0 when none.</summary>
        public float MedianFirstClear => PlaytestSummary.Median(FirstClearTimes);
    }

    /// <summary>
    /// Reads PlaytestLog CSV files and adds them up per level (task 4.5), for the Level Balance window.
    /// Columns are found by name in the header, so files written before task 4.5 (no solve_s column) still
    /// work: their solve time is the sum of every run since the level was entered, which is what the star
    /// clock counts. Editor-only use: allocates freely.
    /// </summary>
    public class PlaytestSummary
    {
        private readonly Dictionary<string, PlaytestLevelStats> _levels = new Dictionary<string, PlaytestLevelStats>();

        public int FileCount { get; private set; }

        public IEnumerable<PlaytestLevelStats> Levels => _levels.Values;

        /// <summary>Stats of a level, or null when no log mentions it.</summary>
        public PlaytestLevelStats Get(string levelId)
        {
            if (string.IsNullOrEmpty(levelId))
            {
                return null;
            }

            _levels.TryGetValue(levelId, out PlaytestLevelStats stats);
            return stats;
        }

        /// <summary>Adds one log file (its whole text). A file without the needed columns is skipped.</summary>
        public void AddFile(string csvText)
        {
            if (string.IsNullOrEmpty(csvText))
            {
                return;
            }

            string[] lines = csvText.Split('\n');
            int levelCol = -1, eventCol = -1, reasonCol = -1, runCol = -1, solveCol = -1;
            bool hasHeader = false;

            var attemptSeconds = new Dictionary<string, float>();
            var cleanSeconds = new Dictionary<string, float>();
            var entered = new HashSet<string>();
            var cleared = new HashSet<string>();

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].TrimEnd('\r');
                if (line.Length == 0)
                {
                    continue;
                }

                List<string> cells = SplitLine(line);
                if (!hasHeader)
                {
                    levelCol = cells.IndexOf("level");
                    eventCol = cells.IndexOf("event");
                    reasonCol = cells.IndexOf("reason");
                    runCol = cells.IndexOf("run_s");
                    solveCol = cells.IndexOf("solve_s");
                    if (levelCol < 0 || eventCol < 0 || reasonCol < 0 || runCol < 0)
                    {
                        return;
                    }

                    hasHeader = true;
                    FileCount++;
                    continue;
                }

                string levelId = Cell(cells, levelCol);
                if (levelId.Length == 0)
                {
                    continue;
                }

                PlaytestLevelStats stats = GetOrAdd(levelId);
                string kind = Cell(cells, eventCol);
                if (kind == "enter")
                {
                    stats.Visits++;
                    entered.Add(levelId);
                    attemptSeconds[levelId] = 0f;
                    cleanSeconds[levelId] = 0f;
                    continue;
                }

                if (kind != "run_end")
                {
                    continue;
                }

                float runSeconds = ParseFloat(Cell(cells, runCol));
                attemptSeconds.TryGetValue(levelId, out float sum);
                sum += runSeconds;
                attemptSeconds[levelId] = sum;
                cleanSeconds.TryGetValue(levelId, out float clean);
                clean += runSeconds;
                cleanSeconds[levelId] = clean;
                if (runSeconds > stats.LongestRun)
                {
                    stats.LongestRun = runSeconds;
                }

                switch (Cell(cells, reasonCol))
                {
                    case "died":
                        stats.Deaths++;
                        break;
                    case "time_up":
                        stats.TimeUps++;
                        break;
                    case "R":
                        stats.Restarts++;
                        cleanSeconds[levelId] = 0f;
                        break;
                    case "Q":
                        stats.Deletes++;
                        break;
                    case "complete":
                        float solve = solveCol >= 0 ? ParseFloat(Cell(cells, solveCol)) : 0f;
                        if (solve <= 0f)
                        {
                            solve = sum;
                        }

                        stats.ClearTimes.Add(solve);
                        // No run lengths before it (a hand-made file): the clean time is the solve time.
                        stats.CleanTimes.Add(clean > 0f && clean <= solve ? clean : solve);
                        if (cleared.Add(levelId))
                        {
                            stats.FirstClearTimes.Add(solve);
                        }

                        // Replay from the results screen starts the clock again.
                        attemptSeconds[levelId] = 0f;
                        cleanSeconds[levelId] = 0f;
                        break;
                }
            }

            foreach (string levelId in entered)
            {
                if (!cleared.Contains(levelId))
                {
                    _levels[levelId].GaveUp++;
                }
            }
        }

        /// <summary>Middle value (mean of the two middle ones for an even count), 0 for an empty list.</summary>
        public static float Median(List<float> values)
        {
            if (values == null || values.Count == 0)
            {
                return 0f;
            }

            var sorted = new List<float>(values);
            sorted.Sort();
            int mid = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) * 0.5f;
        }

        /// <summary>Splits one CSV line, honouring quoted fields written by PlaytestCsv.Escape.</summary>
        public static List<string> SplitLine(string line)
        {
            var cells = new List<string>();
            var cell = new StringBuilder();
            bool isQuoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (isQuoted)
                {
                    if (c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else if (c == '"')
                    {
                        isQuoted = false;
                    }
                    else
                    {
                        cell.Append(c);
                    }
                }
                else if (c == '"')
                {
                    isQuoted = true;
                }
                else if (c == ',')
                {
                    cells.Add(cell.ToString());
                    cell.Length = 0;
                }
                else
                {
                    cell.Append(c);
                }
            }

            cells.Add(cell.ToString());
            return cells;
        }

        private PlaytestLevelStats GetOrAdd(string levelId)
        {
            if (!_levels.TryGetValue(levelId, out PlaytestLevelStats stats))
            {
                stats = new PlaytestLevelStats(levelId);
                _levels.Add(levelId, stats);
            }

            return stats;
        }

        private static string Cell(List<string> cells, int index)
        {
            return index >= 0 && index < cells.Count ? cells[index] : string.Empty;
        }

        private static float ParseFloat(string text)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : 0f;
        }
    }
}
