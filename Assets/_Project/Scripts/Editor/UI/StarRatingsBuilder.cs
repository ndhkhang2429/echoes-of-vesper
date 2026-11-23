using EchoGame.UI.Common;
using EchoGame.UI.Menu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static EchoGame.Editor.UI.MenuBuildKit;

namespace EchoGame.Editor.UI
{
    /// <summary>
    /// Stars in the level select (task 4.4b). The menu EchoGame → UI → Add Star Ratings patches the existing
    /// MainMenu scene without rebuilding it (references set by hand stay): three small stars at the right end of
    /// every level row, BEST TIME and STARS lines in the details panel, and a wider count text for the star total.
    /// Everything is found through LevelSelectMenu's own references, never by object name (lesson from 4.3).
    /// Running it again adds nothing that is already there. The results screen gets its stars from
    /// EchoGame → UI → Build Results Prefab.
    /// </summary>
    internal static class StarRatingsBuilder
    {
        private const string BuilderName = "Add Star Ratings";
        private const string MainMenuScenePath = "Assets/_Project/Scenes/MainMenu.unity";
        private const float CountWidth = 160f;

        [MenuItem("EchoGame/UI/Add Star Ratings")]
        private static void Run()
        {
            TMP_FontAsset font = FindFont(TinyFontFolder);
            if (font == null)
            {
                EditorUtility.DisplayDialog(BuilderName, "Missing file. Needed: a TextMeshPro Font Asset inside " + TinyFontFolder, "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            // Loaded after OpenScene on purpose (lesson from 4.4).
            Sprite star = LoadStarSprite(BuilderName);
            LevelSelectMenu menu = Object.FindFirstObjectByType<LevelSelectMenu>(FindObjectsInactive.Include);
            string report;
            if (menu == null || star == null)
            {
                report = menu == null ? "MainMenu has no LevelSelectMenu. Nothing changed." : "The star sprite is missing. Nothing changed.";
            }
            else
            {
                report = AddToLevelSelect(menu, font, star);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            Debug.Log($"[{BuilderName}] {report}", menu);
            EditorUtility.DisplayDialog(BuilderName, report, "OK");
        }

        /// <summary>
        /// Adds what is missing to a built level select and wires it. Used by this menu and by a fresh
        /// MainMenuSceneBuilder build. Returns a one-line report.
        /// </summary>
        public static string AddToLevelSelect(LevelSelectMenu menu, TMP_FontAsset font, Sprite star)
        {
            var menuObject = new SerializedObject(menu);
            SerializedProperty rows = menuObject.FindProperty("_rows");
            SerializedProperty rowStars = menuObject.FindProperty("_rowStars");
            int added = 0;
            rowStars.arraySize = rows.arraySize;
            for (int i = 0; i < rows.arraySize; i++)
            {
                var row = rows.GetArrayElementAtIndex(i).objectReferenceValue as MenuRow;
                if (row == null)
                {
                    continue;
                }

                StarRow stars = row.GetComponentInChildren<StarRow>(true);
                if (stars == null)
                {
                    // Right end of the row, where CLEAR used to be; 7 px stars in a 10 px row.
                    stars = CreateStarRow("Stars", row.transform, TopRight, new Vector2(0f, -1f), 1, star);
                    stars.gameObject.SetActive(false);
                    added++;
                }

                rowStars.GetArrayElementAtIndex(i).objectReferenceValue = stars;
            }

            int lines = 0;
            var record = menuObject.FindProperty("_recordText").objectReferenceValue as TMP_Text;
            if (record != null)
            {
                lines += AddDetailLine(menuObject, "_timeText", "BestTime", record, 2, font, "BEST TIME 0:42.5");
                lines += AddDetailLine(menuObject, "_goalsText", "StarTimes", record, 3, font, "STARS 0:45  1:10  1:55");
            }

            var count = menuObject.FindProperty("_countText").objectReferenceValue as TMP_Text;
            if (count != null && count.rectTransform.sizeDelta.x < CountWidth)
            {
                count.rectTransform.sizeDelta = new Vector2(CountWidth, count.rectTransform.sizeDelta.y);
            }

            menuObject.ApplyModifiedPropertiesWithoutUndo();
            return $"Level select: stars added to {added} of {rows.arraySize} rows, {lines} new detail line(s). Scene saved.";
        }

        // A detail text <paramref name="linesBelow"/> lines under the record line, same size and colour. 0 if it is already set.
        private static int AddDetailLine(SerializedObject menuObject, string property, string name, TMP_Text record, int linesBelow,
            TMP_FontAsset font, string sample)
        {
            SerializedProperty field = menuObject.FindProperty(property);
            if (field.objectReferenceValue != null)
            {
                return 0;
            }

            RectTransform source = record.rectTransform;
            RectTransform rect = CreateRect(name, source.parent, TopLeft, TopLeft,
                source.anchoredPosition + new Vector2(0f, -linesBelow * LineHeight), source.sizeDelta);
            field.objectReferenceValue = AddText(rect, font, TextColor, TextAlignmentOptions.TopLeft, sample);
            return 1;
        }
    }
}
