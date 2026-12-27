using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace SuqoorAlMaidan
{
    public class MatchResultUI : MonoBehaviour
    {
        public bool IsShowing { get; private set; }
        private GameObject panel;
        private Text resultText;
        private Text statsText;

        private void Start()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (!canvas) canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            panel = new GameObject("ResultPanel"); panel.transform.SetParent(transform, false);
            Image background = panel.AddComponent<Image>(); background.color = new Color(0.015f, 0.03f, 0.06f, 0.96f);
            RectTransform panelRect = panel.GetComponent<RectTransform>(); panelRect.anchorMin = new Vector2(0.5f, 0.5f); panelRect.anchorMax = new Vector2(0.5f, 0.5f); panelRect.sizeDelta = new Vector2(760f, 600f);
            resultText = CreateText(panel.transform, "", 54, new Vector2(0f, 185f), new Vector2(700f, 100f));
            resultText.alignment = TextAnchor.MiddleCenter;
            statsText = CreateText(panel.transform, "", 28, new Vector2(0f, 70f), new Vector2(700f, 170f));
            statsText.alignment = TextAnchor.MiddleCenter;
            Button retry = CreateButton(panel.transform, "إعادة المرحلة", new Vector2(-150f, -175f));
            retry.onClick.AddListener(RetryMatch);
            Button menu = CreateButton(panel.transform, "القائمة الرئيسية", new Vector2(150f, -175f));
            menu.onClick.AddListener(ReturnToMenu);
            panel.SetActive(false);
            IsShowing = false;
        }

        public void ShowResult(bool victory, string message)
        {
            if (!panel) return;
            IsShowing = true;
            MatchStats stats = FindObjectOfType<MatchStats>();
            int kills = stats ? stats.eliminations : 0;
            int score = kills * 100 + (victory ? 500 : 0);
            string rank = score >= 800 ? "صقر أسطوري" : (score >= 400 ? "مقاتل محترف" : "متدرب");
            PlayerProgress progress = FindObjectOfType<PlayerProgress>();
            if (!progress)
            {
                GameObject progressObject = new GameObject("PlayerProgress");
                progress = progressObject.AddComponent<PlayerProgress>();
            }
            progress.RecordMatch(score, kills, victory);
            resultText.text = victory ? "انتصار" : "هزيمة";
            resultText.color = victory ? new Color(0.25f, 1f, 0.45f) : new Color(1f, 0.3f, 0.25f);
            statsText.text = message + $"\n\nالإقصاءات: {kills}\nالنقاط: {score}\nالرتبة: {rank}";
            panel.SetActive(true);
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        }

        private void RetryMatch()
        {
            Time.timeScale = 1f;
            SceneTransitionManager manager = FindObjectOfType<SceneTransitionManager>();
            if (manager) manager.ReloadCurrentScene();
            else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ReturnToMenu()
        {
            Time.timeScale = 1f;
            SceneTransitionManager manager = FindObjectOfType<SceneTransitionManager>();
            if (manager) manager.LoadMainMenu();
            else if (Application.CanStreamedLevelBeLoaded(SceneTransitionManager.MainMenuScene)) SceneManager.LoadScene(SceneTransitionManager.MainMenuScene);
        }

        private Text CreateText(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
        {
            GameObject obj = new GameObject("ResultText"); obj.transform.SetParent(parent, false);
            Text text = obj.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.text = value; text.fontSize = size; text.color = Color.white;
            RectTransform rect = text.rectTransform; rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            return text;
        }

        private Button CreateButton(Transform parent, string label, Vector2 position)
        {
            GameObject obj = new GameObject("ResultButton_" + label); obj.transform.SetParent(parent, false);
            Image image = obj.AddComponent<Image>(); image.color = new Color(0.12f, 0.35f, 0.5f, 1f);
            Button button = obj.AddComponent<Button>(); button.targetGraphic = image;
            RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = new Vector2(250f, 70f);
            Text text = CreateText(obj.transform, label, 25, Vector2.zero, new Vector2(250f, 70f)); text.alignment = TextAnchor.MiddleCenter;
            return button;
        }
    }
}
