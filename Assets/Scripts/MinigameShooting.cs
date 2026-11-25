using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MinigameShooting : MonoBehaviour
{
    public static MinigameShooting Instance;
    public GameObject root;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text resultText;
    public RectTransform spawnArea;
    public GameObject targetPrefab;

    [Header("Настройки")]
    public float gameDuration = 60f;
    public float startInterval = 1.2f;
    public float minInterval = 0.35f;
    public float speedupPerTarget = 0.07f;
    public int missLimit = 2;

    int score, spawned, maxScore;
    float timeLeft;
    bool running;
    readonly List<TargetZone> active = new List<TargetZone>();

    void Awake() { Instance = this; if (root) root.SetActive(false); }

    public void Open()
    {
        if (GameState.ShootingDone) return;
        root.SetActive(true);
        score = 0;
        spawned = 0;
        maxScore = 0;
        timeLeft = gameDuration;
        running = true;
        MusicManager.Instance?.Play(MusicContext.Shooting);
        UIState.MinigameOpen = true;
        UIState.ApplyTimeAndCursor();
        UpdateUI();
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (running)
        {
            float interval = Mathf.Max(minInterval, startInterval - spawned * speedupPerTarget);
            yield return new WaitForSecondsRealtime(interval);
            if (running) SpawnTarget();
        }
    }

    void SpawnTarget()
    {
        var t = Instantiate(targetPrefab, spawnArea);
        var rt = t.GetComponent<RectTransform>();
        rt.anchoredPosition = new Vector2(
            Random.Range(-spawnArea.rect.width * 0.4f, spawnArea.rect.width * 0.4f),
            Random.Range(-spawnArea.rect.height * 0.4f, spawnArea.rect.height * 0.4f));
        var tz = t.GetComponent<TargetZone>();
        tz.Init(this, spawned);
        active.Add(tz);
        spawned++;
        maxScore += 3;

        for (int i = active.Count - 1; i >= 0; i--)
        {
            if (spawned - active[i].birthCount >= missLimit)
            {
                active[i].Expire();
                active.RemoveAt(i);
            }
        }
    }

    public void RegisterHit(int zone, TargetZone t)
    {
        score += zone;
        active.Remove(t);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = $"Очки: {score}";
        if (timerText) timerText.text = $"Время: {Mathf.CeilToInt(timeLeft)}с";
    }

    void Update()
    {
        if (!running) return;
        timeLeft -= Time.unscaledDeltaTime;
        UpdateUI();
        if (timeLeft <= 0) Finish();
    }

    void Finish()
    {
        Debug.Log("[MinigameShooting] Finish() вызван!");
        running = false;
        foreach (var t in active) if (t != null) t.Expire();
        active.Clear();
        GameState.ShootingScore = score;
        GameState.ShootingMaxScore = maxScore;  // ← добавь эту строку
        GameState.ShootingDone = true;
        Debug.Log($"[MinigameShooting] ShootingDone = {GameState.ShootingDone}");
        DemoCompletion.Instance?.CheckCompletion();
        if (resultText)
            resultText.text = $"Результат: {score} / {maxScore}";
        StartCoroutine(CloseAfter(2f));
    }

    IEnumerator CloseAfter(float t)
    {
        yield return new WaitForSecondsRealtime(t);
        MusicManager.Instance?.Play(MusicContext.Explore);
        root.SetActive(false);
        UIState.MinigameOpen = false;
        UIState.ApplyTimeAndCursor();
    }
}