using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    [Header("Кто активирует")]
    public Transform player;

    [Header("Куда ездить")]
    public Vector3 slideDirection = new Vector3(1, 0, 0);
    public float slideDistance = 1.6f;

    [Header("Расстояния")]
    public float openRadius = 2.2f;
    public float closeRadius = 3.0f;

    [Header("Скорость")]
    public float speed = 2.0f;

    Vector3 closedPos;
    Vector3 openPos;
    bool isOpen;

    void Start()
    {
        // Где дверь стоит в редакторе - то и считаем "закрыто"
        closedPos = transform.position;
        openPos = closedPos + slideDirection.normalized * slideDistance;

        if (player == null)
        {
            CharacterController cc = FindFirstObjectByType<CharacterController>();
            if (cc != null)
                player = cc.transform;
        }
    }

    void Update()
    {
        if (player == null)
            return;

        float d = Vector3.Distance(player.position, closedPos);

        if (!isOpen && d < openRadius)
            isOpen = true;
        else if (isOpen && d > closeRadius)
            isOpen = false;

        Vector3 target = isOpen ? openPos : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
}