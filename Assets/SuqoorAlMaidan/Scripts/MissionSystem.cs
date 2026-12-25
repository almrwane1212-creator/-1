using UnityEngine;

namespace SuqoorAlMaidan
{
    public class MissionSystem : MonoBehaviour
    {
        public int Stage { get; private set; }
        public string CurrentObjective { get; private set; }
        private PlayerInventory inventory;
        private bool completed;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) inventory = player.GetComponent<PlayerInventory>();
            Stage = 0;
            CurrentObjective = "المهمة 1: اجمع الدرع الأزرق";
        }

        private void Update()
        {
            if (completed) return;
            if (Stage == 0 && inventory && inventory.armorPlates > 0)
            {
                Stage = 1;
                CurrentObjective = "المهمة 2: أسقط جميع مقاتلي الميدان";
            }
            else if (Stage == 1 && FindObjectsOfType<EnemySoldierAI>().Length == 0)
            {
                Stage = 2;
                CurrentObjective = "المهمة 3: توجه إلى منطقة الاستخراج الخضراء";
            }
        }

        public void ReachExtraction()
        {
            if (completed || Stage < 2) return;
            completed = true;
            Stage = 3;
            CurrentObjective = "اكتملت المهمة — تم تأمين الميدان";
            MatchManager match = FindObjectOfType<MatchManager>();
            if (match) match.OnMissionCompleted();
        }
    }
}
