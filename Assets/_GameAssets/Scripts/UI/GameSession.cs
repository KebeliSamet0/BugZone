using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession I;

    public string PlayerName { get; private set; }
    public int FinalScore { get; private set; }
    public float ElapsedSeconds { get; private set; }

    float _startRealtime;

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartRun(string playerName)
    {
        PlayerName = playerName;
        FinalScore = 0;
        ElapsedSeconds = 0f;
        _startRealtime = Time.realtimeSinceStartup;
    }

    public void FinishRun(int finalScore)
    {
        FinalScore = finalScore;
        ElapsedSeconds = Time.realtimeSinceStartup - _startRealtime;
    }
}
