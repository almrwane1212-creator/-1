using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SuqoorAlMaidan
{
    public class CombatFeedbackUI : MonoBehaviour
    {
        private Image damageOverlay;
        private Text crosshair;
        private HealthSystem playerHealth;
        private int lastHealth;

        private void Start()
        {
            BuildCrosshair();
            BuildDamageOverlay();
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player)
            {
                playerHealth = player.GetComponent<HealthSystem>();
                if (playerHealth)
                {
                    lastHealth = playerHealth.CurrentHealth;
                    playerHealth.onHealthChanged.AddListener(OnHealthChanged);
                }
            }
        }

        private void OnHealthChanged(int current, int maximum)
        {
            if (current < lastHealth) StartCoroutine(DamageFlash());
            lastHealth = current;
        }

        private IEnumerator DamageFlash()
        {
            if (!damageOverlay) yield break;
            damageOverlay.enabled = true;
            Color color = damageOverlay.color;
            color.a = 0.5f; damageOverlay.color = color;
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                elapsed += Time.unscaledDeltaTime;
                color.a = Mathf.Lerp(0.5f, 0f, elapsed / 0.3f); damageOverlay.color = color;
                yield return null;
            }
            damageOverlay.enabled = false;
        }

        private void BuildCrosshair()
        {
            GameObject obj = new GameObject("CombatCrosshair"); obj.transform.SetParent(transform, false);
            crosshair = obj.AddComponent<Text>(); crosshair.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); crosshair.text = "+"; crosshair.fontSize = 30; crosshair.color = Color.white; crosshair.alignment = TextAnchor.MiddleCenter;
            RectTransform rect = crosshair.rectTransform; rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.sizeDelta = new Vector2(55f, 55f); rect.anchoredPosition = Vector2.zero;
        }

        private void BuildDamageOverlay()
        {
            GameObject obj = new GameObject("DamageOverlay"); obj.transform.SetParent(transform, false);
            damageOverlay = obj.AddComponent<Image>(); damageOverlay.color = new Color(0.9f, 0.02f, 0.02f, 0f); damageOverlay.raycastTarget = false; damageOverlay.enabled = false;
            RectTransform rect = damageOverlay.rectTransform; rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            obj.transform.SetAsFirstSibling();
        }

        private void OnDestroy()
        {
            if (playerHealth) playerHealth.onHealthChanged.RemoveListener(OnHealthChanged);
        }
    }
}
