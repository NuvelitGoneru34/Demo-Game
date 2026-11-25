using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    // Сюда GameFlowManager пишет имя сцены перед переходом
    public static string TargetSceneName;

    [Header("UI")]
    public Image loadingBar;
    public TMP_Text percentText;
    public TMP_Text titleText;

    [Header("Минимальное время показа (сек)")]
    public float minShowTime = 0.5f;

    void Start()
    {
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        string sceneName = TargetSceneName;

        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("SceneLoader: TargetSceneName не задан!");
            yield break;
        }

        if (titleText != null)
            titleText.text = "ЗАГРУЗКА...";

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        float startTime = Time.time;
        float progress = 0f;

        while (!asyncLoad.isDone)
        {
            // Unity не даёт progress выше 0.9 пока сцена не активирована
            progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            if (loadingBar != null)
                loadingBar.fillAmount = progress;

            if (percentText != null)
                percentText.text = Mathf.RoundToInt(progress * 100f) + "%";

            // Ждём и загрузки, и минимального времени показа
            bool ready = asyncLoad.progress >= 0.9f;
            bool timePassed = (Time.time - startTime) >= minShowTime;

            if (ready && timePassed)
            {
                asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}