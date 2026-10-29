using EchoGame.Gameplay.Puzzle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EchoGame.Editor.Puzzle
{
    /// <summary>
    /// Scene view aid for level design (task 2.7). For every SignalReceiver it draws an arrow
    /// from each source to the receiver (yellow = source off, green = on, live in Play mode)
    /// and a label with the logic and how many sources are on ("OR 1/2").
    /// Selecting a source or a receiver makes its links thick and dims every other link.
    /// Wiring mistakes show in red: missing logic, no sources, empty slot, source not linked.
    /// Lives in the Editor assembly, so none of it ships in a build.
    /// </summary>
    public static class SignalLinkGizmos
    {
        private static readonly Color OffColor = new Color(1f, 0.85f, 0.2f);
        private static readonly Color OnColor = new Color(0.3f, 1f, 0.45f);
        private static readonly Color ErrorColor = new Color(1f, 0.3f, 0.3f);
        private static readonly Color LabelColor = Color.white;

        private const float DimAlpha = 0.2f;
        private const float LineWidth = 2f;
        private const float FocusLineWidth = 4f;
        private const float ArrowSize = 0.15f;   // Fraction of the handle size, so it stays the same size on screen.
        private const float LabelOffset = 0.5f;  // Same, for the gap between an object and its label.
        private const double CacheSeconds = 0.5; // How often the "source not linked" check looks for receivers again.

        private static SignalReceiver[] _receivers = new SignalReceiver[0];
        private static double _receiversTime = double.MinValue;
        private static GUIStyle _labelStyle;

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawReceiver(SignalReceiver receiver, GizmoType gizmoType)
        {
            // In Prefab Mode the sources live in the level scene, not in the prefab: nothing to draw.
            if (EditorSceneManager.IsPreviewScene(receiver.gameObject.scene))
            {
                return;
            }

            Vector3 end = receiver.transform.position;
            bool anyFocus = IsSignalObjectSelected();
            bool receiverFocused = IsSelected(receiver.transform);
            bool involved = receiverFocused;
            bool hasEmptySlot = false;
            int activeCount = 0;

            for (int i = 0; i < receiver.SourceCount; i++)
            {
                SignalSource source = receiver.GetSource(i);
                if (source == null)
                {
                    hasEmptySlot = true;
                    continue;
                }

                if (source.IsActive)
                {
                    activeCount++;
                }

                bool focused = receiverFocused || IsSelected(source.transform);
                involved |= focused;

                Color color = source.IsActive ? OnColor : OffColor;
                if (anyFocus && !focused)
                {
                    color.a = DimAlpha;
                }

                DrawArrow(source.transform.position, end, color, focused ? FocusLineWidth : LineWidth);
            }

            string text;
            Color textColor;
            if (receiver.Logic == null)
            {
                text = "NO LOGIC";
                textColor = ErrorColor;
            }
            else if (receiver.SourceCount == 0)
            {
                text = "NO SOURCES";
                textColor = ErrorColor;
            }
            else if (hasEmptySlot)
            {
                text = "EMPTY SLOT";
                textColor = ErrorColor;
            }
            else
            {
                text = $"{LogicName(receiver.Logic)} {activeCount}/{receiver.SourceCount}";
                textColor = receiver.IsActive ? OnColor : LabelColor;
            }

            if (anyFocus && !involved)
            {
                textColor.a = DimAlpha;
            }

            DrawLabel(end, text, textColor);
        }

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawSource(SignalSource source, GizmoType gizmoType)
        {
            // Same for sources: in Prefab Mode no receiver is loaded, so every source would look unlinked.
            if (EditorSceneManager.IsPreviewScene(source.gameObject.scene) || IsLinked(source))
            {
                return;
            }

            DrawLabel(source.transform.position, "NOT LINKED", ErrorColor);
        }

        private static void DrawArrow(Vector3 from, Vector3 to, Color color, float width)
        {
            Handles.color = color;
            Handles.DrawLine(from, to, width);

            Vector3 direction = to - from;
            float length = direction.magnitude;
            if (length < 0.01f)
            {
                return;
            }

            // Arrow head in the middle of the line: at the receiver end it would hide under the door sprite.
            direction /= length;
            Vector3 middle = from + direction * (length * 0.5f);
            float size = HandleUtility.GetHandleSize(middle) * ArrowSize;
            Vector3 side = new Vector3(-direction.y, direction.x, 0f) * (size * 0.6f);
            Handles.DrawAAConvexPolygon(middle + direction * size, middle - side, middle + side);
        }

        private static void DrawLabel(Vector3 position, string text, Color color)
        {
            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.LowerCenter };
            }

            _labelStyle.normal.textColor = color;
            position.y += HandleUtility.GetHandleSize(position) * LabelOffset;
            Handles.Label(position, text, _labelStyle);
        }

        // "Logic_And" -> "AND". Any other asset name is shown as it is.
        private static string LogicName(ActivationLogicSO logic)
        {
            const string prefix = "Logic_";
            string assetName = logic.name;
            return assetName.StartsWith(prefix)
                ? assetName.Substring(prefix.Length).ToUpperInvariant()
                : assetName;
        }

        // True if the object, or one of its children (e.g. the lever's Handle), is selected.
        private static bool IsSelected(Transform target)
        {
            Transform[] selected = Selection.transforms;
            for (int i = 0; i < selected.Length; i++)
            {
                if (selected[i].IsChildOf(target))
                {
                    return true;
                }
            }

            return false;
        }

        // Dimming only kicks in when the selection is part of the signal graph, not for e.g. a tilemap.
        private static bool IsSignalObjectSelected()
        {
            Transform active = Selection.activeTransform;
            return active != null
                && (active.GetComponentInParent<SignalSource>() != null
                    || active.GetComponentInParent<SignalReceiver>() != null);
        }

        private static bool IsLinked(SignalSource source)
        {
            if (EditorApplication.timeSinceStartup - _receiversTime > CacheSeconds)
            {
                _receivers = Object.FindObjectsByType<SignalReceiver>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                _receiversTime = EditorApplication.timeSinceStartup;
            }

            for (int r = 0; r < _receivers.Length; r++)
            {
                SignalReceiver receiver = _receivers[r];
                if (receiver == null)
                {
                    continue;
                }

                for (int i = 0; i < receiver.SourceCount; i++)
                {
                    if (receiver.GetSource(i) == source)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
