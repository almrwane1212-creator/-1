using UnityEngine;

namespace SuqoorAlMaidan
{
    public class SafeZoneController : MonoBehaviour
    {
        public float startRadius = 15f;
        public float endRadius = 4f;
        public float shrinkDuration = 180f;
        public int damagePerTick = 5;
        public float damageTick = 1f;
        private float elapsed;
        private float nextDamage;
        private Transform player;
        private HealthSystem playerHealth;

        private void Start()
        {
            startRadius = Mathf.Max(0f, startRadius);
            endRadius = Mathf.Clamp(endRadius, 0f, startRadius);
            damagePerTick = Mathf.Max(0, damagePerTick);
            shrinkDuration = Mathf.Max(0.01f, shrinkDuration);
            damageTick = Mathf.Max(0.05f, damageTick);
            GameObject target = GameObject.FindGameObjectWithTag("Player");
            if (target) { player = target.transform; playerHealth = target.GetComponent<HealthSystem>(); }
            transform.localScale = new Vector3(startRadius * 2f, 0.08f, startRadius * 2f);
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float radius = Mathf.Lerp(startRadius, endRadius, Mathf.Clamp01(elapsed / shrinkDuration));
            transform.localScale = new Vector3(radius * 2f, 0.08f, radius * 2f);
            if (player && playerHealth && Time.time >= nextDamage)
            {
                nextDamage = Time.time + damageTick;
                Vector2 distance = new Vector2(player.position.x - transform.position.x, player.position.z - transform.position.z);
                if (distance.magnitude > radius) playerHealth.TakeDamage(damagePerTick);
            }
        }
    }
}
