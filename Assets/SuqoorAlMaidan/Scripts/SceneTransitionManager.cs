using UnityEngine;
using UnityEngine.SceneManagement;

namespace SuqoorAlMaidan
{
    public class SceneTransitionManager : MonoBehaviour
    {
        public const string MainMenuScene = "MainMenu";
        public const string TrainingScene = "Phase1_Training";

        public static SceneTransitionManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void LoadMainMenu() => LoadScene(MainMenuScene);
        public void LoadTraining() => LoadScene(TrainingScene);
        public void ReloadCurrentScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("لا يمكن الانتقال إلى مشهد فارغ.");
                return;
            }

            sceneName = sceneName.Trim();
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"المشهد غير موجود في Build Settings: {sceneName}");
                return;
            }

            Time.timeScale = 1f;
            MobileInputBridge.Reset();
            VehicleInput.Reset();
            SceneManager.LoadScene(sceneName);
        }
    }
}
