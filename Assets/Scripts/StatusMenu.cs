using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusMenu : MonoBehaviour
{
    public GameObject statusPanel;
    public GameObject tabChar, tabAbility, tabConscious;
    public Image btnChar, btnAbility, btnConscious;
    public GameObject hudRoot;
    public TMPro.TMP_Text scoresText;

    bool isOpen; int tab;

    void Start()
    {
        UIState.StatusOpen = false; isOpen = false;
        if (statusPanel) statusPanel.SetActive(false);
    }

    void Update()
    {
        if (UIState.Paused || UIState.IntroRunning || UIState.MinigameOpen || UIState.DialogueOpen) return;
        if (Input.GetKeyDown(KeyCode.Q)) { if (isOpen) Close(); else Open(); }
        if (isOpen && Input.GetKeyDown(KeyCode.Z)) Switch((tab + 1) % 3);
    }

    public void Open()
    {
        isOpen = true; UIState.StatusOpen = true;
        if (statusPanel) statusPanel.SetActive(true);
        RefreshHud(); UIState.ApplyTimeAndCursor();
        Switch(0);
    }

    public void Close()
    {
        isOpen = false; UIState.StatusOpen = false;
        if (statusPanel) statusPanel.SetActive(false);
        RefreshHud(); UIState.ApplyTimeAndCursor();
    }

    void RefreshHud() { if (hudRoot) hudRoot.SetActive(!UIState.AnyMenuOpen); }

    public void Switch(int t)
    {
        tab = t;
        if (tabChar) tabChar.SetActive(t == 0);
        if (tabAbility) tabAbility.SetActive(t == 1);
        if (tabConscious) tabConscious.SetActive(t == 2);
        Set(btnChar, t == 0); Set(btnAbility, t == 1); Set(btnConscious, t == 2);
        if (t == 0 && scoresText != null)
            scoresText.text =
                "Стрельба: " + (GameState.ShootingDone ? GameState.ShootingScore + " / " + GameState.ShootingMaxScore : "не пройдена") + "\n" +
                "Логика:   " + (GameState.LogicDone ? GameState.LogicScore + " / 10" : "не пройдена");
    }

    void Set(Image i, bool on)
    {
        if (!i) return;
        i.color = on ? new Color(0.05f, 0.05f, 0.05f) : new Color(0.75f, 0.75f, 0.75f);
        var l = i.GetComponentInChildren<TMP_Text>();
        if (l) l.color = on ? Color.white : Color.black;
    }

    public void OnChar() => Switch(0);
    public void OnAbility() => Switch(1);
    public void OnConscious() => Switch(2);
}