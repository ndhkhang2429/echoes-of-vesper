using System.Collections.Generic;
using UnityEngine;

namespace EchoGame.Gameplay.Level
{
    /// <summary>
    /// Pure math of the level preview flyover (task 4.1b): builds the camera's route from the exit gate,
    /// through the level's points of interest, back to Wren, and samples it. No Unity objects,
    /// so it is covered by EditMode tests.
    /// </summary>
    public static class PreviewRoute
    {
        /// <summary>
        /// Rectangle the camera centre can be in so the view stays inside the bounds.
        /// On an axis where the bounds are smaller than the view, it collapses to the bounds' centre.
        /// </summary>
        public static Rect CameraCentres(Rect bounds, Vector2 viewSize)
        {
            float halfW = viewSize.x * 0.5f;
            float halfH = viewSize.y * 0.5f;
            float xMin = bounds.xMin + halfW;
            float xMax = bounds.xMax - halfW;
            float yMin = bounds.yMin + halfH;
            float yMax = bounds.yMax - halfH;
            if (xMin > xMax)
            {
                xMin = xMax = bounds.center.x;
            }

            if (yMin > yMax)
            {
                yMin = yMax = bounds.center.y;
            }

            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        /// <summary>Clamps a point into the rectangle.</summary>
        public static Vector2 Clamp(Vector2 point, Rect area)
        {
            return new Vector2(Mathf.Clamp(point.x, area.xMin, area.xMax), Mathf.Clamp(point.y, area.yMin, area.yMax));
        }

        /// <summary>
        /// Fills <paramref name="route"/> with: <paramref name="from"/> (the exit), the points ordered by how far
        /// along the line from → to they lie, then <paramref name="to"/> (Wren). Every point is clamped into
        /// <paramref name="area"/> first (where the camera can be). A point closer than
        /// <paramref name="mergeDistance"/> to the last kept one is dropped: the camera already shows it.
        /// Sorts <paramref name="points"/> in place.
        /// </summary>
        public static void Build(Vector2 from, Vector2 to, List<Vector2> points, Rect area, float mergeDistance, List<Vector2> route)
        {
            route.Clear();
            from = Clamp(from, area);
            to = Clamp(to, area);
            for (int i = 0; i < points.Count; i++)
            {
                points[i] = Clamp(points[i], area);
            }

            SortAlong(points, from, to);

            route.Add(from);
            for (int i = 0; i < points.Count; i++)
            {
                if (Vector2.Distance(points[i], route[route.Count - 1]) >= mergeDistance)
                {
                    route.Add(points[i]);
                }
            }

            // The last stop must be Wren. A kept point right next to Wren is replaced by Wren.
            if (route.Count > 1 && Vector2.Distance(route[route.Count - 1], to) < mergeDistance)
            {
                route[route.Count - 1] = to;
            }
            else
            {
                route.Add(to);
            }
        }

        /// <summary>Total length of the polyline.</summary>
        public static float Length(List<Vector2> route)
        {
            float length = 0f;
            for (int i = 1; i < route.Count; i++)
            {
                length += Vector2.Distance(route[i - 1], route[i]);
            }

            return length;
        }

        /// <summary>Point at <paramref name="distance"/> along the polyline, clamped to its two ends.</summary>
        public static Vector2 Sample(List<Vector2> route, float distance)
        {
            if (route.Count == 0)
            {
                return Vector2.zero;
            }

            if (distance <= 0f)
            {
                return route[0];
            }

            for (int i = 1; i < route.Count; i++)
            {
                float segment = Vector2.Distance(route[i - 1], route[i]);
                if (distance <= segment && segment > 0f)
                {
                    return Vector2.Lerp(route[i - 1], route[i], distance / segment);
                }

                distance -= segment;
            }

            return route[route.Count - 1];
        }

        /// <summary>Seconds the camera takes to travel the route: length / speed, kept between min and max.</summary>
        public static float TravelSeconds(float length, float speed, float minSeconds, float maxSeconds)
        {
            float seconds = speed > 0f ? length / speed : maxSeconds;
            return Mathf.Clamp(seconds, minSeconds, maxSeconds);
        }

        /// <summary>Smooth start and stop (smoothstep) on a 0..1 progress.</summary>
        public static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        // Insertion sort by projection on from → to: few points, runs once per level, no allocation.
        private static void SortAlong(List<Vector2> points, Vector2 from, Vector2 to)
        {
            Vector2 axis = to - from;
            float axisLengthSq = Mathf.Max(axis.sqrMagnitude, 0.0001f);
            for (int i = 1; i < points.Count; i++)
            {
                Vector2 item = points[i];
                float key = Vector2.Dot(item - from, axis) / axisLengthSq;
                int j = i - 1;
                while (j >= 0 && Vector2.Dot(points[j] - from, axis) / axisLengthSq > key)
                {
                    points[j + 1] = points[j];
                    j--;
                }

                points[j + 1] = item;
            }
        }
    }
}
