using UnityEngine;
using UnityEngine.EventSystems;

public class TargetZone : MonoBehaviour, IPointerClickHandler
{
    [Header("«оны (в дол€х от радиуса)")]
    [Range(0.1f, 0.5f)] public float centerRadius = 0.33f;   // центр: 0Ц33%
    [Range(0.5f, 1f)] public float midRadius = 0.66f;        // прослойка: 33Ц66%
    // край: 66Ц100%

    MinigameShooting game;
    public int birthCount;
    bool handled;

    public void Init(MinigameShooting g, int birth)
    {
        game = g;
        birthCount = birth;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (handled || game == null) return;
        handled = true;

        RectTransform rt = (RectTransform)transform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rt, e.position, e.pressEventCamera, out Vector2 lp);

        float r = rt.rect.width * 0.5f;
        float d = r > 0f ? lp.magnitude / r : 1f;

        int zone = d < centerRadius ? 3 : d < midRadius ? 2 : 1;

        game.RegisterHit(zone, this);
        Destroy(gameObject);
    }

    public void Expire()
    {
        if (handled) return;
        handled = true;
        Destroy(gameObject);
    }
}