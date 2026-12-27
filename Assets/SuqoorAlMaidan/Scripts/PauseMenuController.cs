using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace SuqoorAlMaidan
{
    public class PauseMenuController : MonoBehaviour
    {
        private GameObject panel;
        private bool paused;

        private void Start()
        {
            paused = false;
            Time.timeScale = 1f;
            BuildPanel();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void Update()
        {
            MatchResultUI result = FindObjectOfType<MatchResultUI>();
            if (Input.GetKeyDown(KeyCode.Escape) && (!result || !result.IsShowing)) TogglePause();
        }

        public void TogglePause()
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            if (panel) panel.SetActive(paused);
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = paused;
        }

        public void Resume() { if (paused) TogglePause(); }
        public void Restart() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
        public void MainMenu()
        {
            Time.timeScale = 1f;
            SceneTransitionManager manager = FindObjectOfType<SceneTransitionManager>();
            if (manager) manager.LoadMainMenu();
        }

        private void BuildPanel()
        {
            GameObject canvasObject = new GameObject("PauseCanvas"); canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();
            panel = new GameObject("PausePanel"); panel.transform.SetParent(canvasObject.transform, false);
            Image background = panel.AddComponent<Image>(); background.color = new Color(0.015f, 0.035f, 0.07f, 0.96f);
            RectTransform rect = panel.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.sizeDelta = new Vector2(620f, 520f);
            CreateText(panel.transform, "اللعبة متوقفة", 46, new Vector2(0f, 170f), new Vector2(550f, 75f));
            CreateButton(panel.transform, "متابعة", new Vector2(0f, 70f), Resume);
            CreateButton(panel.transform, "إعادة المرحلة", new Vector2(0f, -20f), Restart);
            CreateButton(panel.transform, "القائمة الرئيسية", new Vector2(0f, -110f), MainMenu);
            panel.SetActive(false);
        }

        private void CreateText(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
        {
            GameObject obj = new GameObject("PauseText"); obj.transform.SetParent(parent, false); Text text = obj.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.text = value; text.fontSize = size; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter;
            RectTransform rect = text.rectTransform; rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
        }

        private void CreateButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
        {
            GameObject obj = new GameObject("PauseButton_" + label); obj.transform.SetParent(parent, false); Image image = obj.AddComponent<Image>(); image.color = new Color(0.1f, 0.3f, 0.46f, 1f); Button button = obj.AddComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
            RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = new Vector2(360f, 68f); CreateText(obj.transform, label, 26, Vector2.zero, new Vector2(360f, 68f));
        }
    }
}
