using System;
using UnityEngine;
using UnityEngine.UI;

namespace RewindHeist
{
    /// <summary>
    /// The settings screen. Used by the main menu and the pause menu.
    /// Every change is saved at once, so it is still there next time the game starts.
    /// </summary>
    public static class SettingsPanel
    {
        public static GameObject Build(Transform parent, Action onBack)
        {
            RectTransform root = UiFactory.Panel(parent, "SettingsPanel", UiFactory.PanelColor);

            UiFactory.Label(root, "SETTINGS", 80, new Vector2(0f, 400f), new Vector2(1200f, 120f));

            AddSliderRow(root, "MASTER VOLUME", 250f, GameSettings.MasterVolume, value =>
            {
                GameSettings.MasterVolume = value;
                AudioListener.volume = value;
                GameSettings.Save();
            });

            AddSliderRow(root, "MUSIC VOLUME", 140f, GameSettings.MusicVolume, value =>
            {
                GameSettings.MusicVolume = value;
                AudioManager.RefreshVolumes();
                GameSettings.Save();
            });

            AddSliderRow(root, "EFFECTS VOLUME", 30f, GameSettings.SfxVolume, value =>
            {
                GameSettings.SfxVolume = value;
                GameSettings.Save();
            });

            Button fullscreen = null;
            fullscreen = UiFactory.MakeButton(root, FullscreenText(), new Vector2(-250f, -90f), new Vector2(480f, 90f), () =>
            {
                GameSettings.Fullscreen = !GameSettings.Fullscreen;
                GameSettings.Save();
                GameSettings.ApplyScreen();
                UiFactory.SetButtonText(fullscreen, FullscreenText());
            }, 34);

            Button resolution = null;
            resolution = UiFactory.MakeButton(root, ResolutionText(), new Vector2(250f, -90f), new Vector2(480f, 90f), () =>
            {
                GameSettings.ResolutionIndex = (GameSettings.ResolutionIndex + 1) % GameSettings.Resolutions.Length;
                GameSettings.Save();
                GameSettings.ApplyScreen();
                UiFactory.SetButtonText(resolution, ResolutionText());
            }, 34);

            Button shake = null;
            shake = UiFactory.MakeButton(root, ShakeText(), new Vector2(-250f, -200f), new Vector2(480f, 90f), () =>
            {
                GameSettings.ScreenShake = !GameSettings.ScreenShake;
                GameSettings.Save();
                UiFactory.SetButtonText(shake, ShakeText());
            }, 34);

            bool confirmReset = false;
            Button reset = null;
            reset = UiFactory.MakeButton(root, "RESET PROGRESS", new Vector2(250f, -200f), new Vector2(480f, 90f), () =>
            {
                if (!confirmReset)
                {
                    confirmReset = true;
                    UiFactory.SetButtonText(reset, "CLICK AGAIN TO CONFIRM");
                    return;
                }

                confirmReset = false;
                SaveSystem.ResetProgress();
                UiFactory.SetButtonText(reset, "PROGRESS RESET");
            }, 30);

            UiFactory.MakeButton(root, "BACK", new Vector2(0f, -360f), new Vector2(400f, 100f), () =>
            {
                confirmReset = false;
                UiFactory.SetButtonText(reset, "RESET PROGRESS");
                if (onBack != null)
                {
                    onBack();
                }
            });

            return root.gameObject;
        }

        private static void AddSliderRow(Transform parent, string title, float y, float value, UnityEngine.Events.UnityAction<float> onChanged)
        {
            UiFactory.Label(parent, title, 36, new Vector2(-330f, y), new Vector2(520f, 80f), TextAnchor.MiddleLeft);
            UiFactory.MakeSlider(parent, new Vector2(250f, y), new Vector2(620f, 60f), value, onChanged);
        }

        private static string FullscreenText()
        {
            return "FULLSCREEN: " + (GameSettings.Fullscreen ? "ON" : "OFF");
        }

        private static string ResolutionText()
        {
            Vector2Int size = GameSettings.Resolutions[GameSettings.ResolutionIndex];
            return $"WINDOW: {size.x}x{size.y}";
        }

        private static string ShakeText()
        {
            return "SCREEN SHAKE: " + (GameSettings.ScreenShake ? "ON" : "OFF");
        }
    }
}
