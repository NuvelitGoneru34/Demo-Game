using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject confirmationPanel;
    public GameObject hudRoot;

    void Start()
    {
        UIState.Paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (UIState.Paused) Resume(); else Pause();
        }
    }

    public void Pause()
    {
        UIState.Paused = true;
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            pausePanel.transform.SetAsLastSibling(); // поверх статус-меню и HUD
        }
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        RefreshHud();
        UIState.ApplyTimeAndCursor();
    }

    public void Resume()
    {
        UIState.Paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
        RefreshHud();
        UIState.ApplyTimeAndCursor();
    }

    void RefreshHud()
    {
        if (hudRoot != null) hudRoot.SetActive(!UIState.AnyMenuOpen);
    }

    public void ShowExitConfirmation()
    {
        if (confirmationPanel != null) confirmationPanel.SetActive(true);
    }

    public void HideExitConfirmation()
    {
        if (confirmationPanel != null) confirmationPanel.SetActive(false);
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        UIState.Paused = false;
        UIState.StatusOpen = false;
        SceneManager.LoadScene("Scene_MainMenu");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}