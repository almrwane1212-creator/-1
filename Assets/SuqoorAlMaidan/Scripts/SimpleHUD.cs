using UnityEngine;
using UnityEngine.UI;

namespace SuqoorAlMaidan
{
    public class SimpleHUD : MonoBehaviour
    {
        public WeaponController weapon;
        public HealthSystem playerHealth;
        public PlayerInventory inventory;
        public MissionSystem mission;
        public MatchStats stats;
        private Text status;

        private void Start()
        {
            GameObject panel = new GameObject("HUD_Text");
            panel.transform.SetParent(transform, false);
            status = panel.AddComponent<Text>();
            status.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            status.fontSize = 22;
            status.color = Color.white;
            status.alignment = TextAnchor.UpperLeft;
            RectTransform rect = status.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f); rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f); rect.anchoredPosition = new Vector2(24f, -24f);
            rect.sizeDelta = new Vector2(700f, 150f);
        }

        private void Update()
        {
            if (!status || !weapon) return;
            if (!playerHealth) playerHealth = weapon.GetComponent<HealthSystem>();
            if (!inventory) inventory = weapon.GetComponent<PlayerInventory>();
            if (!mission) mission = FindObjectOfType<MissionSystem>();
            if (!stats) stats = FindObjectOfType<MatchStats>();
            string healthText = playerHealth ? $"الصحة: {playerHealth.CurrentHealth}/{playerHealth.maxHealth}\n" : "";
            string inventoryText = inventory ? $"الدرع: {playerHealth.armor}/{playerHealth.maxArmor} | حقائب الإسعاف: {inventory.medkits} (H)\n" : "";
            status.text = "صقور الميدان\n" +
                healthText +
                inventoryText +
                (mission ? $"الهدف: {mission.CurrentObjective}\n" : "") +
                (stats ? $"الوقت: {stats.GetFormattedTime()} | الإقصاءات: {stats.eliminations}\n" : "") +
                $"السلاح: {weapon.CurrentWeaponName} | 1/2/3 للتبديل\n" +
                $"الذخيرة: {weapon.AmmoInMagazine}/{weapon.ReserveAmmo}\n" +
                "WASD حركة | Shift ركض | Space قفز | RMB كاميرا | LMB إطلاق | R تلقيم";
        }
    }
}
