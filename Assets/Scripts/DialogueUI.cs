using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;
    public GameObject root;
    public TMP_Text speakerText;
    public TMP_Text lineText;
    public GameObject choicesRoot;
    public Button[] choiceButtons;

    [Header("÷вета")]
    public Color normalColor = Color.white;
    public Color actionColor = new Color(0.82f, 0.82f, 0.82f);

    public float charDelay = 0.03f;

    bool typingActive, skip, advance;
    string lastSpeaker = "";

    void Awake()
    {
        Instance = this;
        if (root) root.SetActive(false);
        if (choicesRoot) choicesRoot.SetActive(false);
        if (lineText) lineText.richText = true;
    }

    void Update()
    {
        bool pressed = Input.GetMouseButtonDown(0)
                    || Input.GetKeyDown(KeyCode.Space)
                    || Input.GetKeyDown(KeyCode.Return);
        if (!pressed) return;
        if (typingActive) skip = true; else advance = true;
    }

    public IEnumerator TypeLine(string speaker, string text, bool action = false)
    {
        if (root == null || speakerText == null || lineText == null)
        {
            Debug.LogError("DialogueUI: не заполнены Root / SpeakerText / LineText");
            yield break;
        }

        root.SetActive(true);
        if (choicesRoot) choicesRoot.SetActive(false);

        text = text.Replace("Ђ", "").Replace("ї", "");

        string name = action ? (string.IsNullOrEmpty(speaker) ? lastSpeaker : speaker) : speaker;
        if (!string.IsNullOrEmpty(name)) lastSpeaker = name;
        speakerText.text = name;

        lineText.color = action ? actionColor : normalColor;
        lineText.text = action ? "<i>" + text + "</i>" : text;

        lineText.ForceMeshUpdate();
        int total = lineText.textInfo.characterCount;
        lineText.maxVisibleCharacters = 0;

        skip = false; typingActive = true;
        int shown = 0;
        while (shown < total)
        {
            if (skip) { shown = total; break; }
            shown++;
            lineText.maxVisibleCharacters = shown;
            yield return new WaitForSecondsRealtime(charDelay);
        }
        lineText.maxVisibleCharacters = total;
        typingActive = false;
    }

    public IEnumerator Say(string speaker, string text, bool action = false)
    {
        yield return TypeLine(speaker, text, action);
        advance = false;
        yield return new WaitUntil(() => advance);
        advance = false;
    }

    public void ShowChoices(string[] options, Action<int> cb)
    {
        if (choicesRoot == null || choiceButtons == null) return;
        choicesRoot.SetActive(true);
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            bool on = i < options.Length;
            choiceButtons[i].gameObject.SetActive(on);
            if (!on) continue;
            choiceButtons[i].GetComponentInChildren<TMP_Text>().text = options[i];
            int idx = i;
            choiceButtons[i].onClick.RemoveAllListeners();
            choiceButtons[i].onClick.AddListener(() => { choicesRoot.SetActive(false); cb?.Invoke(idx); });
        }
    }

    public void Hide()
    {
        if (root) root.SetActive(false);
        if (choicesRoot) choicesRoot.SetActive(false);
    }
}