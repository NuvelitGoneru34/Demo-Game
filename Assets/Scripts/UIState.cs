using UnityEngine;

public static class UIState
{
    public static bool StatusOpen;
    public static bool Paused;
    public static bool MinigameOpen;
    public static bool IntroRunning;
    public static bool DialogueOpen;
    public static bool DemoCompleted;

    public static bool AnyMenuOpen => StatusOpen || Paused || MinigameOpen || IntroRunning || DialogueOpen || DemoCompleted;
    public static bool InputBlocked => AnyMenuOpen;

    public static void ApplyTimeAndCursor()
    {
        Time.timeScale = (Paused || StatusOpen || MinigameOpen || DialogueOpen || DemoCompleted) ? 0f : 1f;
        if (AnyMenuOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}