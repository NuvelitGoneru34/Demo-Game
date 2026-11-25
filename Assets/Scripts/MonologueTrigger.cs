using System.Collections;
using UnityEngine;

public class MonologueTrigger : MonoBehaviour
{
    public DNode monologue = new DNode();
    public bool once = true;
    bool done;

    void OnTriggerEnter(Collider other)
    {
        if (done || UIState.AnyMenuOpen) return;
        if (other.GetComponentInParent<PlayerLookMove>() == null) return;
        if (once) done = true;
        StartCoroutine(Play());
    }

    IEnumerator Play()
    {
        UIState.DialogueOpen = true;
        UIState.ApplyTimeAndCursor();
        foreach (var l in monologue.lines)
            yield return DialogueUI.Instance.Say(l.speaker, l.text, l.action);
        DialogueUI.Instance.Hide();
        UIState.DialogueOpen = false;
        UIState.ApplyTimeAndCursor();
    }
}