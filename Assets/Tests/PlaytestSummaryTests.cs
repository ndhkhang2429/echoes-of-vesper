using EchoGame.Gameplay.Level;
using NUnit.Framework;

namespace EchoGame.Tests
{
    public class PlaytestSummaryTests
    {
        private const string Header = "time,level,event,reason,run,level_s,run_s,x,y,echoes,detail,solve_s,stars\n";
        private const string OldHeader = "time,level,event,reason,run,level_s,run_s,x,y,echoes,detail\n";

        [Test]
        public void AddFile_UsesSolveColumn_AndCountsReasons()
        {
            var summary = new PlaytestSummary();
            summary.AddFile(Header
                + "10:00:00,1-02,enter,,0,0.0,0.00,0,0,0,,,\n"
                + "10:00:05,1-02,run_end,died,1,5.0,4.00,0,0,0,,,\n"
                + "10:00:20,1-02,run_end,F,2,20.0,12.00,0,0,1,,,\n"
                + "10:00:30,1-02,run_end,time_up,3,30.0,60.00,0,0,1,,,\n"
                + "10:00:40,1-02,run_end,complete,4,40.0,9.00,0,0,1,,85.00,1\n");

            PlaytestLevelStats stats = summary.Get("1-02");
            Assert.AreEqual(1, summary.FileCount);
            Assert.AreEqual(1, stats.Visits);
            Assert.AreEqual(1, stats.Deaths);
            Assert.AreEqual(1, stats.TimeUps);
            Assert.AreEqual(85f, stats.Fastest, 0.001f);
            Assert.AreEqual(60f, stats.LongestRun, 0.001f);
            Assert.AreEqual(0, stats.GaveUp);
        }

        [Test]
        public void AddFile_OldFileWithoutSolveColumn_SumsRunsSinceEnter()
        {
            var summary = new PlaytestSummary();
            summary.AddFile(OldHeader
                + "10:00:00,2-01,enter,,0,0.0,0.00,0,0,0,\n"
                + "10:00:10,2-01,run_end,R,1,10.0,10.00,0,0,0,\n"
                + "10:00:20,2-01,run_end,F,1,20.0,6.50,0,0,0,\n"
                + "10:00:30,2-01,run_end,complete,2,30.0,3.50,0,0,1,\n");

            PlaytestLevelStats stats = summary.Get("2-01");
            Assert.AreEqual(20f, stats.ClearTimes[0], 0.001f);
            // Fastest leaves out the run thrown away by R: 6.5 + 3.5.
            Assert.AreEqual(10f, stats.Fastest, 0.001f);
            Assert.AreEqual(1, stats.Restarts);
        }

        [Test]
        public void AddFile_ReplayStartsNewAttempt_FirstClearOnlyOncePerFile()
        {
            var summary = new PlaytestSummary();
            summary.AddFile(OldHeader
                + "10:00:00,1-03,enter,,0,0.0,0.00,0,0,0,\n"
                + "10:00:30,1-03,run_end,complete,1,30.0,30.00,0,0,0,\n"
                + "10:00:40,1-03,run_end,R,0,40.0,0.00,0,0,0,\n"
                + "10:01:00,1-03,run_end,complete,1,60.0,18.00,0,0,0,\n");

            PlaytestLevelStats stats = summary.Get("1-03");
            Assert.AreEqual(2, stats.Clears);
            Assert.AreEqual(18f, stats.Fastest, 0.001f);
            Assert.AreEqual(1, stats.FirstClearTimes.Count);
            Assert.AreEqual(30f, stats.MedianFirstClear, 0.001f);
        }

        [Test]
        public void AddFile_EnteredButNeverCleared_CountsGaveUp()
        {
            var summary = new PlaytestSummary();
            summary.AddFile(Header
                + "10:00:00,3-06,enter,,0,0.0,0.00,0,0,0,,,\n"
                + "10:01:00,3-06,run_end,died,1,60.0,50.00,0,0,0,,,\n"
                + "10:01:10,3-06,exit,,1,70.0,0.00,0,0,0,,,\n");

            Assert.AreEqual(1, summary.Get("3-06").GaveUp);
            Assert.AreEqual(0f, summary.Get("3-06").Fastest);
            Assert.IsNull(summary.Get("1-01"));
        }

        [Test]
        public void AddFile_WithoutHeader_IsSkipped()
        {
            var summary = new PlaytestSummary();
            summary.AddFile("not,a,log\n1,2,3\n");

            Assert.AreEqual(0, summary.FileCount);
        }

        [Test]
        public void MedianFirstClear_IsAcrossFiles()
        {
            var summary = new PlaytestSummary();
            summary.AddFile(Header + "10:00:00,1-04,run_end,complete,1,0,0,0,0,0,,40.00,2\n");
            summary.AddFile(Header + "10:00:00,1-04,run_end,complete,1,0,0,0,0,0,,100.00,1\n");
            summary.AddFile(Header + "10:00:00,1-04,run_end,complete,1,0,0,0,0,0,,70.00,1\n");
            summary.AddFile(Header + "10:00:00,1-04,run_end,complete,1,0,0,0,0,0,,60.00,2\n");

            Assert.AreEqual(65f, summary.Get("1-04").MedianFirstClear, 0.001f);
            Assert.AreEqual(4, summary.FileCount);
        }

        [Test]
        public void SplitLine_HonoursQuotes()
        {
            var cells = PlaytestSummary.SplitLine("a,\"b,c\",\"say \"\"hi\"\"\",");

            Assert.AreEqual(4, cells.Count);
            Assert.AreEqual("b,c", cells[1]);
            Assert.AreEqual("say \"hi\"", cells[2]);
            Assert.AreEqual(string.Empty, cells[3]);
        }
    }
}
