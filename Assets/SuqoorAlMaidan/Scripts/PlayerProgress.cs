using UnityEngine;

namespace SuqoorAlMaidan
{
    public class PlayerProgress : MonoBehaviour
    {
        public static PlayerProgress Instance { get; private set; }
        public int TotalScore { get; private set; }
        public int TotalEliminations { get; private set; }
        public int MatchesPlayed { get; private set; }
        public int Wins { get; private set; }
        public string RankName => TotalScore >= 5000 ? "صقر أسطوري" : (TotalScore >= 2000 ? "مقاتل محترف" : "متدرب");

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this; DontDestroyOnLoad(gameObject); Load();
        }

        public void RecordMatch(int score, int eliminations, bool win)
        {
            TotalScore += Mathf.Max(0, score);
            TotalEliminations += Mathf.Max(0, eliminations);
            MatchesPlayed++;
            if (win) Wins++;
            Save();
        }

        public string GetSummary() => $"الرتبة: {RankName}\nالمباريات: {MatchesPlayed} | الانتصارات: {Wins}\nالإقصاءات: {TotalEliminations} | النقاط: {TotalScore}";

        private void Load()
        {
            TotalScore = PlayerPrefs.GetInt("SAM_TotalScore", 0);
            TotalEliminations = PlayerPrefs.GetInt("SAM_TotalEliminations", 0);
            MatchesPlayed = PlayerPrefs.GetInt("SAM_MatchesPlayed", 0);
            Wins = PlayerPrefs.GetInt("SAM_Wins", 0);
        }

        private void Save()
        {
            PlayerPrefs.SetInt("SAM_TotalScore", TotalScore);
            PlayerPrefs.SetInt("SAM_TotalEliminations", TotalEliminations);
            PlayerPrefs.SetInt("SAM_MatchesPlayed", MatchesPlayed);
            PlayerPrefs.SetInt("SAM_Wins", Wins);
            PlayerPrefs.Save();
        }
    }
}
