using UnityEngine;
using UnityEngine.SceneManagement;

namespace RewindHeist
{
    /// <summary>
    /// Handles one level: shows the level title and controls hint, counts the time,
    /// and when the exit is reached shows the result screen with stars and saves the progress.
    /// Keep this script on an object that is always active.
    /// </summary>
    public class LevelFlow : MonoBehaviour
    {
        [SerializeField] private TimeLoopManager _loopManager;
        [SerializeField] private int _levelIndex;
        [SerializeField] private float _parTime = 30f;
        [SerializeField] private int _parClones = 2;
        [SerializeField] private string _hint = string.Empty;

        private float _elapsed;
        private bool _done;

        /// <summary>True while the result screen is shown. The pause menu is disabled then.</summary>
        public static bool Finished { get; private set; }

        private void OnEnable()
        {
            ExitGate.LevelCompleted += ShowComplete;
        }

        private void OnDisable()
        {
            ExitGate.LevelCompleted -= ShowComplete;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            Finished = false;
            BuildLabels();
        }

        private void Update()
        {
            if (!_done)
            {
                _elapsed += Time.deltaTime;
            }
        }

        private void BuildLabels()
        {
            Canvas canvas = UiFactory.CreateCanvas("LevelLabels", 5);
            RectTransform root = UiFactory.Panel(canvas.transform, "Labels", Color.clear);
            root.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;

            UiFactory.Label(root, $"LEVEL {_levelIndex + 1}  -  {LevelCatalog.Names[_levelIndex]}", 36,
                new Vector2(0f, 480f), new Vector2(1200f, 60f), TextAnchor.MiddleCenter, UiFactory.AccentColor);

            if (!string.IsNullOrEmpty(_hint))
            {
                UiFactory.Label(root, _hint, 30, new Vector2(0f, -500f), new Vector2(1800f, 60f), TextAnchor.MiddleCenter,
                    new Color(0.75f, 0.8f, 0.9f));
            }
        }

        private void ShowComplete()
        {
            if (_done)
            {
                return;
            }

            _done = true;
            Finished = true;
            _loopManager.enabled = false;

            int clones = _loopManager.CloneCount;
            int stars = 1;
            if (_elapsed <= _parTime * 1.5f)
            {
                stars++;
            }

            if (_elapsed <= _parTime && clones <= _parClones)
            {
                stars++;
            }

            bool gadgetWasLocked = !SaveSystem.DoubleJumpUnlocked;
            float previousBest = SaveSystem.GetBestTime(_levelIndex);
            SaveSystem.RecordResult(_levelIndex, stars, _elapsed);
            bool newGadget = gadgetWasLocked && SaveSystem.DoubleJumpUnlocked;
            bool lastLevel = _levelIndex >= LevelCatalog.Count - 1;

            GameEvents.RaiseLevelWon();
            BuildResultScreen(stars, clones, previousBest, newGadget, lastLevel);
            Time.timeScale = 0f;
        }

        private void BuildResultScreen(int stars, int clones, float previousBest, bool newGadget, bool lastLevel)
        {
            Canvas canvas = UiFactory.CreateCanvas("ResultCanvas", 90);
            RectTransform root = UiFactory.Panel(canvas.transform, "Result", new Color(0f, 0f, 0f, 0.7f));

            UiFactory.Label(root, lastLevel ? "VAULT CRACKED!" : "LEVEL CLEAR", 100, new Vector2(0f, 360f), new Vector2(1400f, 140f),
                TextAnchor.MiddleCenter, UiFactory.AccentColor);
            UiFactory.StarRow(root, stars, new Vector2(0f, 220f), 80f, 170f);

            string best = previousBest > 0f && previousBest < _elapsed ? $"   BEST {previousBest:0.0}s" : "   NEW BEST!";
            UiFactory.Label(root, $"TIME {_elapsed:0.0}s{best}     CLONES {clones}", 44, new Vector2(0f, 100f), new Vector2(1600f, 70f));
            UiFactory.Label(root, $"3 stars: finish in {_parTime:0}s with {_parClones} clones or less", 30, new Vector2(0f, 40f),
                new Vector2(1600f, 50f), TextAnchor.MiddleCenter, new Color(0.7f, 0.75f, 0.85f));

            if (newGadget)
            {
                UiFactory.Label(root, "NEW GADGET: DOUBLE JUMP!  Press SPACE again in the air.", 40, new Vector2(0f, -30f),
                    new Vector2(1700f, 70f), TextAnchor.MiddleCenter, new Color(0.5f, 1f, 0.7f));
            }

            if (lastLevel)
            {
                UiFactory.Label(root, "You beat every level. Thanks for playing!", 40, new Vector2(0f, -30f), new Vector2(1700f, 70f));
            }
            else
            {
                UiFactory.MakeButton(root, "NEXT LEVEL", new Vector2(0f, -140f), new Vector2(560f, 100f), NextLevel);
            }

            UiFactory.MakeButton(root, "RESTART", new Vector2(-300f, -270f), new Vector2(520f, 100f), RestartLevel);
            UiFactory.MakeButton(root, "MAIN MENU", new Vector2(300f, -270f), new Vector2(520f, 100f), ToMenu);
        }

        private void NextLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(LevelCatalog.SceneName(_levelIndex + 1));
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
