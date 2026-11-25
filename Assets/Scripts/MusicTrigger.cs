using UnityEngine;

public class MusicTrigger : MonoBehaviour
{
    public MusicContext musicContext;
    bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        MusicManager.Instance?.Play(musicContext);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        triggered = false;
        // Возврат к explore при выходе из локации
        MusicManager.Instance?.Play(MusicContext.Explore);
    }
}