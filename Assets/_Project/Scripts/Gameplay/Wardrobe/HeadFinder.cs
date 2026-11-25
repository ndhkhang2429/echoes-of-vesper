using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Wardrobe
{
    /// <summary>A cell of the head template: where it is (from the template's bottom-left) and its colour.</summary>
    public struct HeadCell
    {
        public Vector2Int Cell;
        public Color32 Colour;

        public HeadCell(Vector2Int cell, Color32 colour)
        {
            Cell = cell;
            Colour = colour;
        }
    }

    /// <summary>Where the head is in one frame: the template's bottom-left corner, its turn, and how well it matched.</summary>
    public struct HeadPose
    {
        /// <summary>Corner of the template in the frame, in pixels from the frame's bottom-left (Unity y up).</summary>
        public Vector2Int Origin;
        /// <summary>Quarter turns counter-clockwise (0..3). 2 = upside down, as in the flip of the jump.</summary>
        public int QuarterTurns;
        /// <summary>Template cells whose colour matched.</summary>
        public int Score;
    }

    /// <summary>
    /// Finds the character's head in an animation frame (task 4.4d), so accessories can follow it. Used by the editor
    /// tool only (EchoGame → Wardrobe → Build Accessories), once per frame, never while playing.
    /// How: the head of one upright frame (hair and visor colours only) is cut out as a template, then tried at every
    /// position of the frame, in the 4 quarter turns; the position and turn where most colours match wins. Pixel art
    /// turns by exactly 90° without losing pixels, so a turned head still matches cell for cell.
    /// Cells turn around the template's corner (not their centre), the same way a Transform turns a sprite whose
    /// pivot is that corner, so the result can be used as a Socket position and rotation as it is.
    /// Kept apart from the editor so EditMode tests can call it.
    /// </summary>
    public static class HeadFinder
    {
        /// <summary>
        /// Where cell <paramref name="cell"/> lands after <paramref name="quarterTurns"/> quarter turns counter-clockwise
        /// around the corner (0, 0).
        /// </summary>
        public static Vector2Int Rotate(Vector2Int cell, int quarterTurns)
        {
            switch (((quarterTurns % 4) + 4) % 4)
            {
                case 1:
                    return new Vector2Int(-cell.y - 1, cell.x);
                case 2:
                    return new Vector2Int(-cell.x - 1, -cell.y - 1);
                case 3:
                    return new Vector2Int(cell.y, -cell.x - 1);
                default:
                    return cell;
            }
        }

        /// <summary>
        /// Cuts the template out of a frame: the pixels inside <paramref name="box"/> whose colour is one of
        /// <paramref name="colours"/> (alpha ignored). Cells are counted from the box's bottom-left.
        /// </summary>
        public static HeadCell[] Cut(Color32[] pixels, int width, int height, RectInt box, Color32[] colours)
        {
            var cells = new List<HeadCell>();
            for (int y = box.yMin; y < box.yMax; y++)
            {
                for (int x = box.xMin; x < box.xMax; x++)
                {
                    if (x < 0 || y < 0 || x >= width || y >= height)
                    {
                        continue;
                    }

                    Color32 pixel = pixels[y * width + x];
                    if (pixel.a >= 128 && IndexOf(colours, pixel) >= 0)
                    {
                        cells.Add(new HeadCell(new Vector2Int(x - box.xMin, y - box.yMin), pixel));
                    }
                }
            }

            return cells.ToArray();
        }

        /// <summary>
        /// The best place for <paramref name="template"/> in the frame. <paramref name="margin"/> lets the template
        /// stick out of the frame a little (a head at the edge). Ties keep the first found: upright, lowest position.
        /// </summary>
        public static HeadPose Find(Color32[] pixels, int width, int height, HeadCell[] template, int margin = 4)
        {
            var best = new HeadPose { Score = -1 };
            var turned = new Vector2Int[template.Length];
            for (int turn = 0; turn < 4; turn++)
            {
                for (int i = 0; i < template.Length; i++)
                {
                    turned[i] = Rotate(template[i].Cell, turn);
                }

                for (int originY = -margin; originY < height + margin; originY++)
                {
                    for (int originX = -margin; originX < width + margin; originX++)
                    {
                        int score = 0;
                        for (int i = 0; i < template.Length; i++)
                        {
                            int x = originX + turned[i].x;
                            int y = originY + turned[i].y;
                            if (x < 0 || y < 0 || x >= width || y >= height)
                            {
                                continue;
                            }

                            Color32 pixel = pixels[y * width + x];
                            Color32 colour = template[i].Colour;
                            if (pixel.a >= 128 && pixel.r == colour.r && pixel.g == colour.g && pixel.b == colour.b)
                            {
                                score++;
                            }
                        }

                        if (score > best.Score)
                        {
                            best = new HeadPose { Origin = new Vector2Int(originX, originY), QuarterTurns = turn, Score = score };
                        }
                    }
                }
            }

            return best;
        }

        private static int IndexOf(Color32[] colours, Color32 pixel)
        {
            for (int i = 0; i < colours.Length; i++)
            {
                if (colours[i].r == pixel.r && colours[i].g == pixel.g && colours[i].b == pixel.b)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
