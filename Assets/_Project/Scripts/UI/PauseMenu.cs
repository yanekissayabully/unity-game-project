using UnityEngine;
using UnityEngine.SceneManagement;

namespace RewindHeist
{
    /// <summary>Esc opens the pause menu: resume, restart, settings, main menu.</summary>
    public class PauseMenu : MonoBehaviour
    {
        private GameObject _menuPanel;
        private GameObject _settingsPanel;
        private GameObject _root;
        private bool _open;

        private void Start()
        {
            Canvas canvas = UiFactory.CreateCanvas("PauseCanvas", 100);
            _root = canvas.gameObject;

            RectTransform dim = UiFactory.Panel(canvas.transform, "Dim", new Color(0f, 0f, 0f, 0.6f));
            _menuPanel = dim.gameObject;

            UiFactory.Label(dim, "PAUSED", 100, new Vector2(0f, 300f), new Vector2(1200f, 150f));
            UiFactory.MakeButton(dim, "RESUME", new Vector2(0f, 130f), new Vector2(560f, 100f), Resume);
            UiFactory.MakeButton(dim, "RESTART LEVEL", new Vector2(0f, 10f), new Vector2(560f, 100f), RestartLevel);
            UiFactory.MakeButton(dim, "SETTINGS", new Vector2(0f, -110f), new Vector2(560f, 100f), OpenSettings);
            UiFactory.MakeButton(dim, "MAIN MENU", new Vector2(0f, -230f), new Vector2(560f, 100f), ToMenu);

            _settingsPanel = SettingsPanel.Build(canvas.transform, CloseSettings);

            _root.SetActive(false);
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Escape))
            {
                return;
            }

            if (_open)
            {
                if (_settingsPanel.activeSelf)
                {
                    CloseSettings();
                }
                else
                {
                    Resume();
                }
            }
            else if (!LevelFlow.Finished)
            {
                Open();
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void Open()
        {
            _open = true;
            _root.SetActive(true);
            _menuPanel.SetActive(true);
            _settingsPanel.SetActive(false);
            Time.timeScale = 0f;
        }

        private void Resume()
        {
            _open = false;
            _root.SetActive(false);
            Time.timeScale = 1f;
        }

        private void OpenSettings()
        {
            _menuPanel.SetActive(false);
            _settingsPanel.SetActive(true);
        }

        private void CloseSettings()
        {
            _settingsPanel.SetActive(false);
            _menuPanel.SetActive(true);
        }

        private void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(LevelCatalog.MenuScene);
        }
    }
}
