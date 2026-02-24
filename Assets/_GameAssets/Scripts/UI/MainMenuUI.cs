using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] TMP_InputField nameInput;   // Inspector’dan ata
    [SerializeField] Button playButton;          // Inspector’dan ata
    [SerializeField] int gameSceneBuildIndex = 1;

    void Awake()
    {
        playButton.interactable = false;
        nameInput.onValueChanged.AddListener(t =>
            playButton.interactable = !string.IsNullOrWhiteSpace(t));
    }

    public void PlayGame()
    {
        var pname = string.IsNullOrWhiteSpace(nameInput.text) ? "Guest" : nameInput.text.Trim();
        if (!GameSession.I) new GameObject("GameSession").AddComponent<GameSession>();
        GameSession.I.StartRun(pname);
        SceneManager.LoadScene(gameSceneBuildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
