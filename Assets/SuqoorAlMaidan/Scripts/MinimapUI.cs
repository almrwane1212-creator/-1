using UnityEngine;
using UnityEngine.UI;

namespace SuqoorAlMaidan
{
    public class MinimapUI : MonoBehaviour
    {
        public int textureSize = 256;
        public float height = 35f;
        private Transform target;
        private Camera mapCamera;
        private RawImage mapImage;
        private Text compass;
        private RenderTexture texture;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
            BuildCamera();
            BuildUI();
        }

        private void LateUpdate()
        {
            if (!target || !mapCamera) return;
            mapCamera.transform.position = target.position + Vector3.up * height;
            mapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            if (compass)
            {
                float heading = target.eulerAngles.y;
                string[] directions = { "شمال", "شمال شرق", "شرق", "جنوب شرق", "جنوب", "جنوب غرب", "غرب", "شمال غرب" };
                int index = Mathf.RoundToInt(heading / 45f) % directions.Length;
                compass.text = "الاتجاه: " + directions[index];
            }
        }

        private void BuildCamera()
        {
            texture = new RenderTexture(textureSize, textureSize, 16, RenderTextureFormat.ARGB32);
            texture.name = "TrainingMinimapTexture";
            GameObject mapObject = new GameObject("MinimapCamera");
            mapCamera = mapObject.AddComponent<Camera>();
            mapCamera.orthographic = true; mapCamera.orthographicSize = 18f; mapCamera.clearFlags = CameraClearFlags.SolidColor; mapCamera.backgroundColor = new Color(0.08f, 0.12f, 0.16f, 1f); mapCamera.targetTexture = texture; mapCamera.cullingMask = ~0;
        }

        private void BuildUI()
        {
            Canvas canvas = GetComponent<Canvas>();
            if (!canvas) return;
            GameObject imageObject = new GameObject("Minimap"); imageObject.transform.SetParent(transform, false);
            mapImage = imageObject.AddComponent<RawImage>(); mapImage.texture = texture; mapImage.color = Color.white;
            RectTransform imageRect = mapImage.rectTransform; imageRect.anchorMin = new Vector2(1f, 1f); imageRect.anchorMax = new Vector2(1f, 1f); imageRect.pivot = new Vector2(1f, 1f); imageRect.anchoredPosition = new Vector2(-25f, -25f); imageRect.sizeDelta = new Vector2(190f, 190f);
            GameObject border = new GameObject("MinimapBorder"); border.transform.SetParent(imageObject.transform, false); Image borderImage = border.AddComponent<Image>(); borderImage.color = new Color(0.1f, 0.75f, 0.95f, 0.8f); borderImage.raycastTarget = false;
            RectTransform borderRect = border.GetComponent<RectTransform>(); borderRect.anchorMin = Vector2.zero; borderRect.anchorMax = Vector2.one; borderRect.offsetMin = new Vector2(-3f, -3f); borderRect.offsetMax = new Vector2(3f, 3f); border.transform.SetAsFirstSibling();
            compass = CreateText(canvas.transform, "الاتجاه: شمال", new Vector2(-120f, -235f));
        }

        private Text CreateText(Transform parent, string value, Vector2 position)
        {
            GameObject obj = new GameObject("Compass"); obj.transform.SetParent(parent, false); Text text = obj.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.text = value; text.fontSize = 20; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter;
            RectTransform rect = text.rectTransform; rect.anchorMin = new Vector2(1f, 1f); rect.anchorMax = new Vector2(1f, 1f); rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = new Vector2(260f, 50f); return text;
        }

        private void OnDestroy()
        {
            if (mapCamera) Destroy(mapCamera.gameObject);
            if (texture) texture.Release();
        }
    }
}
