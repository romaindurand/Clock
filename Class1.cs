using BepInEx;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Clock
{
    [BepInPlugin("fr.romaindurand.clock", "Clock", Version)]
    public class Plugin : BaseUnityPlugin
    {
        private const string Version = "1.0.14";

        private TMP_Text _clockText;
        private Image _clockIcon;
        private Sprite _sunSprite;
        private Sprite _moonSprite;

        private void Awake()
        {
            Logger.LogInfo($"Clock {Info.Metadata.Version} est chargé.");
        }

        private void Update()
        {
            if (EnvMan.instance == null)
                return;

            if (_clockText == null)
                CreateClockText();

            if (_clockText == null)
                return;

            float dayFraction = EnvMan.instance.GetDayFraction();
            _clockText.text = GameClock.FormatWorldTime(dayFraction);
            UpdateIcon(GameClock.IsWorldNight(dayFraction));
        }

        private void CreateClockText()
        {
            Hud hud = Hud.instance;
            if (hud == null || hud.m_statusEffectTemplate == null)
                return;

            TMP_Text template = hud.m_statusEffectTemplate.GetComponentInChildren<TMP_Text>(true);
            if (template == null || template.font == null)
                return;

            GameObject canvasObject = new GameObject("ClockCanvas", typeof(Canvas), typeof(CanvasScaler));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject clockObject = new GameObject("ClockText", typeof(RectTransform));
            clockObject.transform.SetParent(canvas.transform, false);
            _clockText = clockObject.AddComponent<TextMeshProUGUI>();
            _clockText.font = template.font;
            _clockText.fontSharedMaterial = template.fontSharedMaterial;
            _clockText.color = template.color;
            _clockText.fontStyle = template.fontStyle;
            _clockText.fontWeight = template.fontWeight;
            _clockText.fontSize = 28f;
            _clockText.alignment = TextAlignmentOptions.Center;

            RectTransform rect = _clockText.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -32f);
            rect.sizeDelta = new Vector2(240f, 36f);

            GameObject iconObject = new GameObject("ClockIcon", typeof(RectTransform));
            iconObject.transform.SetParent(rect, false);
            _clockIcon = iconObject.AddComponent<Image>();

            RectTransform iconRect = _clockIcon.rectTransform;
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = iconRect.anchorMin;
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.anchoredPosition = new Vector2(-50f, -1f);
            iconRect.sizeDelta = new Vector2(22f, 22f);
        }

        private void UpdateIcon(bool night)
        {
            if (_sunSprite == null)
                _sunSprite = CreateIconSprite(false);
            if (_moonSprite == null)
                _moonSprite = CreateIconSprite(true);

            Sprite sprite = night ? _moonSprite : _sunSprite;
            if (_clockIcon.sprite == sprite)
                return;

            _clockIcon.sprite = sprite;
            _clockIcon.color = night ? new Color(0.75f, 0.85f, 1f) : new Color(1f, 0.85f, 0.25f);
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
