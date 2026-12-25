using UnityEngine;

namespace SuqoorAlMaidan
{
    public class PlayerInventory : MonoBehaviour
    {
        public int medkits = 1;
        public int maxMedkits = 5;
        public int armorPlates = 0;
        public int maxArmor = 100;
        public HealthSystem health;

        private void Awake()
        {
            if (!health) health = GetComponent<HealthSystem>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.F)) UseMedkit();
        }

        public void AddMedkit(int amount = 1) => medkits = Mathf.Clamp(medkits + amount, 0, maxMedkits);
        public void AddArmor(int amount) => armorPlates = Mathf.Clamp(armorPlates + amount, 0, maxArmor);

        public void UseMedkit()
        {
            if (medkits <= 0 || !health || health.IsDead || health.CurrentHealth >= health.maxHealth) return;
            medkits--;
            health.Heal(35);
        }
    }
}
