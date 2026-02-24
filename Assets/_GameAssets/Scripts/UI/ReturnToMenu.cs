// ReturnToMenu.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] private string menuSceneName = "MainMenu"; // İSİM DOĞRU OLMALI

    public void ReturnNow()
    {
        ResetBeforeReturn();
        SceneManager.LoadScene(menuSceneName);
    }

    public void ReturnWithDelay(float seconds)
    {
        StartCoroutine(ReturnRoutine(seconds));
    }

    private IEnumerator ReturnRoutine(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds); // Realtime
        ResetBeforeReturn();
        SceneManager.LoadScene(menuSceneName);
    }

    private void ResetBeforeReturn()
    {
        // Olası duraklatmalar vs.
        Time.timeScale = 1f;

        // Skoru sıfırla (varsa)
        if (ScoreManager.I != null)
            ScoreManager.I.ResetScore();
    }
}
