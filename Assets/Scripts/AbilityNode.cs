using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilityNode : MonoBehaviour
{
    public string title = "Способность";
    [TextArea(2, 5)]
    public string description = "";
    public bool isUnknown = false;

    void Start()
    {
        Image img = GetComponent<Image>();
        TMP_Text label = GetComponentInChildren<TMP_Text>();

        if (img != null)
            img.color = isUnknown
                ? new Color(0.05f, 0.05f, 0.05f)
                : new Color(0.15f, 0.55f, 0.85f);

        if (label != null)
        {
            label.text = isUnknown ? "???" : title;
            label.color = isUnknown ? new Color(0.45f, 0.45f, 0.45f) : Color.white;
        }
    }

    public void OnClick()
    {
        if (AbilityInfoPanel.Instance == null) return;

        if (isUnknown)
            AbilityInfoPanel.Instance.Show("???", "Данные отсутствуют. Требуется развитие способности.");
        else
            AbilityInfoPanel.Instance.Show(title, description);
    }
}