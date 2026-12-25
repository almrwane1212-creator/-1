using UnityEngine;

namespace SuqoorAlMaidan
{
    public class AudioFeedback : MonoBehaviour
    {
        public static AudioFeedback Instance { get; private set; }
        private AudioSource source;
        private AudioClip shotClip;
        private AudioClip hitClip;
        private AudioClip pickupClip;
        private AudioClip damageClip;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            source = gameObject.AddComponent<AudioSource>(); source.playOnAwake = false; source.spatialBlend = 0f;
            shotClip = CreateClip("Shot", 0.09f, 420f, 0.28f);
            hitClip = CreateClip("Hit", 0.12f, 180f, 0.25f);
            pickupClip = CreateClip("Pickup", 0.16f, 760f, 0.2f);
            damageClip = CreateClip("Damage", 0.18f, 110f, 0.3f);
        }

        public static void PlayShot() { if (Instance) Instance.source.PlayOneShot(Instance.shotClip, 0.7f); }
        public static void PlayHit() { if (Instance) Instance.source.PlayOneShot(Instance.hitClip, 0.65f); }
        public static void PlayPickup() { if (Instance) Instance.source.PlayOneShot(Instance.pickupClip, 0.55f); }
        public static void PlayDamage() { if (Instance) Instance.source.PlayOneShot(Instance.damageClip, 0.7f); }

        private AudioClip CreateClip(string name, float duration, float frequency, float volume)
        {
            int samples = Mathf.CeilToInt(44100f * duration);
            AudioClip clip = AudioClip.Create(name, samples, 1, 44100, false);
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float envelope = 1f - (i / (float)samples);
                float noise = name == "Shot" ? Random.Range(-0.35f, 0.35f) : 0f;
                data[i] = (Mathf.Sin(2f * Mathf.PI * frequency * i / 44100f) + noise) * envelope * volume;
            }
            clip.SetData(data, 0);
            return clip;
        }
    }
}
