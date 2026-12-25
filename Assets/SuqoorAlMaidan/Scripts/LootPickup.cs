using UnityEngine;

namespace SuqoorAlMaidan
{
    public enum LootType { Ammo, Medkit, Armor }

    public class LootPickup : MonoBehaviour
    {
        public LootType lootType = LootType.Ammo;
        public int amount = 25;

        private void Awake() => amount = Mathf.Max(0, amount);

        private void OnTriggerEnter(Collider other)
        {
            WeaponController weapon = other.GetComponentInParent<WeaponController>();
            HealthSystem health = other.GetComponentInParent<HealthSystem>();
            PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
            if (lootType == LootType.Ammo && weapon) { weapon.AddAmmo(amount); AudioFeedback.PlayPickup(); Destroy(gameObject); }
            else if (lootType == LootType.Medkit && inventory && inventory.medkits < inventory.maxMedkits) { inventory.AddMedkit(1); AudioFeedback.PlayPickup(); Destroy(gameObject); }
            else if (lootType == LootType.Armor && inventory && health && amount > 0 && health.armor < health.maxArmor) { health.AddArmor(amount); inventory.AddArmor(amount); AudioFeedback.PlayPickup(); Destroy(gameObject); }
        }
    }
}
