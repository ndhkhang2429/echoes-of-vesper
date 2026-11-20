using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoGame.Editor.Level
{
    /// <summary>
    /// Menu EchoGame → Level → Remove Duplicate Camera Brains (task 4.1b). Found while adding the level preview:
    /// every level scene's LevelRig Main Camera had a second CinemachineBrain added in the scene (an added-component
    /// override) next to the prefab's own one, copied from the template scene by the level builder. Two brains drive
    /// the same camera, and a field pointing at "the" brain can resolve to the wrong one.
    /// This opens every scene under Scenes/Levels and Scenes/Sandbox, removes brains added as scene overrides
    /// on a camera that already has a prefab brain, and saves only the scenes it changed.
    /// The brain is found by type name so this assembly needs no Cinemachine reference.
    /// </summary>
    internal static class DuplicateBrainCleaner
    {
        private const string MenuName = "Remove Duplicate Camera Brains";
        private const string BrainTypeName = "CinemachineBrain";
        private static readonly string[] SceneFolders = { "Assets/_Project/Scenes/Levels", "Assets/_Project/Scenes/Sandbox" };

        [MenuItem("EchoGame/Level/" + MenuName)]
        private static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            string startScene = SceneManager.GetActiveScene().path;
            int removedTotal = 0;
            int changedScenes = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Scene", SceneFolders))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                int removed = RemoveDuplicates(scene);
                if (removed > 0)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    removedTotal += removed;
                    changedScenes++;
                    Debug.Log($"[{MenuName}] {path}: removed {removed} brain(s).");
                }
            }

            if (!string.IsNullOrEmpty(startScene))
            {
                EditorSceneManager.OpenScene(startScene, OpenSceneMode.Single);
            }

            Debug.Log($"[{MenuName}] Done: removed {removedTotal} brain(s) in {changedScenes} scene(s).");
        }

        private static int RemoveDuplicates(Scene scene)
        {
            int removed = 0;
            var brains = new List<MonoBehaviour>();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (Camera camera in root.GetComponentsInChildren<Camera>(true))
                {
                    brains.Clear();
                    foreach (MonoBehaviour behaviour in camera.GetComponents<MonoBehaviour>())
                    {
                        if (behaviour != null && behaviour.GetType().Name == BrainTypeName)
                        {
                            brains.Add(behaviour);
                        }
                    }

                    if (brains.Count < 2)
                    {
                        continue;
                    }

                    // Keep one brain: the prefab's own if there is one, otherwise the first.
                    MonoBehaviour keep = brains[0];
                    foreach (MonoBehaviour brain in brains)
                    {
                        if (!PrefabUtility.IsAddedComponentOverride(brain))
                        {
                            keep = brain;
                            break;
                        }
                    }

                    foreach (MonoBehaviour brain in brains)
                    {
                        if (brain != keep)
                        {
                            Object.DestroyImmediate(brain);
                            removed++;
                        }
                    }
                }
            }

            return removed;
        }
    }
}
