using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RewindHeist
{
    /// <summary>
    /// The main menu: continue, level select (with stars), settings and quit.
    /// The whole menu is built from code on a canvas that scales to any screen.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Sprite _playerSprite;
        [SerializeField] private Sprite _cloneSprite;
        [SerializeField] private Sprite _gemSprite;

        private GameObject _mainPanel;
        private GameObject _levelsPanel;
        private GameObject _settingsPanel;

        private void Start()
        {
            Time.timeScale = 1f;
            GameSettings.Apply();

            Canvas canvas = UiFactory.CreateCanvas("MenuCanvas", 0);
            UiFactory.Panel(canvas.transform, "Background", new Color(0.05f, 0.05f, 0.12f, 1f));

            _mainPanel = BuildMainPanel(canvas.transform);
            _levelsPanel = BuildLevelsPanel(canvas.transform);
            _settingsPanel = SettingsPanel.Build(canvas.transform, () => Show(_mainPanel));

            Show(_mainPanel);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F9))
            {
                SaveSystem.UnlockAll();
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape) && !_mainPanel.activeSelf)
            {
                Show(_mainPanel);
            }
        }

        private void Show(GameObject panel)
        {
            _mainPanel.SetActive(panel == _mainPanel);
            _levelsPanel.SetActive(panel == _levelsPanel);
            _settingsPanel.SetActive(panel == _settingsPanel);
        }

        private GameObject BuildMainPanel(Transform parent)
        {
            RectTransform root = UiFactory.Panel(parent, "MainPanel", Color.clear);

            UiFactory.Label(root, "REWIND HEIST", 130, new Vector2(0f, 330f), new Vector2(1600f, 180f), TextAnchor.MiddleCenter,
                UiFactory.AccentColor);
            UiFactory.Label(root, "record your run. rewind. let the past help you.", 38, new Vector2(0f, 230f),
                new Vector2(1600f, 70f), TextAnchor.MiddleCenter, new Color(0.7f, 0.8f, 0.9f));

            AddPicture(root, _playerSprite, new Vector2(-170f, 110f), Color.white);
            AddPicture(root, _cloneSprite, new Vector2(-70f, 110f), new Color(1f, 1f, 1f, 0.6f));
            AddPicture(root, _gemSprite, new Vector2(120f, 110f), Color.white);

            int next = Mathf.Min(SaveSystem.HighestUnlocked, LevelCatalog.Count) - 1;
            bool fresh = SaveSystem.HighestUnlocked <= 1 && SaveSystem.GetStars(0) == 0;
            string playText = fresh ? "START" : "CONTINUE  (LEVEL " + (next + 1) + ")";

            UiFactory.MakeButton(root, playText, new Vector2(0f, -10f), new Vector2(620f, 100f), () => LoadLevel(next));
            UiFactory.MakeButton(root, "LEVELS", new Vector2(0f, -130f), new Vector2(620f, 100f), () => Show(_levelsPanel));
            UiFactory.MakeButton(root, "SETTINGS", new Vector2(0f, -250f), new Vector2(620f, 100f), () => Show(_settingsPanel));
            UiFactory.MakeButton(root, "QUIT", new Vector2(0f, -370f), new Vector2(620f, 100f), Quit);

            UiFactory.Label(root, "A/D move   SPACE jump   R rewind   T restart   ESC pause   F9 unlock all (testing)", 30, new Vector2(0f, -470f),
                new Vector2(1800f, 60f), TextAnchor.MiddleCenter, new Color(0.6f, 0.65f, 0.75f));

            return root.gameObject;
        }

        private GameObject BuildLevelsPanel(Transform parent)
        {
            RectTransform root = UiFactory.Panel(parent, "LevelsPanel", UiFactory.PanelColor);
            UiFactory.Label(root, "SELECT LEVEL", 80, new Vector2(0f, 400f), new Vector2(1200f, 120f));

            for (int i = 0; i < LevelCatalog.Count; i++)
            {
                int index = i;
                int column = i % 3;
                int row = i / 3;
                Vector2 position = new Vector2((column - 1) * 520f, 170f - row * 330f);
                bool unlocked = SaveSystem.IsUnlocked(i);

                Button button = UiFactory.MakeButton(root, string.Empty, position, new Vector2(480f, 290f), () => LoadLevel(index));
                button.interactable = unlocked;

                Text number = UiFactory.Label(button.transform, (i + 1).ToString(), 110, new Vector2(0f, 60f),
                    new Vector2(400f, 130f), TextAnchor.MiddleCenter, unlocked ? Color.white : new Color(1f, 1f, 1f, 0.35f));
                number.fontStyle = FontStyle.Bold;

                UiFactory.Label(button.transform, unlocked ? LevelCatalog.Names[i] : "LOCKED", 34, new Vector2(0f, -30f),
                    new Vector2(440f, 50f));

                if (unlocked)
                {
                    UiFactory.StarRow(button.transform, SaveSystem.GetStars(i), new Vector2(0f, -100f), 36f, 70f);
                }
            }

            UiFactory.MakeButton(root, "BACK", new Vector2(0f, -420f), new Vector2(400f, 100f), () => Show(_mainPanel));
            return root.gameObject;
        }

        private static void AddPicture(Transform parent, Sprite sprite, Vector2 position, Color color)
        {
            if (sprite == null)
            {
                return;
            }

            RectTransform rect = UiFactory.Box(parent, "Picture", position, new Vector2(84f, 96f), Color.white);
            Image image = rect.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.preserveAspect = true;
        }

        private static void LoadLevel(int index)
        {
            SceneManager.LoadScene(LevelCatalog.SceneName(index));
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
