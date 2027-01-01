using UnityEngine;

namespace SuqoorAlMaidan
{
    [System.Serializable]
    public class WeaponProfile
    {
        public string weaponName = "مسدس";
        public int magazineSize = 12;
        public int startingReserve = 48;
        public float fireRate = 0.16f;
        public float range = 80f;
        public int damage = 25;
        public int pellets = 1;
    }

    public class WeaponController : MonoBehaviour
    {
        public Camera playerCamera;
        public WeaponProfile[] arsenal = new WeaponProfile[3]
        {
            new WeaponProfile { weaponName = "مسدس", magazineSize = 12, startingReserve = 48, fireRate = 0.16f, range = 80f, damage = 25, pellets = 1 },
            new WeaponProfile { weaponName = "بندقية هجومية", magazineSize = 30, startingReserve = 120, fireRate = 0.09f, range = 100f, damage = 18, pellets = 1 },
            new WeaponProfile { weaponName = "بندقية رش", magazineSize = 6, startingReserve = 30, fireRate = 0.8f, range = 35f, damage = 14, pellets = 8 }
        };
        public int CurrentWeaponIndex { get; private set; }
        public string CurrentWeaponName => CurrentProfile.weaponName;
        public int AmmoInMagazine => magazineAmmo[CurrentWeaponIndex];
        public int ReserveAmmo => reserveAmmo[CurrentWeaponIndex];

        private int[] magazineAmmo;
        private int[] reserveAmmo;
        private float nextFire;
        private WeaponProfile CurrentProfile => arsenal[CurrentWeaponIndex];

        private void Start()
        {
            if (arsenal == null || arsenal.Length == 0) arsenal = new[] { new WeaponProfile() };
            for (int i = 0; i < arsenal.Length; i++)
            {
                if (arsenal[i] == null) arsenal[i] = new WeaponProfile();
                arsenal[i].magazineSize = Mathf.Max(1, arsenal[i].magazineSize);
                arsenal[i].startingReserve = Mathf.Max(0, arsenal[i].startingReserve);
                arsenal[i].fireRate = Mathf.Max(0.01f, arsenal[i].fireRate);
                arsenal[i].range = Mathf.Max(1f, arsenal[i].range);
                arsenal[i].damage = Mathf.Max(1, arsenal[i].damage);
                arsenal[i].pellets = Mathf.Max(1, arsenal[i].pellets);
            }
            magazineAmmo = new int[arsenal.Length];
            reserveAmmo = new int[arsenal.Length];
            for (int i = 0; i < arsenal.Length; i++)
            {
                magazineAmmo[i] = arsenal[i].magazineSize;
                reserveAmmo[i] = arsenal[i].startingReserve;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchWeapon(2);
            if ((Input.GetMouseButton(0) || MobileInputBridge.Fire) && Time.time >= nextFire) Fire();
            if (Input.GetKeyDown(KeyCode.R) || MobileInputBridge.ConsumeReload()) Reload();
        }

        public void SwitchWeapon(int index)
        {
            if (index < 0 || index >= arsenal.Length || index == CurrentWeaponIndex) return;
            CurrentWeaponIndex = index;
            nextFire = Time.time + 0.15f;
        }

        private void Fire()
        {
            if (AmmoInMagazine <= 0) { Reload(); return; }
            magazineAmmo[CurrentWeaponIndex]--;
            nextFire = Time.time + CurrentProfile.fireRate;
            AudioFeedback.PlayShot();
            if (!playerCamera) playerCamera = Camera.main;
            if (!playerCamera) return;

            for (int i = 0; i < CurrentProfile.pellets; i++)
            {
                Vector3 direction = playerCamera.transform.forward;
                if (CurrentProfile.pellets > 1)
                    direction = Quaternion.Euler(Random.Range(-4f, 4f), Random.Range(-4f, 4f), 0f) * direction;
                Ray ray = new Ray(playerCamera.transform.position, direction);
                if (Physics.Raycast(ray, out RaycastHit hit, CurrentProfile.range))
                {
                    TargetDummy target = hit.collider.GetComponentInParent<TargetDummy>();
                    if (target) { target.TakeDamage(CurrentProfile.damage); AudioFeedback.PlayHit(); }
                    else
                    {
                        HealthSystem health = hit.collider.GetComponentInParent<HealthSystem>();
                        if (health) { health.TakeDamage(CurrentProfile.damage); AudioFeedback.PlayHit(); }
                    }
                }
            }
        }

        public void Reload()
        {
            if (magazineAmmo == null || reserveAmmo == null || CurrentWeaponIndex >= magazineAmmo.Length || CurrentWeaponIndex >= reserveAmmo.Length) return;
            int needed = CurrentProfile.magazineSize - AmmoInMagazine;
            int amount = Mathf.Min(needed, ReserveAmmo);
            magazineAmmo[CurrentWeaponIndex] += amount;
            reserveAmmo[CurrentWeaponIndex] -= amount;
        }

        public void AddAmmo(int amount)
        {
            if (reserveAmmo == null || reserveAmmo.Length == 0 || CurrentWeaponIndex >= reserveAmmo.Length || amount <= 0) return;
            reserveAmmo[CurrentWeaponIndex] += amount;
        }
    }
}
