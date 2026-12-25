using UnityEngine;
using UnityEngine.UI;

namespace SuqoorAlMaidan
{
    public class MainMenuController : MonoBehaviour
    {
        public SceneTransitionManager transition;
        public Text versionLabel;
        public Text profileLabel;

        private void Start()
        {
            if (!transition) transition = FindObjectOfType<SceneTransitionManager>();
            if (versionLabel) versionLabel.text = "الإصدار التجريبي 0.1 — المرحلة الأولى";
            PlayerProgress progress = FindObjectOfType<PlayerProgress>();
            if (!progress)
            {
                GameObject progressObject = new GameObject("PlayerProgress");
                progress = progressObject.AddComponent<PlayerProgress>();
            }
            if (profileLabel) profileLabel.text = progress.GetSummary();
        }

        public void StartTraining() => transition.LoadTraining();
        public void ExitGame() => transition.QuitGame();
    }
}
