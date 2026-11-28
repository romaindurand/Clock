using BepInEx;
using UnityEngine;
using UnityEngine.UI;

namespace Clock
{
    [BepInPlugin("fr.exemple.clock", "Clock", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private Text _clockText;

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
                _clockText.text = GameClock.Format(EnvMan.instance.GetDayFraction());
        }

        private void CreateClockText()
        {
            Transform minimapRoot = Minimap.instance.m_smallRoot.transform;
            _clockText = minimapRoot.Find("ClockText")?.GetComponent<Text>();
            if (_clockText != null)
                return;

            Text template = minimapRoot.GetComponentInChildren<Text>(true);
            if (template == null)
                return;

            _clockText = Instantiate(template, minimapRoot);
            _clockText.name = "ClockText";
            _clockText.alignment = TextAnchor.MiddleCenter;

            RectTransform rect = _clockText.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -8f);
            rect.sizeDelta = new Vector2(180f, 24f);
        }
    }
}
