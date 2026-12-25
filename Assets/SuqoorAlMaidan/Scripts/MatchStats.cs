using UnityEngine;

namespace SuqoorAlMaidan
{
    public class MatchStats : MonoBehaviour
    {
        public int eliminations { get; private set; }
        public float ElapsedTime => Time.time - startedAt;
        private float startedAt;

        private void Start() => startedAt = Time.time;
        public void RegisterElimination() => eliminations++;
        public string GetFormattedTime()
        {
            int seconds = Mathf.FloorToInt(ElapsedTime);
            return string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        }
    }
}
