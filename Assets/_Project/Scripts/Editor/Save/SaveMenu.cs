using EchoGame.Core.Save;
using EchoGame.Core.Services;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Save
{
    /// <summary>
    /// Dev tools for the save file (menu EchoGame → Save): open its folder, or delete it to test
    /// a first visit again (e.g. collect the Memory Fragments once more, or see levels locked). In Play Mode, Delete also
    /// clears the save the running game holds.
    /// </summary>
    public static class SaveMenu
    {
        [MenuItem("EchoGame/Save/Open Save Folder")]
        private static void OpenFolder()
        {
            EditorUtility.RevealInFinder(System.IO.Path.Combine(Application.persistentDataPath, JsonSaveService.DefaultFileName));
        }

        [MenuItem("EchoGame/Save/Delete Save File")]
        private static void DeleteSave()
        {
            if (!EditorUtility.DisplayDialog("Delete Save File",
                    "Delete the save file? Collected Memory Fragments, completed levels, records and settings are forgotten.", "Delete", "Cancel"))
            {
                return;
            }

            if (Application.isPlaying && ServiceLocator.TryGet(out ISaveService running))
            {
                running.DeleteAll();
            }
            else
            {
                new JsonSaveService(Application.persistentDataPath).DeleteAll();
            }

            Debug.Log($"Deleted the save file in {Application.persistentDataPath}. Fragments already showing in an open level stay until it reloads (F5).");
        }
    }
}
