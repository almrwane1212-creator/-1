using UnityEngine;

namespace SuqoorAlMaidan
{
    public class TrainingMenuButtons : MonoBehaviour
    {
        public void ReturnToMainMenu()
        {
            SceneTransitionManager manager = FindObjectOfType<SceneTransitionManager>();
            if (manager) manager.LoadMainMenu();
        }

        public void RestartTraining()
        {
            SceneTransitionManager manager = FindObjectOfType<SceneTransitionManager>();
            if (manager) manager.ReloadCurrentScene();
        }
    }
}
