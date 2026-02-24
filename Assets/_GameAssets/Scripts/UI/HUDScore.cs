using UnityEngine;
using TMPro;

public class HUDScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    private void OnEnable()
    {
        if (!scoreText)
            scoreText = GetComponent<TextMeshProUGUI>();

        if (ScoreManager.I != null)
            ScoreManager.I.OnScoreChanged += UpdateScoreUI;

        // Açılışta mevcut skoru göster
        UpdateScoreUI(ScoreManager.I != null ? ScoreManager.I.GetScore() : 0);
    }

    private void OnDisable()
    {
        if (ScoreManager.I != null)
            ScoreManager.I.OnScoreChanged -= UpdateScoreUI;
    }

    private void UpdateScoreUI(int score)
    {
        scoreText.text = "SCORE: " + score.ToString();
    }
}
