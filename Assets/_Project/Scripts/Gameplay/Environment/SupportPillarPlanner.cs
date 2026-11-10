using System;
using System.Collections.Generic;

namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Plans where the Skyline level builder hangs steel support pillars (task 3.4): under every rooftop slab
    /// that floats over empty space, a pillar runs down to the next solid ground, with A-frame braces at its
    /// foot when there is room. Pure logic over a cell grid, used at edit time only (the pillars are Decor
    /// tiles without colliders), so EditMode tests can check it.
    /// Cell y counts up from the bottom row.
    /// </summary>
    public static class SupportPillarPlanner
    {
        /// <summary>Slabs shorter than this get no pillar.</summary>
        public const int MinSlabWidth = 3;
        /// <summary>Slabs up to this wide get one pillar in the middle; wider ones get one near each end.</summary>
        public const int SinglePillarMaxWidth = 5;
        /// <summary>Slabs at least this wide also get one in the middle.</summary>
        public const int CentrePillarMinWidth = 12;
        /// <summary>A drop deeper than this gets no pillar (it would look like a wall).</summary>
        public const int MaxDrop = 12;
        /// <summary>Braces need at least this many empty cells under the slab.</summary>
        public const int BraceMinDrop = 3;

        public enum Cell
        {
            Empty,
            /// <summary>Rooftop slab ground (pillars hang under it and may stand on it).</summary>
            Slab,
            /// <summary>Any other ground (pillars stand on it).</summary>
            Solid,
            /// <summary>Not ground but not free either (start, exit, plate, door...): a pillar never crosses it.</summary>
            Blocked,
        }

        public enum Piece
        {
            PillarTop,
            PillarMid,
            PillarBottom,
            BraceLeftBottomLeft,
            BraceLeftBottomRight,
            BraceLeftTopLeft,
            BraceLeftTopRight,
            BraceRightBottomLeft,
            BraceRightBottomRight,
            BraceRightTopLeft,
            BraceRightTopRight,
        }

        public struct Placement
        {
            public int X;
            public int Y;
            public Piece Piece;

            public Placement(int x, int y, Piece piece)
            {
                X = x;
                Y = y;
                Piece = piece;
            }
        }

        /// <param name="cellAt">Cell at (x, y); outside the level must return <see cref="Cell.Empty"/>.</param>
        public static List<Placement> Plan(int width, int height, Func<int, int, Cell> cellAt)
        {
            var result = new List<Placement>();
            var used = new HashSet<long>();
            var pillars = new List<int>();
            for (int y = 0; y < height; y++)
            {
                int x = 0;
                while (x < width)
                {
                    if (!IsOverhang(cellAt, x, y))
                    {
                        x++;
                        continue;
                    }

                    int start = x;
                    while (x < width && IsOverhang(cellAt, x, y))
                    {
                        x++;
                    }

                    PillarColumns(start, x - 1, pillars);
                    foreach (int column in pillars)
                    {
                        AddPillar(cellAt, column, y, result, used);
                    }
                }
            }

            return result;
        }

        private static bool IsOverhang(Func<int, int, Cell> cellAt, int x, int y)
        {
            return cellAt(x, y) == Cell.Slab && cellAt(x, y - 1) == Cell.Empty;
        }

        private static void PillarColumns(int start, int end, List<int> columns)
        {
            columns.Clear();
            int width = end - start + 1;
            if (width < MinSlabWidth)
            {
                return;
            }

            if (width <= SinglePillarMaxWidth)
            {
                columns.Add(start + width / 2);
                return;
            }

            columns.Add(start + 1);
            if (width >= CentrePillarMinWidth)
            {
                columns.Add(start + width / 2);
            }

            columns.Add(end - 1);
        }

        private static void AddPillar(Func<int, int, Cell> cellAt, int x, int slabY, List<Placement> result, HashSet<long> used)
        {
            int drop = 0;
            int y = slabY - 1;
            while (y >= 0 && cellAt(x, y) == Cell.Empty)
            {
                drop++;
                y--;
            }

            Cell foot = y >= 0 ? cellAt(x, y) : Cell.Empty;
            if (drop == 0 || drop > MaxDrop || (foot != Cell.Slab && foot != Cell.Solid))
            {
                return;
            }

            for (int i = 0; i < drop; i++)
            {
                int cellY = slabY - 1 - i;
                Piece piece = i == 0 ? Piece.PillarTop : (i == drop - 1 ? Piece.PillarBottom : Piece.PillarMid);
                Add(result, used, x, cellY, piece);
            }

            if (drop < BraceMinDrop)
            {
                return;
            }

            int floorY = slabY - drop;
            TryBrace(cellAt, result, used, x - 2, floorY, Piece.BraceLeftBottomLeft);
            TryBrace(cellAt, result, used, x + 1, floorY, Piece.BraceRightBottomLeft);
        }

        // A brace is a 2 x 2 block whose bottom-left cell is (x, y); its four pieces follow firstPiece in enum order
        // (bottom-left, bottom-right, top-left, top-right).
        private static void TryBrace(Func<int, int, Cell> cellAt, List<Placement> result, HashSet<long> used,
            int x, int y, Piece firstPiece)
        {
            for (int dy = 0; dy < 2; dy++)
            {
                for (int dx = 0; dx < 2; dx++)
                {
                    if (cellAt(x + dx, y + dy) != Cell.Empty || used.Contains(Key(x + dx, y + dy)))
                    {
                        return;
                    }
                }
            }

            Add(result, used, x, y, firstPiece);
            Add(result, used, x + 1, y, firstPiece + 1);
            Add(result, used, x, y + 1, firstPiece + 2);
            Add(result, used, x + 1, y + 1, firstPiece + 3);
        }

        private static void Add(List<Placement> result, HashSet<long> used, int x, int y, Piece piece)
        {
            if (used.Add(Key(x, y)))
            {
                result.Add(new Placement(x, y, piece));
            }
        }

        private static long Key(int x, int y)
        {
            return ((long)x << 32) | (uint)y;
        }
    }
}
