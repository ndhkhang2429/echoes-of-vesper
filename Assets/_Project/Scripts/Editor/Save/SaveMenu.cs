using EchoGame.Core.Save;
using EchoGame.Core.Services;
using EchoGame.Gameplay.Wardrobe;
using UnityEditor;
using UnityEngine;

namespace EchoGame.Editor.Save
{
    /// <summary>
    /// Dev tools for the save file (menu EchoGame → Save): open its folder, or delete it to test
    /// a first visit again (e.g. collect the Memory Fragments once more, or see levels locked). In Play Mode, Delete also
    /// clears the save the running game holds.
    /// Task 4.4c: Reset Wardrobe gives every spent token back (nothing owned, nothing worn); Own All Wardrobe Items
    /// marks every item of Wren's catalog as owned without spending, to test the wardrobe and the colour sets.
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

        [MenuItem("EchoGame/Save/Reset Wardrobe")]
        private static void ResetWardrobe()
        {
            EditSave("Reset Wardrobe", data =>
            {
                data.Wardrobe = new WardrobeData();
                return $"Wardrobe reset: nothing owned or worn, {data.Tokens} tokens to spend.";
            });
        }

        [MenuItem("EchoGame/Save/Own All Wardrobe Items")]
        private static void OwnAllItems()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<WardrobeCatalogSO>("Assets/_Project/Data/Wardrobe/WardrobeCatalog_Wren.asset");
            if (catalog == null)
            {
                Debug.LogWarning("No Data/Wardrobe/WardrobeCatalog_Wren. Run EchoGame → Wardrobe → Build Colour Sets first.");
                return;
            }

            EditSave("Own All Wardrobe Items", data =>
            {
                int added = 0;
                for (int i = 0; i < catalog.Count; i++)
                {
                    CosmeticItemSO item = catalog.Get(i);
                    if (item != null && !item.IsFree && !data.Wardrobe.Owns(item.Id))
                    {
                        data.Wardrobe.OwnedItemIds.Add(item.Id);
                        added++;
                    }
                }

                return $"{added} wardrobe items marked as owned (no tokens spent).";
            });
        }

        // Changes the running game's save in Play Mode (so the change shows at once), else the file on disk.
        private static void EditSave(string title, System.Func<SaveData, string> edit)
        {
            ISaveService save = Application.isPlaying && ServiceLocator.TryGet(out ISaveService running)
                ? running
                : new JsonSaveService(Application.persistentDataPath);
            string report = edit(save.Data);
            save.Save();
            Debug.Log($"{title}: {report}");
        }
    }
}
