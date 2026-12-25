using UnityEngine;
using UnityEngine.UI;

namespace SuqoorAlMaidan
{
    public class GameSettingsController : MonoBehaviour
    {
        private GameObject panel;
        private MobilePerformanceSettings performance;
        private Text qualityLabel;
        private Text mobileLabel;

        private void Start()
        {
            performance = GetComponent<MobilePerformanceSettings>();
            BuildPanel();
            ApplySavedSettings();
        }

        public void TogglePanel()
        {
            if (panel) panel.SetActive(!panel.activeSelf);
        }

        private void BuildPanel()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (!canvas) { canvas = gameObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; }
            if (!GetComponent<GraphicRaycaster>()) gameObject.AddComponent<GraphicRaycaster>();
            panel = new GameObject("SettingsPanel"); panel.transform.SetParent(transform, false);
            Image background = panel.AddComponent<Image>(); background.color = new Color(0.02f, 0.05f, 0.09f, 0.98f);
            RectTransform rect = panel.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.sizeDelta = new Vector2(700f, 560f);
            CreateText(panel.transform, "الإعدادات", 46, new Vector2(0f, 215f), new Vector2(600f, 70f));
            qualityLabel = CreateText(panel.transform, "جودة الرسومات", 26, new Vector2(0f, 145f), new Vector2(600f, 50f));
            CreateButton(panel.transform, "منخفضة", new Vector2(-190f, 80f), () => SetQuality(MobilePerformanceSettings.QualityPreset.Low));
            CreateButton(panel.transform, "متوسطة", new Vector2(0f, 80f), () => SetQuality(MobilePerformanceSettings.QualityPreset.Medium));
            CreateButton(panel.transform, "عالية", new Vector2(190f, 80f), () => SetQuality(MobilePerformanceSettings.QualityPreset.High));
            CreateText(panel.transform, "الصوت", 26, new Vector2(0f, 5f), new Vector2(600f, 45f));
            Slider slider = CreateSlider(panel.transform, new Vector2(0f, -55f)); slider.value = PlayerPrefs.GetFloat("SAM_Volume", 1f); slider.onValueChanged.AddListener(SetVolume);
            mobileLabel = CreateText(panel.transform, "", 23, new Vector2(0f, -135f), new Vector2(600f, 55f));
            CreateButton(panel.transform, "تبديل أزرار الهاتف", new Vector2(0f, -205f), ToggleMobileControls);
            CreateButton(panel.transform, "إغلاق", new Vector2(0f, -275f), TogglePanel);
            panel.SetActive(false);
        }

        private void ApplySavedSettings()
        {
            SetVolume(PlayerPrefs.GetFloat("SAM_Volume", 1f));
            if (performance) performance.ApplyPreset((MobilePerformanceSettings.QualityPreset)PlayerPrefs.GetInt("SAM_Quality", (int)MobilePerformanceSettings.QualityPreset.Medium));
            UpdateMobileLabel();
        }

        private void SetQuality(MobilePerformanceSettings.QualityPreset preset)
        {
            if (performance) performance.ApplyPreset(preset);
            PlayerPrefs.SetInt("SAM_Quality", (int)preset); PlayerPrefs.Save();
            if (qualityLabel) qualityLabel.text = "جودة الرسومات: " + preset;
        }

        private void SetVolume(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("SAM_Volume", value); PlayerPrefs.Save();
        }

        private void ToggleMobileControls()
        {
            int value = PlayerPrefs.GetInt("SAM_MobileControls", 1) == 1 ? 0 : 1;
            PlayerPrefs.SetInt("SAM_MobileControls", value); PlayerPrefs.Save(); UpdateMobileLabel();
        }

        private void UpdateMobileLabel()
        {
            if (mobileLabel) mobileLabel.text = "أزرار الهاتف: " + (PlayerPrefs.GetInt("SAM_MobileControls", 1) == 1 ? "مفعلة" : "متوقفة");
        }

        private Text CreateText(Transform parent, string value, int size, Vector2 pos, Vector2 dim)
        {
            GameObject obj = new GameObject("SettingsText"); obj.transform.SetParent(parent, false); Text text = obj.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.text = value; text.fontSize = size; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter;
            RectTransform r = text.rectTransform; r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = pos; r.sizeDelta = dim; return text;
        }

        private Button CreateButton(Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction action)
        {
            GameObject obj = new GameObject("SettingsButton_" + label); obj.transform.SetParent(parent, false); Image image = obj.AddComponent<Image>(); image.color = new Color(0.1f, 0.3f, 0.45f, 1f); Button button = obj.AddComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
            RectTransform r = obj.GetComponent<RectTransform>(); r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = pos; r.sizeDelta = new Vector2(170f, 58f); Text text = CreateText(obj.transform, label, 21, Vector2.zero, new Vector2(170f, 58f)); return button;
        }

        private Slider CreateSlider(Transform parent, Vector2 pos)
        {
            GameObject obj = new GameObject("VolumeSlider"); obj.transform.SetParent(parent, false); Slider slider = obj.AddComponent<Slider>(); RectTransform r = obj.GetComponent<RectTransform>(); r.anchorMin = new Vector2(0.5f, 0.5f); r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = pos; r.sizeDelta = new Vector2(430f, 35f);
            GameObject backgroundObject = new GameObject("Background"); backgroundObject.transform.SetParent(obj.transform, false); Image background = backgroundObject.AddComponent<Image>(); background.color = new Color(0.15f, 0.2f, 0.25f, 1f); RectTransform backgroundRect = background.rectTransform; backgroundRect.anchorMin = Vector2.zero; backgroundRect.anchorMax = Vector2.one; backgroundRect.offsetMin = Vector2.zero; backgroundRect.offsetMax = Vector2.zero;
            GameObject handleObject = new GameObject("Handle"); handleObject.transform.SetParent(obj.transform, false); Image handle = handleObject.AddComponent<Image>(); handle.color = new Color(0.3f, 0.75f, 1f, 1f); RectTransform handleRect = handle.rectTransform; handleRect.sizeDelta = new Vector2(35f, 35f);
            slider.targetGraphic = handle; slider.handleRect = handleRect; slider.direction = Slider.Direction.LeftToRight; slider.minValue = 0f; slider.maxValue = 1f;
            return slider;
        }
    }
}
