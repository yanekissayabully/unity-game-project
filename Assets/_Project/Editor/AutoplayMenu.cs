using UnityEditor;
using UnityEditor.SceneManagement;

namespace RewindHeist.EditorTools
{
    /// <summary>Menu entry that starts the autoplay test bot (see DevAutoplay).</summary>
    public static class AutoplayMenu
    {
        [MenuItem("Rewind Heist/Run Autoplay Test")]
        public static void Run()
        {
            EditorSceneManager.SaveOpenScenes();
            SaveSystem.ResetProgress();
            EditorPrefs.SetBool(DevAutoplay.PrefKey, true);
            // autoplay_from.txt in the project folder (for example "22") starts the bot at that level
            string first = "01";
            if (System.IO.File.Exists("autoplay_from.txt"))
            {
                first = int.Parse(System.IO.File.ReadAllText("autoplay_from.txt").Trim()).ToString("00");
            }

            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level_" + first + ".unity");
            EditorApplication.isPlaying = true;
        }
    }
}
