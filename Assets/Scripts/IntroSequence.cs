using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IntroSequence : MonoBehaviour
{
    public CanvasGroup blackOverlay;
    public RectTransform eyelidTop, eyelidBottom;
    public DialogueUI dialogue;
    public GameObject hudRoot;

    int[] score = new int[3];

    struct Q { public string t; public string[] o; public int[] map; }

    Q[] Test() => new Q[]
    {
        new Q{ t="Незнакомец предлагает сделку. Выгода общая, но он может исчезнуть с вашей долей.",
               o=new[]{"Соглашусь, но буду следить за ним","Откажусь: риск не оправдан","Соглашусь и попробую забрать больше"}, map=new[]{0,1,2} },
        new Q{ t="Партнёр один раз подвёл вас, затем извинился.",
               o=new[]{"Отвечу тем же, но приму извинение","Больше не доверяю никогда","Подыграю и использую его вину"}, map=new[]{0,1,2} },
        new Q{ t="В группе кто-то нарушил правило ради общей пользы.",
               o=new[]{"Повторю его ход, если он успешен","Накажу нарушителя, чтобы неповадно","Нарушу следом, пока никто не смотрит"}, map=new[]{0,1,2} },
        new Q{ t="Вам предлагают союз с тем, кто уже предавал других.",
               o=new[]{"Дам шанс, но с проверкой","Откажу: предают дважды","Соглашусь и подготовлю запасной ход"}, map=new[]{0,1,2} },
        new Q{ t="Обмен ресурсами или информацией: вы отдали первым, опонент молчит.",
               o=new[]{"Подожду, затем отвечу тем же","Прекращу обмен навсегда","Отдам меньше в следующий раз"}, map=new[]{0,1,2} },
        new Q{ t="Конкурент ошибся и открыл вам свою слабость.",
               o=new[]{"Не воспользуюсь, слабости это нормально","Уничтожу его сразу","Воспользуюсь этим тихо и частично"}, map=new[]{0,1,2} },
        new Q{ t="Договор нарушен третьей стороной, сокомандник не виноват.",
               o=new[]{"Сохраню союз, отвечу третьей стороне","Разорву союз: слабость недопустима","Сделаю вид, что не задело, и возьму своё"}, map=new[]{0,1,2} },
        new Q{ t="Вам доверяют тайну, которая может дать выгоду.",
               o=new[]{"Сохраню, пока доверяют мне","Никому не выдам её","Намекну, что знаю кому эта тайна интересна, чтобы получить своё"}, map=new[]{0,1,2} },
        new Q{ t="Способен ли ты всадить другу нож в спину?",
               o=new[]{"Смотря нет ли в моей спине его ножа","Он это заслужил?","Что мне за это полагается?"}, map=new[]{0,1,2} },
    };

    IEnumerator Start()
    {
        if (dialogue == null)
            dialogue = FindFirstObjectByType<DialogueUI>(FindObjectsInactive.Include);
        if (dialogue == null)
        {
            Debug.LogError("IntroSequence: в сцене нет DialogueUI");
            yield break;
        }
        if (hudRoot == null)
        {
            var h = GameObject.Find("HUD");
            if (h) hudRoot = h;
        }

        UIState.IntroRunning = true;
        MusicManager.Instance?.Play(MusicContext.IntroTest);
        UIState.ApplyTimeAndCursor();
        if (hudRoot) hudRoot.SetActive(false);

        // Порядок отрисовки задаём кодом: оверлей, веки, коробка сверху
        if (blackOverlay)
        {
            blackOverlay.alpha = 1;
            blackOverlay.blocksRaycasts = true;
            blackOverlay.transform.SetAsLastSibling();
        }
        if (eyelidTop) eyelidTop.transform.SetAsLastSibling();
        if (eyelidBottom) eyelidBottom.transform.SetAsLastSibling();
        if (dialogue.root) dialogue.root.transform.SetAsLastSibling();

        NormalizeLids();
        yield return new WaitForSecondsRealtime(1f);

        yield return dialogue.Say("Я", "Темно... Я не помню... В голове бардак...");
        yield return dialogue.Say("Я", "Голова тяжёлая... Мысли путаются...");
        yield return dialogue.Say("???", "Очнись. Ответь честно — это займёт минуту.");

        foreach (var q in Test())
        {
            yield return dialogue.TypeLine("???", q.t);
            bool done = false; int pick = 0;
            dialogue.ShowChoices(q.o, i => { pick = i; done = true; });
            yield return new WaitUntil(() => done);
            score[q.map[pick]]++;
            yield return new WaitForSecondsRealtime(0.2f);
        }

        int best = 0;
        for (int i = 1; i < 3; i++) if (score[i] > score[best]) best = i;
        GameState.Basis = (Basis)best;
        GameState.BasisChosen = true;

        yield return dialogue.Say("???", "Принято. Что-ж, ожидаемо. Проснись!");
        dialogue.Hide();

        yield return EyeOpen();
        MusicManager.Instance?.Play(MusicContext.Explore);

        if (hudRoot) hudRoot.SetActive(true);
        UIState.IntroRunning = false;
        UIState.ApplyTimeAndCursor();
    }

    void NormalizeLids()
    {
        if (eyelidTop)
        {
            eyelidTop.pivot = new Vector2(0.5f, 0.5f);
            eyelidTop.sizeDelta = Vector2.zero;
            eyelidTop.anchoredPosition = Vector2.zero;
        }
        if (eyelidBottom)
        {
            eyelidBottom.pivot = new Vector2(0.5f, 0.5f);
            eyelidBottom.sizeDelta = Vector2.zero;
            eyelidBottom.anchoredPosition = Vector2.zero;
        }
        SetLids(0f);
    }

    void SetLids(float open)
    {
        float o = Mathf.Clamp01(open);
        if (eyelidTop)
        {
            eyelidTop.anchorMin = new Vector2(0f, 0.5f + 0.5f * o);
            eyelidTop.anchorMax = Vector2.one;
        }
        if (eyelidBottom)
        {
            eyelidBottom.anchorMin = Vector2.zero;
            eyelidBottom.anchorMax = new Vector2(1f, 0.5f - 0.5f * o);
        }
    }

    IEnumerator MoveLids(float from, float to, float dur)
    {
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / dur));
            SetLids(Mathf.Lerp(from, to, k));
            yield return null;
        }
        SetLids(to);
    }

    IEnumerator EyeOpen()
    {
        if (blackOverlay) { blackOverlay.alpha = 0f; blackOverlay.blocksRaycasts = false; }

        yield return MoveLids(0f, 0.28f, 0.9f);
        yield return new WaitForSecondsRealtime(0.30f);
        yield return MoveLids(0.28f, 0f, 0.12f);
        yield return new WaitForSecondsRealtime(0.15f);
        yield return MoveLids(0f, 1f, 0.7f);
    }
}