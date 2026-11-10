using System.Collections.Generic;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Finds the landmark towers of a Skyline level blueprint (task 3.4): the round brick towers of Warped City 2,
    /// kept whole as tall columns behind the play space (Wren walks through the body; only the roof is ground,
    /// one-way from below). A tower is drawn in the blueprint as a 4-wide column of one character
    /// ('O' cylinder, 'U' domed roof), from its roof row down to where it stands. Pure logic used at edit time by
    /// the level builder, so EditMode tests can check it. Rows are top first; cell y counts up from the bottom row.
    /// </summary>
    public static class LandmarkTowerPlanner
    {
        /// <summary>Every tower is this many cells wide (the tower art is 4 tiles across).</summary>
        public const int Width = 4;

        public struct Tower
        {
            /// <summary>Blueprint character of the tower ('O' or 'U').</summary>
            public char Kind;
            /// <summary>Leftmost cell x.</summary>
            public int X;
            /// <summary>Cell y of the roof row (Wren stands on top of it).</summary>
            public int TopY;
            /// <summary>Cell y of the lowest row.</summary>
            public int BottomY;
        }

        /// <summary>
        /// Returns every tower of the characters in <paramref name="kinds"/>. Runs that are not exactly
        /// <see cref="Width"/> wide, or that do not line up with the run above, are added to
        /// <paramref name="problems"/> and skipped.
        /// </summary>
        public static List<Tower> Find(string[] rows, string kinds, List<string> problems)
        {
            var towers = new List<Tower>();
            int height = rows.Length;
            for (int row = 0; row < height; row++)
            {
                string line = rows[row];
                int x = 0;
                while (x < line.Length)
                {
                    char c = line[x];
                    if (kinds.IndexOf(c) < 0)
                    {
                        x++;
                        continue;
                    }

                    int length = RunLength(line, x);
                    if (length != Width)
                    {
                        problems?.Add($"row {row}: tower '{c}' at x {x} is {length} wide, needs {Width}.");
                    }
                    else if (row > 0 && Touches(rows[row - 1], x, c))
                    {
                        // Part of the tower above: only check that it continues straight down.
                        if (!IsRun(rows[row - 1], x, c))
                        {
                            problems?.Add($"row {row}: tower '{c}' at x {x} does not line up with the row above.");
                        }
                    }
                    else
                    {
                        int bottom = row;
                        while (bottom + 1 < height && IsRun(rows[bottom + 1], x, c))
                        {
                            bottom++;
                        }

                        towers.Add(new Tower { Kind = c, X = x, TopY = height - 1 - row, BottomY = height - 1 - bottom });
                    }

                    x += length;
                }
            }

            return towers;
        }

        private static int RunLength(string line, int x)
        {
            int end = x;
            while (end < line.Length && line[end] == line[x])
            {
                end++;
            }

            return end - x;
        }

        private static bool Touches(string line, int x, char c)
        {
            for (int i = x; i < x + Width && i < line.Length; i++)
            {
                if (line[i] == c)
                {
                    return true;
                }
            }

            return false;
        }

        // Exactly the 4 cells x..x+3 are c (not wider).
        private static bool IsRun(string line, int x, char c)
        {
            if (x + Width > line.Length || (x > 0 && line[x - 1] == c) || (x + Width < line.Length && line[x + Width] == c))
            {
                return false;
            }

            for (int i = x; i < x + Width; i++)
            {
                if (line[i] != c)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
