using UnityEngine;

namespace SuqoorAlMaidan
{
    public enum EnemyArchetype { Scout, Assault, Heavy }

    public class EnemySoldierAI : MonoBehaviour
    {
        public EnemyArchetype archetype = EnemyArchetype.Assault;
        public float detectionRange = 24f;
        public float attackRange = 10f;
        public float moveSpeed = 2.2f;
        public int damage = 8;
        public float attackCooldown = 1.2f;
        private Transform player;
        private HealthSystem playerHealth;
        private HealthSystem health;
        private float nextAttack;
        private Vector3 homePosition;
        private Vector3 patrolPoint;

        private void Start()
        {
            ApplyArchetype();
            detectionRange = Mathf.Max(0.1f, detectionRange);
            attackRange = Mathf.Clamp(attackRange, 0.1f, detectionRange);
            moveSpeed = Mathf.Max(0f, moveSpeed);
            damage = Mathf.Max(0, damage);
            attackCooldown = Mathf.Max(0.05f, attackCooldown);
            health = GetComponent<HealthSystem>();
            if (health) health.onDeath.AddListener(OnDeath);
            GameObject target = GameObject.FindGameObjectWithTag("Player");
            if (target) { player = target.transform; playerHealth = target.GetComponent<HealthSystem>(); }
            homePosition = transform.position;
            patrolPoint = homePosition + new Vector3(Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f));
        }

        private void ApplyArchetype()
        {
            switch (archetype)
            {
                case EnemyArchetype.Scout:
                    moveSpeed = 3.8f; attackRange = 7f; detectionRange = 30f; damage = 5; attackCooldown = 0.75f;
                    break;
                case EnemyArchetype.Heavy:
                    moveSpeed = 1.35f; attackRange = 11f; detectionRange = 22f; damage = 16; attackCooldown = 1.5f;
                    break;
                default:
                    moveSpeed = 2.2f; attackRange = 10f; detectionRange = 24f; damage = 8; attackCooldown = 1.2f;
                    break;
            }
        }

        private void OnDeath()
        {
            MatchManager match = FindObjectOfType<MatchManager>();
            if (match) match.OnEnemyDefeated();
            MatchStats stats = FindObjectOfType<MatchStats>();
            if (stats) stats.RegisterElimination();
            DropLoot();
            Destroy(gameObject);
        }

        private void DropLoot()
        {
            GameObject loot = GameObject.CreatePrimitive(PrimitiveType.Cube);
            loot.name = "EnemyLootDrop";
            loot.transform.position = transform.position + Vector3.up * 0.35f;
            loot.transform.localScale = Vector3.one * 0.65f;
            Renderer renderer = loot.GetComponent<Renderer>();
            Material material = new Material(Shader.Find("Standard"));
            bool armorDrop = Random.value > 0.65f;
            material.color = armorDrop ? new Color(0.12f, 0.45f, 0.85f) : new Color(1f, 0.75f, 0.05f);
            renderer.sharedMaterial = material;
            BoxCollider collider = loot.GetComponent<BoxCollider>(); collider.isTrigger = true;
            LootPickup pickup = loot.AddComponent<LootPickup>();
            pickup.lootType = armorDrop ? LootType.Armor : LootType.Ammo;
            pickup.amount = armorDrop ? 25 : 30;
        }

        private void Update()
        {
            if (!player || !playerHealth || playerHealth.IsDead) { Patrol(); return; }
            Vector3 flat = player.position - transform.position; flat.y = 0f;
            float distance = flat.magnitude;
            if (distance > detectionRange) { Patrol(); return; }
            bool hasLineOfSight = HasLineOfSight(flat.normalized, distance);
            if (distance > attackRange || !hasLineOfSight)
            {
                if (!IsMovementBlocked(flat.normalized, distance))
                    transform.position += flat.normalized * moveSpeed * Time.deltaTime;
                transform.forward = Vector3.Slerp(transform.forward, flat.normalized, 8f * Time.deltaTime);
            }
            else if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                playerHealth.TakeDamage(damage);
            }
        }

        private void Patrol()
        {
            Vector3 direction = patrolPoint - transform.position; direction.y = 0f;
            if (direction.magnitude < 0.5f)
                patrolPoint = homePosition + new Vector3(Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f));
            else
            {
                if (!IsMovementBlocked(direction.normalized, direction.magnitude))
                    transform.position += direction.normalized * (moveSpeed * 0.35f) * Time.deltaTime;
                transform.forward = Vector3.Slerp(transform.forward, direction.normalized, 5f * Time.deltaTime);
            }
        }

        private bool IsMovementBlocked(Vector3 direction, float distance)
        {
            if (direction.sqrMagnitude < 0.0001f) return false;
            float probeDistance = Mathf.Min(distance, Mathf.Max(0.5f, moveSpeed * Time.deltaTime + 0.25f));
            if (!Physics.Raycast(transform.position + Vector3.up, direction, out RaycastHit hit, probeDistance)) return false;
            return hit.collider.GetComponentInParent<HealthSystem>() != playerHealth;
        }

        private bool HasLineOfSight(Vector3 direction, float distance)
        {
            if (!playerHealth || distance <= 0f) return false;
            if (!Physics.Raycast(transform.position + Vector3.up, direction, out RaycastHit hit, distance)) return false;
            return hit.collider.GetComponentInParent<HealthSystem>() == playerHealth;
        }
    }
}
