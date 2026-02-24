using UnityEngine;
using System;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager I { get; private set; }

    public int score;
    public Action<int> OnScoreChanged;

    private void Awake()
    {
        // Singleton koruması
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;

        // 🔹 Eğer obje bir parent altındaysa root’a taşı
        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        // 🔹 Artık root olduğu garanti, güvenle koruyabiliriz
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Başlangıçta ilk değer yayını
        OnScoreChanged?.Invoke(score);
    }

    public void AddScore(int amount)
    {
        score += amount;
        if (score < 0) score = 0;

        OnScoreChanged?.Invoke(score);
        Debug.Log($"[ScoreManager] Yeni skor: {score}");
    }


    public void ResetScore()
    {
        score = 0;
        OnScoreChanged?.Invoke(score);
        Debug.Log("[ScoreManager] Skor sıfırlandı.");
    }

    public int GetScore() => score;
}
