using UnityEngine;

public class ResultsUI : MonoBehaviour
{
    [SerializeField] private GameObject root;     // Canvas altındaki panel
    [SerializeField] private bool pauseOnShow = true;

    public void Show()
    {
        if (pauseOnShow) Time.timeScale = 0f;
        if (root) root.SetActive(true);
        else gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (pauseOnShow) Time.timeScale = 1f;
        if (root) root.SetActive(false);
        else gameObject.SetActive(false);
    }
}
