// Assets/_GameAssets/Scripts/UI/DiplomaUI.cs
using UnityEngine;
using TMPro;   // TMP referansı

public class DiplomaUI : MonoBehaviour
{
    [SerializeField] private GameObject root;           // DiplomaPanel
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    private void Awake()
    {
        if (root) root.SetActive(false);  // sahne açılır açılmaz gizle
    }


    public void Show()
    {
        if (!root) return;

        // ---- İSİM ----
        string pname = (GameSession.I != null && !string.IsNullOrWhiteSpace(GameSession.I.PlayerName))
                        ? GameSession.I.PlayerName
                        : "Guest";
        if (nameText) nameText.text = pname;

        // ---- SKOR ----
        int score = (ScoreManager.I != null) ? ScoreManager.I.GetScore() : 0;
        if (scoreText) scoreText.text = $"Skor: {score:N0}";

        // ---- SÜRE (Finish damgası) ----
        float secs = 0f;
        if (GameSession.I != null)
        {
            GameSession.I.FinishRun(score);   // bitişi damgala
            secs = GameSession.I.ElapsedSeconds;
        }

        int m = Mathf.FloorToInt(secs / 60f);
        int s = Mathf.FloorToInt(secs % 60f);
        if (timeText) timeText.text = $"Süre: {m:00}:{s:00}";

        // ---- KAYIT (CSV/TXT’ye ekle) ----
        RunLogger.Append(pname, score, secs);

        // Paneli aç
        root.SetActive(true);
    }
}
