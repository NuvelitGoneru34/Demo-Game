using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public float interactDistance = 3f;
    public KeyCode interactKey = KeyCode.E;
    public KeyCode dialogueKey = KeyCode.R;
    public float autoHideDelay = 1f;

    [Header("—тамина на анализ")]
    public PlayerLookMove player;
    public float analyzeStaminaCost = 10f;

    InteractableObject selected;
    float timeSinceLostFocus;
    bool isTracking;

    void Update()
    {
        if (UIState.InputBlocked) return;

        Ray ray = new Ray(transform.position, transform.forward);
        bool has = Physics.Raycast(ray, out RaycastHit hit, interactDistance);

        // R Ч диалог с NPC
        if (Input.GetKeyDown(dialogueKey))
        {
            if (has)
            {
                var launcher = hit.collider.GetComponentInParent<MinigameLauncher>();
                if (launcher != null)
                {
                    Deselect();
                    if (launcher.kind == MinigameLauncher.Kind.Shooting)
                        MinigameShooting.Instance?.Open();
                    else
                        MinigameLogic.Instance?.Open();
                    return;
                }

                var npc = hit.collider.GetComponentInParent<NPCDialogue>();
                if (npc != null)
                {
                    Deselect();
                    npc.StartDialogue();
                    return;
                }
            }
            return;
        }

        // E Ч анализ
        if (Input.GetKeyDown(interactKey))
        {
            InteractableObject hitObj = has ? hit.collider.GetComponentInParent<InteractableObject>() : null;

            if (hitObj == selected)
            {
                Deselect();
                return;
            }

            if (hitObj != null)
            {
                if (player != null && !player.TrySpendStamina(analyzeStaminaCost))
                    return;

                Deselect();
                Select(hitObj);
            }
            else
            {
                Deselect();
            }
            return;
        }

        // јвто-скрытие панели анализа
        if (selected != null)
        {
            InteractableObject cur = has ? hit.collider.GetComponentInParent<InteractableObject>() : null;

            if (cur == selected)
            {
                isTracking = false;
                timeSinceLostFocus = 0f;
            }
            else if (!isTracking)
            {
                isTracking = true;
                timeSinceLostFocus = 0f;
            }

            if (isTracking)
            {
                timeSinceLostFocus += Time.deltaTime;
                if (timeSinceLostFocus >= autoHideDelay)
                    Deselect();
            }
        }
    }

    void Select(InteractableObject obj)
    {
        selected = obj;
        selected.SetHighlight(true);
        InfoPanel.Instance?.Show(selected);
        isTracking = false;
        timeSinceLostFocus = 0f;
    }

    void Deselect()
    {
        if (selected != null)
            selected.SetHighlight(false);

        selected = null;
        InfoPanel.Instance?.Hide();
        isTracking = false;
        timeSinceLostFocus = 0f;
    }
}