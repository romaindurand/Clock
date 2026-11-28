using BepInEx;
using UnityEngine;
using TMPro;

namespace Clock
{
    [BepInPlugin("fr.exemple.clock", "Clock", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private TMP_Text _clockText;

        private void Awake()
        {
            Logger.LogInfo("Clock est chargé !");
        }

        private void Update()
        {
            if (Minimap.instance == null || EnvMan.instance == null)
                return;

            if (_clockText == null)
                CreateClockText();

            if (_clockText != null)
                _clockText.text = GameClock.FormatWorldTime(EnvMan.instance.GetDayFraction());
        }

        private void CreateClockText()
        {
            GameObject minimapRoot = Minimap.instance.m_smallRoot;
            if (minimapRoot == null)
                return;

            Transform minimapTransform = minimapRoot.transform;
            _clockText = minimapTransform.Find("ClockText")?.GetComponent<TMP_Text>();
            if (_clockText != null)
                return;

            TMP_Text template = minimapRoot.GetComponentInChildren<TMP_Text>(true);
            GameObject clockObject = new GameObject("ClockText", typeof(RectTransform));
            clockObject.transform.SetParent(minimapTransform, false);
            _clockText = clockObject.AddComponent<TextMeshProUGUI>();

            if (template != null)
            {
                _clockText.font = template.font;
                _clockText.fontSharedMaterial = template.fontSharedMaterial;
                _clockText.fontSize = template.fontSize;
                _clockText.color = template.color;
            }

            _clockText.alignment = TextAlignmentOptions.Center;

            RectTransform rect = _clockText.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -8f);
            rect.sizeDelta = new Vector2(180f, 24f);
        }
    }
}
