using UnityEngine;
using UnityEngine.Events;

namespace SuqoorAlMaidan
{
    public class HealthSystem : MonoBehaviour
    {
        public int maxHealth = 100;
        public int maxArmor = 100;
        public int armor;
        public int CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }
        public UnityEvent onDeath;
        public UnityEvent<int, int> onHealthChanged;

        private void Awake()
        {
            maxHealth = Mathf.Max(1, maxHealth);
            maxArmor = Mathf.Max(0, maxArmor);
            armor = Mathf.Clamp(armor, 0, maxArmor);
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead || amount <= 0) return;
            int absorbed = Mathf.Min(armor, Mathf.CeilToInt(amount * 0.6f));
            armor = Mathf.Max(0, armor - absorbed);
            amount = Mathf.Max(0, amount - absorbed);
            AudioFeedback.PlayDamage();
            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            onHealthChanged?.Invoke(CurrentHealth, maxHealth);
            if (CurrentHealth == 0) Die();
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0) return;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            onHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void AddArmor(int amount)
        {
            if (IsDead || amount <= 0) return;
            armor = Mathf.Clamp(armor + amount, 0, maxArmor);
        }

        private void Die()
        {
            IsDead = true;
            onDeath?.Invoke();
        }
    }
}
