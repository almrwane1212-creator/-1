using UnityEngine;

namespace SuqoorAlMaidan
{
    public class AmmoPickup : MonoBehaviour
    {
        public int amount = 24;

        private void Awake() => amount = Mathf.Max(0, amount);

        private void OnTriggerEnter(Collider other)
        {
            WeaponController weapon = other.GetComponentInParent<WeaponController>();
            if (!weapon) weapon = other.GetComponentInChildren<WeaponController>();
            if (weapon && amount > 0)
            {
                weapon.AddAmmo(amount);
                Destroy(gameObject);
            }
        }
    }
}
