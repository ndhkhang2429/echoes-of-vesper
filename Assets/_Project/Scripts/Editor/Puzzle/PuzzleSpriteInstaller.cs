using EchoGame.Gameplay.Environment;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Puzzle
{
    /// <summary>
    /// Menu EchoGame → Art → Apply Puzzle Sprites (task 2.16): swaps the graybox squares of the puzzle and hazard
    /// prefabs for the pixel sprites in Art/Sprites/Puzzle. For each target renderer it adds a child "Visual" with a
    /// SpriteRenderer + PixelSpriteFit (true pixel size on a scaled object), turns the old renderer off, and points
    /// the script that tints it (Door, PressurePlate, TimedButton, Lever) at the new one. Colliders, scale and
    /// gameplay are not changed. Safe to run again: a target that already has its Visual is skipped.
    /// </summary>
    internal static class PuzzleSpriteInstaller
    {
        private const string MenuName = "Apply Puzzle Sprites";
        private const string PrefabFolder = "Assets/_Project/Prefabs/";
        private const string SpriteFolder = "Assets/_Project/Art/Sprites/Puzzle/";
        private const string VisualName = "Visual";

        private struct Target
        {
            public string Prefab;
            /// <summary>Name of the object with the old renderer; null for the prefab root.</summary>
            public string Renderer;
            public string Sprite;
            /// <summary>Script and field that tint this renderer, or null.</summary>
            public System.Type Owner;
            public string Field;
            /// <summary>True: keep the old renderer's colour (the art is grey and tinted by state). False: white.</summary>
            public bool KeepColor;
        }

        private static readonly Target[] Targets =
        {
            new Target { Prefab = "Puzzle/Door.prefab", Sprite = "spr_door", Owner = typeof(EchoGame.Gameplay.Puzzle.Door), Field = "_renderer", KeepColor = true },
            new Target { Prefab = "Puzzle/PressurePlate.prefab", Sprite = "spr_plate", Owner = typeof(EchoGame.Gameplay.Puzzle.PressurePlate), Field = "_renderer", KeepColor = true },
            new Target { Prefab = "Puzzle/TimedButton.prefab", Sprite = "spr_button", Owner = typeof(EchoGame.Gameplay.Puzzle.TimedButton), Field = "_renderer", KeepColor = true },
            new Target { Prefab = "Puzzle/Lever.prefab", Renderer = "Stick", Sprite = "spr_lever_stick", Owner = typeof(EchoGame.Gameplay.Puzzle.Lever), Field = "_handleRenderer", KeepColor = true },
            new Target { Prefab = "Puzzle/Lever.prefab", Renderer = "Base", Sprite = "spr_lever_base" },
            new Target { Prefab = "Puzzle/ExitGate.prefab", Sprite = "spr_exit" },
            new Target { Prefab = "Hazards/Spike.prefab", Sprite = "spr_spike" },
        };

        [MenuItem("EchoGame/Art/Apply Puzzle Sprites")]
        private static void Apply()
        {
            var report = new System.Text.StringBuilder();
            foreach (Target target in Targets)
            {
                report.AppendLine(ApplyOne(target));
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"{MenuName}:\n{report}");
            EditorUtility.DisplayDialog(MenuName, report.ToString(), "OK");
        }

        private static string ApplyOne(Target target)
        {
            string prefabPath = PrefabFolder + target.Prefab;
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder + target.Sprite + ".png");
            if (sprite == null)
            {
                return $"{target.Sprite}: sprite not found in {SpriteFolder}.";
            }

            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
            {
                return $"{target.Prefab}: prefab not found.";
            }

            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                Transform host = target.Renderer == null ? root.transform : FindDeep(root.transform, target.Renderer);
                SpriteRenderer old = host != null ? host.GetComponent<SpriteRenderer>() : null;
                if (old == null)
                {
                    return $"{target.Prefab}: no SpriteRenderer on {target.Renderer ?? "root"}.";
                }

                if (host.Find(VisualName) != null)
                {
                    return $"{target.Prefab} ({target.Sprite}): already done.";
                }

                var visual = new GameObject(VisualName);
                visual.layer = host.gameObject.layer;
                visual.transform.SetParent(host, false);
                var renderer = visual.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sharedMaterial = old.sharedMaterial;
                renderer.sortingLayerID = old.sortingLayerID;
                renderer.sortingOrder = old.sortingOrder;
                renderer.color = target.KeepColor ? old.color : Color.white;
                renderer.drawMode = SpriteDrawMode.Tiled;
                visual.AddComponent<PixelSpriteFit>();
                old.enabled = false;

                if (target.Owner != null)
                {
                    Component owner = root.GetComponentInChildren(target.Owner, true);
                    if (owner == null)
                    {
                        return $"{target.Prefab}: {target.Owner.Name} not found.";
                    }

                    var ownerObject = new SerializedObject(owner);
                    SerializedProperty field = ownerObject.FindProperty(target.Field);
                    if (field == null)
                    {
                        return $"{target.Prefab}: field {target.Field} not found on {target.Owner.Name}.";
                    }

                    field.objectReferenceValue = renderer;
                    ownerObject.ApplyModifiedPropertiesWithoutUndo();
                }

                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return $"{target.Prefab} ({target.Sprite}): done.";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name)
                {
                    return child;
                }

                Transform found = FindDeep(child, name);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }
}
