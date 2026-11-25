using UnityEngine;
using TMPro;

public class DemoCompletion : MonoBehaviour
{
    public static DemoCompletion Instance;

    public GameObject completionPanel;
    public TMP_Text completionText;

    void Awake()
    {
        Instance = this;
        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    public void CheckCompletion()
    {
        Debug.Log($"[DemoCompletion] Проверка условий:");
        Debug.Log($"  TalkedToNpc: {GameState.TalkedToNpc}");
        Debug.Log($"  ShootingDone: {GameState.ShootingDone}");
        Debug.Log($"  LogicDone: {GameState.LogicDone}");
        Debug.Log($"  RoomsVisited: {GameState.RoomsVisited} / {GameState.TotalRooms}");

        bool allConditions =
            GameState.TalkedToNpc &&
            GameState.ShootingDone &&
            GameState.LogicDone &&
            GameState.RoomsVisited >= GameState.TotalRooms;

        Debug.Log($"  Все условия выполнены: {allConditions}");

        if (allConditions && completionPanel != null && !completionPanel.activeSelf)
        {
            Debug.Log("[DemoCompletion] Показываем плашку!");

            UIState.DemoCompleted = true;   // <-- ключевая строка
            UIState.ApplyTimeAndCursor();   // <-- применяем время и курсор централизованно

            completionPanel.SetActive(true);
            completionPanel.transform.SetAsLastSibling();
        }
        else if (!allConditions)
        {
            Debug.LogWarning("[DemoCompletion] Условия не выполнены, плашка не показана.");
        }
        else if (completionPanel == null)
        {
            Debug.LogError("[DemoCompletion] completionPanel не привязан в Inspector!");
        }
    }

    public void QuitToMenu()
    {
        UIState.DemoCompleted = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}