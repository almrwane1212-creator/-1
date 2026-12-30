using UnityEngine;
using UnityEngine.UI;

namespace SuqoorAlMaidan
{
    public class MobileControls : MonoBehaviour
    {
        public bool forceVisibleInEditor;
        private Font font;

        private void Start()
        {
            if (!forceVisibleInEditor && !Application.isMobilePlatform) return;
            if (PlayerPrefs.GetInt("SAM_MobileControls", 1) == 0) return;
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            CreateButton("▲", new Vector2(145f, 205f), new Vector2(90f, 75f), MobileButtonAction.Up);
            CreateButton("▼", new Vector2(145f, 55f), new Vector2(90f, 75f), MobileButtonAction.Down);
            CreateButton("◀", new Vector2(50f, 130f), new Vector2(90f, 75f), MobileButtonAction.Left);
            CreateButton("▶", new Vector2(240f, 130f), new Vector2(90f, 75f), MobileButtonAction.Right);
            CreateButton("إطلاق", new Vector2(-150f, 145f), new Vector2(180f, 90f), MobileButtonAction.Fire);
            CreateButton("قفز", new Vector2(-75f, 45f), new Vector2(130f, 70f), MobileButtonAction.Jump);
            CreateButton("ركض", new Vector2(-225f, 45f), new Vector2(130f, 70f), MobileButtonAction.Sprint);
            CreateButton("تلقيم", new Vector2(-75f, -45f), new Vector2(130f, 60f), MobileButtonAction.Reload);
            CreateButton("1", new Vector2(-300f, 255f), new Vector2(60f, 55f), MobileButtonAction.Weapon1);
            CreateButton("2", new Vector2(-230f, 255f), new Vector2(60f, 55f), MobileButtonAction.Weapon2);
            CreateButton("3", new Vector2(-160f, 255f), new Vector2(60f, 55f), MobileButtonAction.Weapon3);
            CreateButton("ركوب", new Vector2(-225f, -45f), new Vector2(130f, 60f), MobileButtonAction.Vehicle);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) MobileInputBridge.Reset();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) MobileInputBridge.Reset();
        }

        private void CreateButton(string label, Vector2 position, Vector2 size, MobileButtonAction action)
        {
            GameObject obj = new GameObject("Touch_" + label); obj.transform.SetParent(transform, false);
            Image image = obj.AddComponent<Image>(); image.color = new Color(0.05f, 0.16f, 0.25f, 0.62f);
            MobileTouchButton touch = obj.AddComponent<MobileTouchButton>(); touch.action = action;
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = action == MobileButtonAction.Up || action == MobileButtonAction.Down || action == MobileButtonAction.Left || action == MobileButtonAction.Right ? new Vector2(0f, 0f) : new Vector2(1f, 0f);
            rect.anchorMax = rect.anchorMin; rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = size;
            GameObject textObject = new GameObject("Label"); textObject.transform.SetParent(obj.transform, false);
            Text text = textObject.AddComponent<Text>(); text.font = font; text.text = label; text.fontSize = 24; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter;
            RectTransform textRect = text.rectTransform; textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one; textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
        }
    }
}
