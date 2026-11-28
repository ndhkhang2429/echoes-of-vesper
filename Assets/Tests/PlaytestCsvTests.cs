using System.Globalization;
using System.Text;
using System.Threading;
using EchoGame.Gameplay.Level;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class PlaytestCsvTests
    {
        [Test]
        public void AppendRow_RunEnd_WritesAllColumnsInOrder()
        {
            var builder = new StringBuilder();
            var e = new PlaytestEvent
            {
                Kind = PlaytestEventKind.RunEnd,
                Reason = RunEndReason.PlayerDied,
                LevelSeconds = 12.34f,
                Run = 3,
                RunSeconds = 4.5f,
                X = 21f,
                Y = -1.5f,
                Echoes = 1,
            };

            PlaytestCsv.AppendRow(builder, "15:02:07", "1-3", e);

            Assert.AreEqual("15:02:07,1-3,run_end,died,3,12.3,4.50,21.0,-1.5,1,,,\n", builder.ToString());
        }

        [Test]
        public void AppendRow_OtherKinds_LeaveReasonEmpty()
        {
            var builder = new StringBuilder();
            var e = new PlaytestEvent { Kind = PlaytestEventKind.FragmentCollected, Reason = RunEndReason.PlayerDied, Detail = "FRG_03" };

            PlaytestCsv.AppendRow(builder, "10:00:00", "1-3", e);

            StringAssert.StartsWith("10:00:00,1-3,fragment,,", builder.ToString());
            StringAssert.EndsWith(",FRG_03,,\n", builder.ToString());
        }

        [Test]
        public void AppendRow_UsesDotDecimals_OnCommaCulture()
        {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
                var builder = new StringBuilder();
                var e = new PlaytestEvent { Kind = PlaytestEventKind.RunEnd, Reason = RunEndReason.EndRunPressed, RunSeconds = 1.5f };

                PlaytestCsv.AppendRow(builder, "10:00:00", "1-2", e);

                StringAssert.Contains(",1.50,", builder.ToString());
                Assert.AreEqual(13, builder.ToString().TrimEnd('\n').Split(',').Length);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [Test]
        public void AppendRow_Complete_WritesSolveTimeAndStars()
        {
            var builder = new StringBuilder();
            var e = new PlaytestEvent
            {
                Kind = PlaytestEventKind.RunEnd,
                Reason = RunEndReason.LevelCompleted,
                Run = 2,
                RunSeconds = 8f,
                SolveSeconds = 21.5f,
                Stars = 3,
            };

            PlaytestCsv.AppendRow(builder, "10:00:00", "1-2", e);

            StringAssert.EndsWith(",21.50,3\n", builder.ToString());
            Assert.AreEqual(PlaytestCsv.Header.Split(',').Length, builder.ToString().TrimEnd('\n').Split(',').Length);
        }

        [Test]
        public void Escape_QuotesOnlyWhenNeeded()
        {
            Assert.AreEqual("FRG_01", PlaytestCsv.Escape("FRG_01"));
            Assert.AreEqual("\"a,b\"", PlaytestCsv.Escape("a,b"));
            Assert.AreEqual("\"say \"\"hi\"\"\"", PlaytestCsv.Escape("say \"hi\""));
            Assert.AreEqual(string.Empty, PlaytestCsv.Escape(null));
        }

        [Test]
        public void ReasonName_CoversEveryReason()
        {
            Assert.AreEqual("F", PlaytestCsv.ReasonName(RunEndReason.EndRunPressed));
            Assert.AreEqual("Q", PlaytestCsv.ReasonName(RunEndReason.DeleteEchoPressed));
            Assert.AreEqual("R", PlaytestCsv.ReasonName(RunEndReason.RestartPressed));
            Assert.AreEqual("time_up", PlaytestCsv.ReasonName(RunEndReason.TimeUp));
            Assert.AreEqual("complete", PlaytestCsv.ReasonName(RunEndReason.LevelCompleted));
        }
    }
}
