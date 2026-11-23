using UnityEngine;

namespace EchoGame.UI.Menu
{
    /// <summary>Pure helpers for the menus, kept apart for EditMode tests.</summary>
    public static class MenuMath
    {
        /// <summary>Volume sliders have this many steps (0 = silent, 10 = full).</summary>
        public const int VolumeSteps = 10;

        /// <summary>Nearest slider step for a volume from 0 to 1.</summary>
        public static int VolumeToStep(float volume)
        {
            return Mathf.Clamp(Mathf.RoundToInt(volume * VolumeSteps), 0, VolumeSteps);
        }

        public static float StepToVolume(int step)
        {
            return Mathf.Clamp(step, 0, VolumeSteps) / (float)VolumeSteps;
        }

        /// <summary>"0%" … "100%".</summary>
        public static string FormatPercent(int step)
        {
            return (Mathf.Clamp(step, 0, VolumeSteps) * (100 / VolumeSteps)) + "%";
        }

        /// <summary>"ON" or "OFF", for the settings toggles.</summary>
        public static string FormatOnOff(bool isOn)
        {
            return isOn ? "ON" : "OFF";
        }

        /// <summary>"BEST 1 ECHO  PAR 1", "BEST 0 ECHOES  PAR 0", or "PAR 2" when never completed.</summary>
        public static string FormatRecord(bool isCompleted, int bestEchoes, int par)
        {
            string parText = "PAR " + par;
            if (!isCompleted)
            {
                return parText;
            }

            string word = bestEchoes == 1 ? " ECHO" : " ECHOES";
            return "BEST " + bestEchoes + word + "  " + parText;
        }

        /// <summary>
        /// First row a scrolling list shows so that <paramref name="selected"/> is visible (task 3.7): moves the
        /// window as little as possible, never past the last row. <paramref name="current"/> is the first row shown now.
        /// </summary>
        public static int FirstVisibleRow(int selected, int current, int visibleRows, int rowCount)
        {
            int lastFirst = Mathf.Max(0, rowCount - Mathf.Max(1, visibleRows));
            int first = Mathf.Clamp(current, 0, lastFirst);
            if (selected < first)
            {
                first = selected;
            }
            else if (selected >= first + visibleRows)
            {
                first = selected - visibleRows + 1;
            }

            return Mathf.Clamp(first, 0, lastFirst);
        }
    }
}
