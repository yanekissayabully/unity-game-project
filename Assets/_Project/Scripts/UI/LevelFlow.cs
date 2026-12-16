using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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

            StartCoroutine(IntroCard(canvas.transform));

            if (!string.IsNullOrEmpty(_hint))
            {
                UiFactory.Label(root, _hint, 30, new Vector2(0f, -500f), new Vector2(1800f, 60f), TextAnchor.MiddleCenter,
                    new Color(0.75f, 0.8f, 0.9f));
            }
        }

        /// <summary>Big title card in the middle of the screen: slides in, stays a moment, fades out.</summary>
        private IEnumerator IntroCard(Transform canvasTransform)
        {
            RectTransform card = UiFactory.Panel(canvasTransform, "IntroCard", Color.clear);
            card.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            CanvasGroup group = card.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;

            Text number = UiFactory.Label(card, $"LEVEL {_levelIndex + 1}", 150, new Vector2(0f, 110f), new Vector2(1400f, 200f),
                TextAnchor.MiddleCenter, UiFactory.AccentColor);
            number.fontStyle = FontStyle.Bold;
            UiFactory.Label(card, LevelCatalog.Names[_levelIndex], 80, new Vector2(0f, -20f), new Vector2(1400f, 120f),
                TextAnchor.MiddleCenter, Color.white);

            if (LevelCatalog.HasShard[_levelIndex])
            {
                UiFactory.Label(card, SaveSystem.HasShard(_levelIndex) ? "MEMORY SHARD: FOUND" : "A MEMORY SHARD IS HIDDEN HERE", 34,
                    new Vector2(0f, -110f), new Vector2(1400f, 60f), TextAnchor.MiddleCenter, new Color(0.4f, 1f, 0.95f));
            }

            float t = 0f;
            while (t < 2.2f)
            {
                t += Time.unscaledDeltaTime;
                float fadeIn = Mathf.Clamp01(t / 0.35f);
                float fadeOut = Mathf.Clamp01((2.2f - t) / 0.5f);
                group.alpha = Mathf.Min(fadeIn, fadeOut);
                float slide = (1f - Mathf.SmoothStep(0f, 1f, fadeIn)) * -80f;
                card.anchoredPosition = new Vector2(slide, 0f);
                yield return null;
            }

            Destroy(card.gameObject);
        }

        private IEnumerator PopIn(RectTransform root)
        {
            CanvasGroup group = root.gameObject.AddComponent<CanvasGroup>();
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / 0.35f);
                float eased = 1f + 2.2f * Mathf.Pow(k - 1f, 3f) + 1.2f * Mathf.Pow(k - 1f, 2f);
                root.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, eased);
                group.alpha = k;
                yield return null;
            }

            root.localScale = Vector3.one;
            group.alpha = 1f;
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

            Shard shard = FindAnyObjectByType<Shard>();
            bool hasShard = shard != null;
            bool shardFound = hasShard && shard.IsCollected;
            if (shardFound)
            {
                SaveSystem.RecordShard(_levelIndex);
            }

            bool lastLevel = _levelIndex >= LevelCatalog.Count - 1;

            ExitGate gate = FindAnyObjectByType<ExitGate>();
            if (gate != null)
            {
                Fx.Confetti(gate.transform.position);
            }

            GameEvents.RaiseLevelWon();
            BuildResultScreen(stars, clones, previousBest, newGadget, lastLevel, hasShard, shardFound);
            Time.timeScale = 0f;
        }

        private void BuildResultScreen(int stars, int clones, float previousBest, bool newGadget, bool lastLevel, bool hasShard, bool shardFound)
        {
            Canvas canvas = UiFactory.CreateCanvas("ResultCanvas", 90);
            RectTransform root = UiFactory.Panel(canvas.transform, "Result", new Color(0f, 0f, 0f, 0.7f));
            StartCoroutine(PopIn(root));

            UiFactory.Label(root, lastLevel ? "VAULT CRACKED!" : "LEVEL CLEAR", 100, new Vector2(0f, 360f), new Vector2(1400f, 140f),
                TextAnchor.MiddleCenter, UiFactory.AccentColor);
            UiFactory.StarRow(root, stars, new Vector2(0f, 220f), 80f, 170f);

            string best = previousBest > 0f && previousBest < _elapsed ? $"   BEST {previousBest:0.0}s" : "   NEW BEST!";
            UiFactory.Label(root, $"TIME {_elapsed:0.0}s{best}     CLONES {clones}", 44, new Vector2(0f, 100f), new Vector2(1600f, 70f));
            UiFactory.Label(root, $"3 stars: finish in {_parTime:0}s with {_parClones} clones or less", 30, new Vector2(0f, 40f),
                new Vector2(1600f, 50f), TextAnchor.MiddleCenter, new Color(0.7f, 0.75f, 0.85f));

            if (hasShard)
            {
                UiFactory.Label(root, shardFound ? "MEMORY SHARD FOUND!" : "You missed the hidden memory shard", 34,
                    new Vector2(0f, -85f), new Vector2(1700f, 50f), TextAnchor.MiddleCenter,
                    shardFound ? new Color(0.4f, 1f, 0.95f) : new Color(0.6f, 0.65f, 0.75f));
            }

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
            ScreenFader.Load(LevelCatalog.SceneName(_levelIndex + 1));
        }

        private void RestartLevel()
        {
            ScreenFader.Reload();
        }

        private void ToMenu()
        {
            ScreenFader.Load(LevelCatalog.MenuScene);
        }
    }
}
