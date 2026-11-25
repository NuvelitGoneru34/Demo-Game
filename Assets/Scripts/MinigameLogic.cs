using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MinigameLogic : MonoBehaviour
{
    public static MinigameLogic Instance;
    public GameObject root;
    public TMP_Text questionText, timerText, resultText;
    public Button[] optionButtons;
    public float totalTime = 60f;

    struct LQ { public string t; public string[] o; public int correct; }

    LQ[] questions;

    int idx, score;
    float left;
    bool running;
    bool answering;

    void Awake()
    {
        Instance = this;
        if (root) root.SetActive(false);
        questions = new LQ[]
        {
            new LQ{ t="Продолжите: 2, 4, 8, 16, …", o=new[]{"24","32","30","20"}, correct=1 },
            new LQ{ t="Все розы — цветы. Некоторые цветы быстро вянут. Что следует?", o=new[]{"Все розы быстро вянут","Некоторые розы могут быстро вянуть","Розы не вянут","Цветы — это розы"}, correct=1 },
            new LQ{ t="Если A>B, B>C, C>D, то верно:", o=new[]{"D>A","A=D","A>D","B<D"}, correct=2 },
            new LQ{ t="Найдите лишнее: 4, 9, 16, 25, 30", o=new[]{"4","9","25","30"}, correct=3 },
        };
    }

    public void Open()
    {
        if (GameState.LogicDone) return;
        root.SetActive(true);
        idx = 0; score = 0; left = totalTime;
        running = true; answering = false;
        MusicManager.Instance?.Play(MusicContext.Logic);
        UIState.MinigameOpen = true;
        UIState.ApplyTimeAndCursor();
        ShowQ();
    }

    void Update()
    {
        if (!running) return;
        left -= Time.unscaledDeltaTime;
        if (timerText) timerText.text = Mathf.CeilToInt(left).ToString();
        if (left <= 0) Finish();
    }

    void ShowQ()
    {
        if (idx < 0 || idx >= questions.Length) { Finish(); return; }
        var q = questions[idx];
        if (questionText) questionText.text = $"{idx + 1}/4  ({idx + 1} балл)  {q.t}";
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].interactable = true;
            var img = optionButtons[i].GetComponent<Image>();
            if (img) img.color = Color.white;
            if (i < q.o.Length)
                optionButtons[i].GetComponentInChildren<TMP_Text>().text = q.o[i];
            int k = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => Answer(k));
        }
    }

    void Answer(int k)
    {
        if (answering) return;          // защита от двойного клика
        if (idx < 0 || idx >= questions.Length) return;
        answering = true;
        running = false;

        bool ok = k == questions[idx].correct;
        if (ok) score += idx + 1;

        var chosen = optionButtons[k].GetComponent<Image>();
        var right = optionButtons[questions[idx].correct].GetComponent<Image>();
        if (chosen) chosen.color = ok ? new Color(0.3f, 0.8f, 0.3f) : new Color(0.8f, 0.3f, 0.3f);
        if (!ok && right) right.color = new Color(0.3f, 0.8f, 0.3f);

        StartCoroutine(NextAfter(0.8f));
    }

    IEnumerator NextAfter(float t)
    {
        yield return new WaitForSecondsRealtime(t);
        foreach (var b in optionButtons)
        {
            var img = b.GetComponent<Image>();
            if (img) img.color = Color.white;
        }
        idx++;
        answering = false;
        if (idx >= questions.Length) Finish();
        else { running = true; ShowQ(); }
    }

    void Finish()
    {
        Debug.Log("[MinigameLogic] Finish() вызван!");
        running = false;
        GameState.LogicScore = score;
        GameState.LogicDone = true;
        Debug.Log($"[MinigameLogic] ShootingDone = {GameState.ShootingDone}");
        DemoCompletion.Instance?.CheckCompletion();
        if (resultText) resultText.text = $"Результат: {score} / 10";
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