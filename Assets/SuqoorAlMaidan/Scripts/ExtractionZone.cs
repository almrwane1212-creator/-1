using UnityEngine;

namespace SuqoorAlMaidan
{
    public class ExtractionZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            MissionSystem mission = FindObjectOfType<MissionSystem>();
            if (mission) mission.ReachExtraction();
        }
    }
}
