using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    public void TogglePause()
    {
        if (pausePanel == null) return;
        bool open = !pausePanel.activeSelf;
        pausePanel.SetActive(open);
        Time.timeScale = open ? 0f : 1f;
    }

    public void Resume()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void SaveGame()
    {
        PlayerPrefs.SetFloat("NeonRunner_Time", Time.timeSinceLevelLoad);
        PlayerPrefs.Save();
    }

    public void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}