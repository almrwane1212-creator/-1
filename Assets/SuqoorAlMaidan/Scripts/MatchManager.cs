using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SuqoorAlMaidan
{
    public class MatchManager : MonoBehaviour
    {
        public Text stateLabel;
        private bool ended;
        private MatchResultUI resultUI;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player)
            {
                HealthSystem health = player.GetComponent<HealthSystem>();
                if (health) health.onDeath.AddListener(OnPlayerDefeated);
            }
            resultUI = gameObject.AddComponent<MatchResultUI>();
        }

        public void OnEnemyDefeated()
        {
            if (!ended) Invoke(nameof(CheckVictory), 0.1f);
        }

        private void CheckVictory()
        {
            MissionSystem mission = FindObjectOfType<MissionSystem>();
            if (!ended && FindObjectsOfType<EnemySoldierAI>().Length == 0 && (!mission || mission.Stage >= 3)) EndMatch("انتصار — تم تأمين الميدان");
        }

        private void OnPlayerDefeated() => EndMatch("انتهت المهمة — تمت هزيمتك");

        public void OnMissionCompleted() => EndMatch("انتصار — تم تأمين الميدان والوصول إلى نقطة الاستخراج");

        private void EndMatch(string message)
        {
            if (ended) return;
            ended = true;
            if (stateLabel) stateLabel.text = message + "\nاضغط R لإعادة المرحلة أو Escape للقائمة";
            if (resultUI) resultUI.ShowResult(message.Contains("انتصار"), message);
        }

        private void Update()
        {
            if (ended && Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            if (ended && Input.GetKeyDown(KeyCode.Escape))
            {
                SceneTransitionManager manager = FindObjectOfType<SceneTransitionManager>();
                if (manager) manager.LoadMainMenu();
            }
        }
    }
}
