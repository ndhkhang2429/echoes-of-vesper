namespace EchoGame.Gameplay.Environment
{
    /// <summary>
    /// Picks which sprite of a layered ground sheet a cell shows (task 3.4, Skyline ground).
    /// A rooftop slab is drawn in layers from the top down: roof surface, facade with pipes, steel girder,
    /// then stone. A cell's layer comes from how many ground cells are stacked above it and whether ground
    /// continues below; its pattern column is world x mod 4, so the roof joints and doors line up
    /// seamlessly however the level is painted. Open sides get a dark outline.
    /// Pure logic with no Unity objects, so EditMode tests can check every case.
    /// <para>
    /// Sheet layout (one sprite per index): <c>index = kind * 16 + column * 4 + edge</c>, where
    /// edge 0 = both sides covered, 1 = open on the left, 2 = open on the right, 3 = open on both sides.
    /// </para>
    /// </summary>
    public static class LayeredGroundRules
    {
        public const int PatternColumns = 4;
        public const int EdgeVariants = 4;
        public const int KindCount = 12;
        public const int SpritesPerKind = PatternColumns * EdgeVariants;
        public const int SpriteCount = KindCount * SpritesPerKind;

        /// <summary>The layers, in sheet row order. The digit is the stone course (world y odd = 1).</summary>
        public enum Kind
        {
            /// <summary>Roof surface, ground continues below.</summary>
            Top,
            /// <summary>Roof surface of a slab one tile thick.</summary>
            Thin,
            /// <summary>Second row: facade and girder, ground continues below.</summary>
            Upper,
            /// <summary>Second row with nothing below: facade and the girder's bottom edge.</summary>
            Under,
            /// <summary>Third row: stone under the girder's bottom edge.</summary>
            Band0,
            Band1,
            /// <summary>Third row with nothing below.</summary>
            BandBottom0,
            BandBottom1,
            /// <summary>Fourth row and deeper: plain stone.</summary>
            Fill0,
            Fill1,
            /// <summary>Plain stone with nothing below.</summary>
            FillBottom0,
            FillBottom1,
        }

        /// <summary>Sprite names in the sheet, same order as <see cref="Kind"/>: spr_skyline_ground_{kind}_{column}_{edge}.</summary>
        public static readonly string[] KindNames =
        {
            "top", "thin", "upper", "under", "band0", "band1", "bandb0", "bandb1", "fill0", "fill1", "fillb0", "fillb1",
        };

        public static readonly string[] EdgeNames = { "n", "l", "r", "lr" };

        /// <param name="depth">Ground cells stacked directly above this one (only 0 to 3 matter).</param>
        /// <param name="below">Ground directly below.</param>
        /// <param name="y">World cell y, picks the stone course.</param>
        public static Kind KindOf(int depth, bool below, int y)
        {
            int course = Mod(y, 2);
            switch (depth)
            {
                case 0:
                    return below ? Kind.Top : Kind.Thin;
                case 1:
                    return below ? Kind.Upper : Kind.Under;
                case 2:
                    return (Kind)((int)(below ? Kind.Band0 : Kind.BandBottom0) + course);
                default:
                    return (Kind)((int)(below ? Kind.Fill0 : Kind.FillBottom0) + course);
            }
        }

        /// <summary>0 = both sides covered, 1 = open left, 2 = open right, 3 = open both sides.</summary>
        public static int EdgeOf(bool left, bool right)
        {
            return (left ? 0 : 1) + (right ? 0 : 2);
        }

        public static int Index(Kind kind, int x, int edge)
        {
            return (int)kind * SpritesPerKind + Mod(x, PatternColumns) * EdgeVariants + edge;
        }

        /// <summary>Sprite index for the cell at (x, y) from its neighbours.</summary>
        public static int SpriteIndex(int x, int y, int depth, bool below, bool left, bool right)
        {
            return Index(KindOf(depth, below, y), x, EdgeOf(left, right));
        }

        public static string SpriteName(string prefix, int index)
        {
            int kind = index / SpritesPerKind;
            int column = index % SpritesPerKind / EdgeVariants;
            int edge = index % EdgeVariants;
            return prefix + KindNames[kind] + "_" + column + "_" + EdgeNames[edge];
        }

        private static int Mod(int value, int divisor)
        {
            int result = value % divisor;
            return result < 0 ? result + divisor : result;
        }
    }
}
