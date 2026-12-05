using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RewindHeist
{
    /// <summary>
    /// Builds simple UI from code (canvas, panels, labels, buttons, sliders).
    /// The canvas scales with the screen size, so the UI fits any resolution and aspect ratio.
    /// </summary>
    public static class UiFactory
    {
        public static readonly Color PanelColor = new Color(0.07f, 0.06f, 0.14f, 0.94f);
        public static readonly Color ButtonColor = new Color(0.16f, 0.5f, 0.55f, 1f);
        public static readonly Color ButtonHover = new Color(0.25f, 0.7f, 0.75f, 1f);
        public static readonly Color AccentColor = new Color(1f, 0.82f, 0.25f, 1f);
        public static readonly Color DimColor = new Color(0.3f, 0.3f, 0.38f, 1f);

        private static Font _font;

        public static Font DefaultFont
        {
            get
            {
                if (_font == null)
                {
                    _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }

                return _font;
            }
        }

        public static Canvas CreateCanvas(string canvasName, int sortingOrder)
        {
            GameObject go = new GameObject(canvasName, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            EnsureEventSystem();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
        }

        public static RectTransform Panel(Transform parent, string panelName, Color color)
        {
            GameObject go = new GameObject(panelName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return rect;
        }

        public static RectTransform Box(Transform parent, string boxName, Vector2 position, Vector2 size, Color color)
        {
            GameObject go = new GameObject(boxName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            Place(rect, position, size);
            go.GetComponent<Image>().color = color;
            return rect;
        }

        public static Text Label(Transform parent, string text, int fontSize, Vector2 position, Vector2 size,
            TextAnchor anchor = TextAnchor.MiddleCenter, Color? color = null)
        {
            GameObject go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), position, size);

            Text label = go.GetComponent<Text>();
            label.font = DefaultFont;
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = anchor;
            label.color = color ?? Color.white;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        public static Button MakeButton(Transform parent, string text, Vector2 position, Vector2 size, UnityAction onClick,
            int fontSize = 40)
        {
            GameObject go = new GameObject("Button_" + text, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), position, size);

            Image image = go.GetComponent<Image>();
            image.color = Color.white;

            Button button = go.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = ButtonColor;
            colors.highlightedColor = ButtonHover;
            colors.pressedColor = AccentColor;
            colors.selectedColor = ButtonColor;
            colors.disabledColor = DimColor;
            colors.fadeDuration = 0.05f;
            button.colors = colors;

            button.onClick.AddListener(() => AudioManager.Play(Sfx.Click));
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            Label(go.transform, text, fontSize, Vector2.zero, size);
            return button;
        }

        public static void SetButtonText(Button button, string text)
        {
            Text label = button.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = text;
            }
        }

        public static Slider MakeSlider(Transform parent, Vector2 position, Vector2 size, float value,
            UnityAction<float> onChanged)
        {
            GameObject root = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            Place(root.GetComponent<RectTransform>(), position, size);

            RectTransform background = Box(root.transform, "Background", Vector2.zero, Vector2.zero, DimColor);
            background.anchorMin = new Vector2(0f, 0.3f);
            background.anchorMax = new Vector2(1f, 0.7f);
            background.offsetMin = Vector2.zero;
            background.offsetMax = Vector2.zero;

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(root.transform, false);
            RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0f, 0.3f);
            fillAreaRect.anchorMax = new Vector2(1f, 0.7f);
            fillAreaRect.offsetMin = Vector2.zero;
            fillAreaRect.offsetMax = Vector2.zero;

            RectTransform fill = Box(fillArea.transform, "Fill", Vector2.zero, Vector2.zero, ButtonHover);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;

            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(root.transform, false);
            RectTransform handleAreaRect = handleArea.GetComponent<RectTransform>();
            handleAreaRect.anchorMin = Vector2.zero;
            handleAreaRect.anchorMax = Vector2.one;
            handleAreaRect.offsetMin = new Vector2(15f, 0f);
            handleAreaRect.offsetMax = new Vector2(-15f, 0f);

            RectTransform handle = Box(handleArea.transform, "Handle", Vector2.zero, new Vector2(30f, 0f), AccentColor);
            handle.anchorMin = new Vector2(0f, 0f);
            handle.anchorMax = new Vector2(0f, 1f);
            handle.sizeDelta = new Vector2(30f, 0f);

            Slider slider = root.GetComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;
            if (onChanged != null)
            {
                slider.onValueChanged.AddListener(onChanged);
            }

            return slider;
        }

        /// <summary>Draws a row of three star icons (gold for earned, dark for missing).</summary>
        public static void StarRow(Transform parent, int stars, Vector2 position, float starSize, float spacing)
        {
            for (int i = 0; i < 3; i++)
            {
                RectTransform star = Box(parent, "Star" + i,
                    position + new Vector2((i - 1) * spacing, 0f),
                    new Vector2(starSize, starSize),
                    i < stars ? AccentColor : DimColor);
                star.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
        }

        private static void Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}
