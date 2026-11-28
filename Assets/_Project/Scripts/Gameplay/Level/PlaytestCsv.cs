using System.Globalization;
using System.Text;

namespace EchoGame.Gameplay.Level
{
    /// <summary>What happened in a PlaytestLog row.</summary>
    public enum PlaytestEventKind
    {
        LevelEnter,
        RunEnd,
        DialogueOpened,
        FragmentCollected,
        LevelExit
    }

    /// <summary>One row of the playtest log. A plain struct so logging during a tick allocates nothing.</summary>
    public struct PlaytestEvent
    {
        public PlaytestEventKind Kind;
        /// <summary>Only meaningful for RunEnd.</summary>
        public RunEndReason Reason;
        /// <summary>Real seconds since the level was entered (pauses and dialogue included).</summary>
        public float LevelSeconds;
        public int Run;
        /// <summary>Length of the run that just ended, in seconds of game time. 0 for other kinds.</summary>
        public float RunSeconds;
        public float X;
        public float Y;
        public int Echoes;
        /// <summary>Fragment id for FragmentCollected, otherwise null.</summary>
        public string Detail;
        /// <summary>Only for the completing run (task 4.5): LevelManager.SolveTime, every run added up, pauses left out.</summary>
        public float SolveSeconds;
        /// <summary>Only for the completing run (task 4.5): stars earned, 0–3.</summary>
        public int Stars;
    }

    /// <summary>
    /// Turns playtest events into CSV text. Always uses the invariant culture, so decimals are written
    /// with a dot on every PC (a Vietnamese Windows would write "1,5" and break the columns).
    /// </summary>
    public static class PlaytestCsv
    {
        /// <remarks>solve_s and stars (task 4.5) are filled only on the complete row. Older files stop at detail;
        /// PlaytestSummary reads columns by name, so it understands both.</remarks>
        public const string Header = "time,level,event,reason,run,level_s,run_s,x,y,echoes,detail,solve_s,stars";

        public static void AppendRow(StringBuilder builder, string wallClock, string levelId, in PlaytestEvent e)
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            builder.Append(wallClock).Append(',')
                .Append(Escape(levelId)).Append(',')
                .Append(KindName(e.Kind)).Append(',')
                .Append(e.Kind == PlaytestEventKind.RunEnd ? ReasonName(e.Reason) : string.Empty).Append(',')
                .Append(e.Run.ToString(inv)).Append(',')
                .Append(e.LevelSeconds.ToString("0.0", inv)).Append(',')
                .Append(e.RunSeconds.ToString("0.00", inv)).Append(',')
                .Append(e.X.ToString("0.0", inv)).Append(',')
                .Append(e.Y.ToString("0.0", inv)).Append(',')
                .Append(e.Echoes.ToString(inv)).Append(',')
                .Append(Escape(e.Detail)).Append(',');

            bool isComplete = e.Kind == PlaytestEventKind.RunEnd && e.Reason == RunEndReason.LevelCompleted;
            if (isComplete)
            {
                builder.Append(e.SolveSeconds.ToString("0.00", inv)).Append(',').Append(e.Stars.ToString(inv));
            }
            else
            {
                builder.Append(',');
            }

            builder.Append('\n');
        }

        public static string KindName(PlaytestEventKind kind)
        {
            switch (kind)
            {
                case PlaytestEventKind.LevelEnter: return "enter";
                case PlaytestEventKind.RunEnd: return "run_end";
                case PlaytestEventKind.DialogueOpened: return "dialogue";
                case PlaytestEventKind.FragmentCollected: return "fragment";
                default: return "exit";
            }
        }

        /// <summary>Short names that read well in a spreadsheet: died, F, time_up, Q, R, complete, debug.</summary>
        public static string ReasonName(RunEndReason reason)
        {
            switch (reason)
            {
                case RunEndReason.PlayerDied: return "died";
                case RunEndReason.EndRunPressed: return "F";
                case RunEndReason.TimeUp: return "time_up";
                case RunEndReason.DeleteEchoPressed: return "Q";
                case RunEndReason.RestartPressed: return "R";
                case RunEndReason.LevelCompleted: return "complete";
                default: return "debug";
            }
        }

        // Quotes a field only when it holds a comma, quote or line break.
        public static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0)
            {
                return value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
