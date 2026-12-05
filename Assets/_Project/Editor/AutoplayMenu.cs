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
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level_01.unity");
            EditorApplication.isPlaying = true;
        }
    }
}
