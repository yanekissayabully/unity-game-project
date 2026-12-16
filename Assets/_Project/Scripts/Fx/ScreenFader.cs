using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RewindHeist
{
    /// <summary>
    /// Fades the screen to black, loads a scene and fades back in.
    /// It lives through scene changes and starts itself, no scene setup needed.
    /// </summary>
    public class ScreenFader : MonoBehaviour
    {
        private const float FadeTime = 0.25f;

        private static ScreenFader _instance;

        private Image _image;
        private float _alpha = 1f;
        private float _target;
        private string _pendingScene;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            GameObject go = new GameObject("ScreenFader", typeof(Canvas));
            DontDestroyOnLoad(go);
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;

            GameObject imageObject = new GameObject("Black", typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(go.transform, false);
            RectTransform rect = imageObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _instance = go.AddComponent<ScreenFader>();
            _instance._image = imageObject.GetComponent<Image>();
            _instance._image.color = Color.black;
        }

        /// <summary>Loads a scene with a fade. Falls back to a normal load if the fader is missing.</summary>
        public static void Load(string sceneName)
        {
            if (_instance == null)
            {
                SceneManager.LoadScene(sceneName);
                return;
            }

            _instance._pendingScene = sceneName;
            _instance._target = 1f;
        }

        public static void Reload()
        {
            Load(SceneManager.GetActiveScene().name);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _alpha = 1f;
            _target = 0f;
        }

        private void Update()
        {
            _alpha = Mathf.MoveTowards(_alpha, _target, Time.unscaledDeltaTime / FadeTime);
            _image.color = new Color(0f, 0f, 0f, _alpha);
            _image.raycastTarget = _alpha > 0.5f;

            if (_pendingScene != null && _alpha >= 1f)
            {
                string scene = _pendingScene;
                _pendingScene = null;
                SceneManager.LoadScene(scene);
            }
        }
    }
}
