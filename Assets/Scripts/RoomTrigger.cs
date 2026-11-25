using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public string roomName;
    bool entered;

    void OnTriggerEnter(Collider other)
    {
        if (entered) return;
        if (!other.CompareTag("Player")) return;

        entered = true;
        GameState.RoomsVisited++;
        DemoCompletion.Instance?.CheckCompletion();
    }
}