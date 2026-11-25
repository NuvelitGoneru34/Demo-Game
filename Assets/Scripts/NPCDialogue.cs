using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Убедись, что эти структуры у тебя определены где-то в проекте 
// (или в этом же файле, как было в предыдущих версиях):
// public struct DLine { public string speaker; public string text; public System.Action action; }
// public struct DChoice { public string text; public bool bad; }
// public struct DNode { public List<DLine> lines; public List<DChoice> choices; }

public class NPCDialogue : MonoBehaviour
{
    public Animator animator;
    public string idleState = "Idle";

    bool busy;
    bool hasSpoken;
    int lastChoice;

    void Start()
    {
        if (animator) animator.Play(idleState);
    }

    public void StartDialogue()
    {
        if (busy || UIState.AnyMenuOpen || hasSpoken) return;
        busy = true;
        UIState.DialogueOpen = true; // Убедись, что это поле добавлено в UIState.cs
        UIState.ApplyTimeAndCursor();

        // Начинаем диалог с "хорошей" музыки
        MusicManager.Instance?.Play(MusicContext.DialogGood);

        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        // 1. Общее вступление
        yield return StartCoroutine(PlayNode(HaugellaDialogue.Common));
        int c1 = lastChoice;

        // 2. Мост в зависимости от первого выбора
        yield return StartCoroutine(PlayNode(HaugellaDialogue.Bridges[c1]));

        // 3. Ветка в зависимости от Базиса
        int b = (int)GameState.Basis;
        yield return StartCoroutine(PlayNode(HaugellaDialogue.Branches[b]));
        int c2 = lastChoice;

        // 4. Последствия в зависимости от Базиса и второго выбора
        yield return StartCoroutine(PlayNode(HaugellaDialogue.Consequences[b * 2 + c2]));

        // Конец диалога
        DialogueUI.Instance.Hide();

        // Возвращаем музыку локации
        MusicManager.Instance?.Play(MusicContext.Explore);

        UIState.DialogueOpen = false;
        UIState.ApplyTimeAndCursor();
        busy = false;
        hasSpoken = true;

        GameState.TalkedToNpc = true;
        DemoCompletion.Instance?.CheckCompletion();
    }

    IEnumerator PlayNode(DNode n)
    {
        // Проигрываем все реплики узла
        foreach (var l in n.lines)
        {
            yield return DialogueUI.Instance.Say(l.speaker, l.text, l.action);
        }

        lastChoice = -1;
        if (n.choices != null && n.choices.Count > 0)
        {
            var opts = new string[n.choices.Count];
            for (int i = 0; i < opts.Length; i++)
                opts[i] = n.choices[i].text;

            bool picked = false;
            int pickIndex = -1;

            // Показываем варианты и ждем выбора
            DialogueUI.Instance.ShowChoices(opts, x =>
            {
                pickIndex = x;
                picked = true;
            });

            yield return new WaitUntil(() => picked);
            lastChoice = pickIndex;

            if (pickIndex >= 0 && pickIndex < n.choices.Count)
            {
                if (n.choices[pickIndex].bad)
                    MusicManager.Instance?.Play(MusicContext.DialogBad);
                else
                    MusicManager.Instance?.Play(MusicContext.DialogGood);
            }
        }
    }
}