using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Player settings that are saved between sessions: volumes, screen mode, resolution, screen shake.
    /// </summary>
    public static class GameSettings
    {
        private const string MasterKey = "set_master";
        private const string MusicKey = "set_music";
        private const string SfxKey = "set_sfx";
        private const string FullscreenKey = "set_fullscreen";
        private const string ResolutionKey = "set_resolution";
        private const string ShakeKey = "set_shake";

        public static readonly Vector2Int[] Resolutions =
        {
            new Vector2Int(1280, 720),
            new Vector2Int(1600, 900),
            new Vector2Int(1920, 1080)
        };

        public static float MasterVolume
        {
            get => PlayerPrefs.GetFloat(MasterKey, 0.8f);
            set => PlayerPrefs.SetFloat(MasterKey, Mathf.Clamp01(value));
        }

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 0.6f);
            set => PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value));
        }

        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxKey, 0.8f);
            set => PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value));
        }

        public static bool Fullscreen
        {
            get => PlayerPrefs.GetInt(FullscreenKey, 0) == 1;
            set => PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
        }

        public static int ResolutionIndex
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(ResolutionKey, 0), 0, Resolutions.Length - 1);
            set => PlayerPrefs.SetInt(ResolutionKey, Mathf.Clamp(value, 0, Resolutions.Length - 1));
        }

        public static bool ScreenShake
        {
            get => PlayerPrefs.GetInt(ShakeKey, 1) == 1;
            set => PlayerPrefs.SetInt(ShakeKey, value ? 1 : 0);
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }

        /// <summary>Applies every setting to the running game.</summary>
        public static void Apply()
        {
            AudioListener.volume = MasterVolume;
            ApplyScreen();
        }

        public static void ApplyScreen()
        {
#if !UNITY_EDITOR
            if (Fullscreen)
            {
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            }
            else
            {
                Vector2Int size = Resolutions[ResolutionIndex];
                Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
            }
#endif
        }
    }
}
