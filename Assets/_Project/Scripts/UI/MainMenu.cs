using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RewindHeist
{
    /// <summary>
    /// The main menu: animated title screen, continue, level select (with stars), settings and quit.
    /// The whole menu is built from code on a canvas that scales to any screen.
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        private const float CycleTime = 9f;
        private const float CloneDelay = 1.4f;
        private const float FloorTop = -444f;

        [SerializeField] private Sprite _playerIdle;
        [SerializeField] private Sprite _playerWalk1;
        [SerializeField] private Sprite _playerWalk2;
        [SerializeField] private Sprite _cloneIdle;
        [SerializeField] private Sprite _cloneWalk1;
        [SerializeField] private Sprite _cloneWalk2;
        [SerializeField] private Sprite _gem;
        [SerializeField] private Sprite _exit;
        [SerializeField] private Sprite _tile;

        private GameObject _mainPanel;
        private GameObject _levelsPanel;
        private GameObject _settingsPanel;
        private GameObject _shopPanel;
        private Transform _canvas;

        private RectTransform[] _stars;
        private float[] _starSpeed;
        private float[] _starPhase;
        private Image[] _starImages;

        private RectTransform _hero;
        private Image _heroImage;
        private RectTransform _ghost;
        private Image _ghostImage;
        private RectTransform _gemRect;
        private RectTransform _title;

        private void Start()
        {
            Time.timeScale = 1f;
            GameSettings.Apply();

            Canvas canvas = UiFactory.CreateCanvas("MenuCanvas", 0);
            UiFactory.Panel(canvas.transform, "Background", new Color(0.04f, 0.04f, 0.1f, 1f));

            BuildStage(canvas.transform);

            _mainPanel = BuildMainPanel(canvas.transform);
            _levelsPanel = BuildLevelsPanel(canvas.transform);
            _settingsPanel = SettingsPanel.Build(canvas.transform, () => Show(_mainPanel));
            _canvas = canvas.transform;
            _shopPanel = BuildShopPanel(_canvas);

            Show(_mainPanel);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F9))
            {
                SaveSystem.UnlockAll();
                ScreenFader.Reload();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape) && !_mainPanel.activeSelf)
            {
                Show(_mainPanel);
            }

            AnimateStage();
        }

        private void Show(GameObject panel)
        {
            _mainPanel.SetActive(panel == _mainPanel);
            _levelsPanel.SetActive(panel == _levelsPanel);
            _settingsPanel.SetActive(panel == _settingsPanel);
            _shopPanel.SetActive(panel == _shopPanel);
        }

        // ---------------------------------------------------------------- animated background

        private void BuildStage(Transform parent)
        {
            const int starCount = 70;
            _stars = new RectTransform[starCount];
            _starImages = new Image[starCount];
            _starSpeed = new float[starCount];
            _starPhase = new float[starCount];
            Random.State oldState = Random.state;
            Random.InitState(7);
            for (int i = 0; i < starCount; i++)
            {
                float size = Random.Range(3f, 8f);
                Vector2 position = new Vector2(Random.Range(-980f, 980f), Random.Range(-380f, 540f));
                RectTransform star = UiFactory.Box(parent, "Star", position, new Vector2(size, size), Color.white);
                star.GetComponent<Image>().raycastTarget = false;
                _stars[i] = star;
                _starImages[i] = star.GetComponent<Image>();
                _starSpeed[i] = Random.Range(6f, 40f);
                _starPhase[i] = Random.Range(0f, 6.28f);
            }

            Random.state = oldState;

            // floor
            for (int i = 0; i < 21; i++)
            {
                for (int row = 0; row < 2; row++)
                {
                    RectTransform tile = UiFactory.Box(parent, "Tile", new Vector2(-960f + i * 96f, FloorTop - 48f - row * 96f),
                        new Vector2(96f, 96f), row == 0 ? Color.white : new Color(0.55f, 0.55f, 0.65f, 1f));
                    Image image = tile.GetComponent<Image>();
                    image.sprite = _tile;
                    image.raycastTarget = false;
                }
            }

            _gemRect = MakePicture(parent, _gem, new Vector2(300f, FloorTop + 170f), new Vector2(70f, 70f), Color.white);
            MakePicture(parent, _exit, new Vector2(840f, FloorTop + 80f), new Vector2(110f, 160f), Color.white);

            _ghost = MakePicture(parent, _cloneIdle, new Vector2(-2000f, FloorTop + 60f), new Vector2(120f, 120f),
                new Color(0.75f, 0.6f, 1f, 0.6f));
            _ghostImage = _ghost.GetComponent<Image>();
            _hero = MakePicture(parent, _playerIdle, new Vector2(-2000f, FloorTop + 60f), new Vector2(120f, 120f), Color.white);
            _heroImage = _hero.GetComponent<Image>();
        }

        private static RectTransform MakePicture(Transform parent, Sprite sprite, Vector2 position, Vector2 size, Color color)
        {
            RectTransform rect = UiFactory.Box(parent, "Picture", position, size, color);
            Image image = rect.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return rect;
        }

        private void AnimateStage()
        {
            float time = Time.unscaledTime;

            for (int i = 0; i < _stars.Length; i++)
            {
                Vector2 position = _stars[i].anchoredPosition;
                position.x -= _starSpeed[i] * Time.unscaledDeltaTime;
                if (position.x < -990f)
                {
                    position.x = 990f;
                }

                _stars[i].anchoredPosition = position;
                float alpha = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(time * 2f + _starPhase[i]));
                _starImages[i].color = new Color(1f, 1f, 1f, alpha);
            }

            PlaceRunner(_hero, _heroImage, time, true);
            PlaceRunner(_ghost, _ghostImage, time - CloneDelay, false);

            float heroX = _hero.anchoredPosition.x;
            _gemRect.gameObject.SetActive(heroX < _gemRect.anchoredPosition.x);
            _gemRect.anchoredPosition = new Vector2(300f, FloorTop + 170f + Mathf.Sin(time * 3f) * 10f);

            if (_title != null)
            {
                float scale = 1f + 0.025f * Mathf.Sin(time * 2f);
                _title.localScale = new Vector3(scale, scale, 1f);
            }
        }

        private void PlaceRunner(RectTransform rect, Image image, float time, bool isHero)
        {
            float t = Mathf.Repeat(time, CycleTime);
            float x = Mathf.Lerp(-1100f, 1100f, t / (CycleTime - 1f));
            float hop = 0f;

            // two jumps on the way: one near the gem and one in the middle
            hop += Hop(x, 120f, 220f);
            hop += Hop(x, 620f, 220f);

            bool visible = t < CycleTime - 1f;
            image.enabled = visible;
            rect.anchoredPosition = new Vector2(x, FloorTop + 60f + hop);

            Sprite idle = isHero ? _playerIdle : _cloneIdle;
            Sprite walk1 = isHero ? _playerWalk1 : _cloneWalk1;
            Sprite walk2 = isHero ? _playerWalk2 : _cloneWalk2;
            Sprite frame;
            if (hop > 1f)
            {
                frame = walk2 != null ? walk2 : idle;
            }
            else
            {
                frame = Mathf.FloorToInt(time * 8f) % 2 == 0 ? walk1 : walk2;
            }

            image.sprite = frame != null ? frame : idle;
        }

        private static float Hop(float x, float start, float length)
        {
            float u = (x - start) / length;
            if (u < 0f || u > 1f)
            {
                return 0f;
            }

            return Mathf.Sin(u * Mathf.PI) * 150f;
        }

        // ---------------------------------------------------------------- panels

        private GameObject BuildMainPanel(Transform parent)
        {
            RectTransform root = UiFactory.Panel(parent, "MainPanel", Color.clear);
            root.GetComponent<Image>().raycastTarget = false;

            Text shadow = UiFactory.Label(root, "REWIND HEIST", 150, new Vector2(6f, 306f), new Vector2(1600f, 200f),
                TextAnchor.MiddleCenter, new Color(0.45f, 0.2f, 0.7f, 1f));
            shadow.fontStyle = FontStyle.Bold;
            Text title = UiFactory.Label(root, "REWIND HEIST", 150, new Vector2(0f, 312f), new Vector2(1600f, 200f),
                TextAnchor.MiddleCenter, UiFactory.AccentColor);
            title.fontStyle = FontStyle.Bold;
            _title = title.rectTransform;

            UiFactory.Label(root, "record your run. rewind. let the past help you.", 38, new Vector2(0f, 205f),
                new Vector2(1600f, 70f), TextAnchor.MiddleCenter, new Color(0.7f, 0.8f, 0.95f));

            int next = Mathf.Min(SaveSystem.HighestUnlocked, LevelCatalog.Count) - 1;
            bool fresh = SaveSystem.HighestUnlocked <= 1 && SaveSystem.GetStars(0) == 0;
            string playText = fresh ? "PLAY" : "CONTINUE  (LEVEL " + (next + 1) + ")";

            UiFactory.MakeButton(root, playText, new Vector2(0f, 105f), new Vector2(620f, 88f), () => LoadLevel(next), 42);
            UiFactory.MakeButton(root, "LEVELS", new Vector2(0f, 7f), new Vector2(620f, 88f), () => Show(_levelsPanel), 42);
            Button shop = UiFactory.MakeButton(root, "SHOP", new Vector2(0f, -91f), new Vector2(620f, 88f), () => Show(_shopPanel), 42);
            shop.GetComponentInChildren<Text>().color = UiFactory.AccentColor;
            UiFactory.MakeButton(root, "SETTINGS", new Vector2(0f, -189f), new Vector2(620f, 88f), () => Show(_settingsPanel), 42);
            UiFactory.MakeButton(root, "QUIT", new Vector2(0f, -287f), new Vector2(620f, 88f), Quit, 42);

            int stars = 0;
            for (int i = 0; i < LevelCatalog.Count; i++)
            {
                stars += SaveSystem.GetStars(i);
            }

            UiFactory.Label(root, "STARS  " + stars + " / " + LevelCatalog.Count * 3, 40, new Vector2(-700f, 490f),
                new Vector2(500f, 60f), TextAnchor.MiddleLeft, UiFactory.AccentColor);
            UiFactory.Label(root, "SHARDS  " + SaveSystem.ShardCount + " / " + LevelCatalog.ShardLevelCount, 34, new Vector2(-700f, 445f),
                new Vector2(500f, 50f), TextAnchor.MiddleLeft, new Color(0.4f, 1f, 0.95f));
            UiFactory.Label(root, "COINS  " + SaveSystem.Coins, 34, new Vector2(-700f, 400f),
                new Vector2(500f, 50f), TextAnchor.MiddleLeft, UiFactory.AccentColor);
            UiFactory.Label(root, "A/D move   SPACE jump   SHIFT dash   R rewind   T restart   ESC pause", 28, new Vector2(0f, 490f),
                new Vector2(1400f, 50f), TextAnchor.MiddleCenter, new Color(0.6f, 0.65f, 0.78f));
            UiFactory.Label(root, "v1.0  solo project", 26, new Vector2(800f, 490f), new Vector2(300f, 50f),
                TextAnchor.MiddleRight, new Color(0.5f, 0.55f, 0.65f));

            return root.gameObject;
        }

        private GameObject BuildLevelsPanel(Transform parent)
        {
            RectTransform root = UiFactory.Panel(parent, "LevelsPanel", UiFactory.PanelColor);
            UiFactory.Label(root, "SELECT LEVEL", 80, new Vector2(0f, 450f), new Vector2(1200f, 110f));
            UiFactory.Label(root, "SHARDS  " + SaveSystem.ShardCount + " / " + LevelCatalog.ShardLevelCount, 36,
                new Vector2(700f, 450f), new Vector2(500f, 60f), TextAnchor.MiddleRight, new Color(0.4f, 1f, 0.95f));

            for (int i = 0; i < LevelCatalog.Count; i++)
            {
                int index = i;
                int column = i % 6;
                int row = i / 6;
                Vector2 position = new Vector2((column - 2.5f) * 305f, 285f - row * 200f);
                bool unlocked = SaveSystem.IsUnlocked(i);

                Button button = UiFactory.MakeButton(root, string.Empty, position, new Vector2(290f, 185f), () => LoadLevel(index));
                button.interactable = unlocked;

                Text number = UiFactory.Label(button.transform, (i + 1).ToString(), 56, new Vector2(0f, 48f),
                    new Vector2(300f, 70f), TextAnchor.MiddleCenter, unlocked ? Color.white : new Color(1f, 1f, 1f, 0.35f));
                number.fontStyle = FontStyle.Bold;

                UiFactory.Label(button.transform, unlocked ? LevelCatalog.Names[i] : "LOCKED", 22, new Vector2(0f, 4f),
                    new Vector2(280f, 40f));

                if (unlocked)
                {
                    UiFactory.StarRow(button.transform, SaveSystem.GetStars(i), new Vector2(0f, -32f), 26f, 50f);
                    float best = SaveSystem.GetBestTime(i);
                    string bestText = best > 0f ? "best " + best.ToString("0.0") + "s" : "not played";
                    UiFactory.Label(button.transform, bestText, 20, new Vector2(0f, -68f), new Vector2(300f, 30f),
                        TextAnchor.MiddleCenter, new Color(0.8f, 0.9f, 1f));
                }

                if (LevelCatalog.HasShard[i])
                {
                    bool found = SaveSystem.HasShard(i);
                    UiFactory.Label(button.transform, "SHARD", 18, new Vector2(100f, 68f), new Vector2(100f, 28f),
                        TextAnchor.MiddleCenter, found ? new Color(0.4f, 1f, 0.95f) : new Color(0.5f, 0.55f, 0.62f));
                }
            }

            UiFactory.MakeButton(root, "BACK", new Vector2(0f, -470f), new Vector2(400f, 90f), () => Show(_mainPanel));
            return root.gameObject;
        }

        // ---------------------------------------------------------------- shop

        private GameObject BuildShopPanel(Transform parent)
        {
            RectTransform root = UiFactory.Panel(parent, "ShopPanel", UiFactory.PanelColor);
            UiFactory.Label(root, "SHOP", 80, new Vector2(0f, 450f), new Vector2(1200f, 110f));
            UiFactory.Label(root, "COINS  " + SaveSystem.Coins, 44, new Vector2(700f, 450f), new Vector2(500f, 70f),
                TextAnchor.MiddleRight, UiFactory.AccentColor);
            UiFactory.Label(root, "Earn coins: 10 per star, 25 per memory shard", 26, new Vector2(-640f, 450f), new Vector2(600f, 50f),
                TextAnchor.MiddleLeft, new Color(0.7f, 0.8f, 0.95f));

            ShopItem[] items = ShopCatalog.Items;
            for (int i = 0; i < items.Length; i++)
            {
                ShopItem item = items[i];
                int column = i % 4;
                int row = i / 4;
                Vector2 position = new Vector2((column - 1.5f) * 440f, 265f - row * 235f);
                RectTransform card = UiFactory.Box(root, "Item_" + item.Id, position, new Vector2(415f, 215f), new Color(0.12f, 0.13f, 0.24f, 1f));

                UiFactory.Box(card, "Swatch", new Vector2(-160f, 55f), new Vector2(56f, 56f), item.Color);
                string kind = item.Kind == ShopKind.Gadget ? "GADGET" : item.Kind == ShopKind.Skin ? "SKIN" : "CLONE TRAIL";
                UiFactory.Label(card, kind, 18, new Vector2(40f, 80f), new Vector2(300f, 28f), TextAnchor.MiddleLeft, new Color(0.6f, 0.65f, 0.8f));
                UiFactory.Label(card, item.Name, 32, new Vector2(40f, 48f), new Vector2(300f, 44f), TextAnchor.MiddleLeft, Color.white);
                UiFactory.Label(card, item.Description, 20, new Vector2(0f, -5f), new Vector2(390f, 56f), TextAnchor.MiddleCenter,
                    new Color(0.8f, 0.85f, 0.95f));

                bool owned = SaveSystem.Owns(item.Id);
                bool equipped = (item.Kind == ShopKind.Skin && SaveSystem.Data.skin == item.Id) ||
                                (item.Kind == ShopKind.Trail && SaveSystem.Data.trail == item.Id) ||
                                (item.Kind == ShopKind.Gadget && owned);
                string label;
                if (equipped)
                {
                    label = item.Kind == ShopKind.Gadget ? "OWNED" : "EQUIPPED";
                }
                else if (owned)
                {
                    label = "EQUIP";
                }
                else
                {
                    label = "BUY  " + item.Price;
                }

                string id = item.Id;
                Button button = UiFactory.MakeButton(card, label, new Vector2(0f, -70f), new Vector2(360f, 60f), () => OnShopItem(id), 28);
                button.interactable = !equipped && (owned || SaveSystem.Coins >= item.Price);
            }

            UiFactory.MakeButton(root, "BACK", new Vector2(0f, -470f), new Vector2(400f, 90f), () => Show(_mainPanel));
            return root.gameObject;
        }

        private void OnShopItem(string id)
        {
            if (SaveSystem.Owns(id))
            {
                SaveSystem.Equip(id);
            }
            else if (SaveSystem.Buy(id))
            {
                Fx.Confetti(Vector3.zero);
            }

            // rebuild the menu so prices, coins and buttons are up to date
            Destroy(_shopPanel);
            Destroy(_mainPanel);
            _mainPanel = BuildMainPanel(_canvas);
            _shopPanel = BuildShopPanel(_canvas);
            Show(_shopPanel);
        }

        private static void LoadLevel(int index)
        {
            ScreenFader.Load(LevelCatalog.SceneName(index));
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
