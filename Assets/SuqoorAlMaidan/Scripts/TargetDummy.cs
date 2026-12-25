using UnityEngine;

namespace SuqoorAlMaidan
{
    public class TargetDummy : MonoBehaviour
    {
        public int maxHealth = 100;
        private int health;
        private Vector3 startPosition;

        private void Awake() { health = maxHealth; startPosition = transform.position; }

        public void TakeDamage(int amount)
        {
            health -= amount;
            if (health <= 0) gameObject.SetActive(false);
        }

        public void ResetTarget()
        {
            health = maxHealth;
            transform.position = startPosition;
            gameObject.SetActive(true);
        }
    }
}
