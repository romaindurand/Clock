using BepInEx;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Clock
{
    [BepInPlugin("fr.exemple.clock", "Clock", "1.0.7")]
    public class Plugin : BaseUnityPlugin
    {
        private TMP_Text _clockText;
        private Image _clockIcon;
        private GameObject _overlayCanvas;
        private bool? _clockNoMap;
        private bool? _iconNight;
        private Sprite _sunSprite;
        private Sprite _moonSprite;
        private bool _loggedMapState;

        private void Awake()
        {
            Logger.LogInfo("Clock 1.0.7 est chargé.");
        }

        private void Update()
        {
            if (EnvMan.instance == null)
                return;

            bool noMap = Game.m_noMap;
            if (!_loggedMapState && Minimap.instance != null)
            {
                GameObject root = Minimap.instance.m_smallRoot;
                Logger.LogInfo($"Clock diagnostics: noMap={noMap}, mode={(int)Minimap.instance.m_mode}, rootActive={root != null && root.activeInHierarchy}.");
                _loggedMapState = true;
            }

            if (_clockText != null && _clockNoMap != noMap)
                ClearClockText();

            if (_clockText == null)
                CreateClockText(noMap);

            if (_clockText != null)
            {
                float dayFraction = EnvMan.instance.GetDayFraction();
                _clockText.text = GameClock.FormatWorldTime(dayFraction);
                UpdateIcon(GameClock.IsWorldNight(dayFraction));
            }
        }

        private void ClearClockText()
        {
            if (_overlayCanvas != null)
                Destroy(_overlayCanvas);
            else if (_clockText != null)
                Destroy(_clockText.gameObject);

            _clockText = null;
            _clockIcon = null;
            _overlayCanvas = null;
            _clockNoMap = null;
            _iconNight = null;
        }

        private void CreateClockText(bool noMap)
        {
            TextMeshProUGUI template = null;
            foreach (TextMeshProUGUI text in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
            {
                if (text.font != null)
                {
                    template = text;
                    break;
                }
            }

            if (template == null)
                return;

            bool belowMinimap = !noMap && Minimap.instance != null &&
                                Minimap.instance.m_smallRoot != null &&
                                Minimap.instance.m_smallRoot.activeInHierarchy;
            Transform clockParent;
            if (belowMinimap)
            {
                clockParent = Minimap.instance.m_smallRoot.transform;
                _clockText = clockParent.Find("ClockText")?.GetComponent<TMP_Text>();
                if (_clockText != null)
                    return;

                TextMeshProUGUI minimapTemplate = Minimap.instance.m_smallRoot.GetComponentInChildren<TextMeshProUGUI>(true);
                if (minimapTemplate != null)
                    template = minimapTemplate;
            }
            else
            {
                GameObject canvasObject = new GameObject("ClockCanvas", typeof(Canvas), typeof(CanvasScaler));
                Canvas canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;

                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);

                clockParent = canvas.transform;
                _overlayCanvas = canvasObject;
            }

            GameObject clockObject = new GameObject("ClockText", typeof(RectTransform));
            clockObject.transform.SetParent(clockParent, false);
            _clockText = clockObject.AddComponent<TextMeshProUGUI>();
            _clockText.font = template.font;
            _clockText.fontSharedMaterial = template.fontSharedMaterial;
            _clockText.color = template.color;
            _clockText.fontSize = 28f;
            _clockText.alignment = TextAlignmentOptions.Center;

            RectTransform rect = _clockText.rectTransform;
            rect.anchorMin = belowMinimap ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = belowMinimap ? new Vector2(0f, -8f) : new Vector2(0f, -32f);
            rect.sizeDelta = belowMinimap ? new Vector2(180f, 24f) : new Vector2(240f, 36f);

            GameObject iconObject = new GameObject("ClockIcon", typeof(RectTransform));
            iconObject.transform.SetParent(clockParent, false);
            _clockIcon = iconObject.AddComponent<Image>();

            RectTransform iconRect = _clockIcon.rectTransform;
            iconRect.anchorMin = rect.anchorMin;
            iconRect.anchorMax = rect.anchorMax;
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.anchoredPosition = rect.anchoredPosition + new Vector2(-45f, -21f);
            iconRect.sizeDelta = new Vector2(22f, 22f);

            _clockNoMap = noMap;
            Logger.LogInfo(belowMinimap ? "Clock UI created below minimap." : "Clock UI created on overlay canvas (NoMap world).");
        }

        private void UpdateIcon(bool night)
        {
            if (_clockIcon == null || _iconNight == night)
                return;

            if (_sunSprite == null)
                _sunSprite = CreateIconSprite(false);
            if (_moonSprite == null)
                _moonSprite = CreateIconSprite(true);

            _clockIcon.sprite = night ? _moonSprite : _sunSprite;
            _clockIcon.color = night ? new Color(0.75f, 0.85f, 1f) : new Color(1f, 0.85f, 0.25f);
            _iconNight = night;
        }

        private static Sprite CreateIconSprite(bool moon)
        {
            const int size = 64;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - 31.5f;
                    float dy = y - 31.5f;
                    float distanceSquared = dx * dx + dy * dy;
                    bool visible;
                    if (moon)
                    {
                        visible = distanceSquared <= 576f;
                        float cutoutX = x - 41.5f;
                        visible &= cutoutX * cutoutX + dy * dy > 400f;
                    }
                    else
                    {
                        visible = distanceSquared <= 324f;
                        float absoluteX = Mathf.Abs(dx);
                        float absoluteY = Mathf.Abs(dy);
                        bool cardinalRay = (absoluteX <= 2f || absoluteY <= 2f) && distanceSquared <= 729f;
                        bool diagonalRay = Mathf.Abs(absoluteX - absoluteY) <= 2f && distanceSquared <= 576f;
                        visible |= cardinalRay || diagonalRay;
                    }

                    texture.SetPixel(x, y, visible ? Color.white : Color.clear);
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
