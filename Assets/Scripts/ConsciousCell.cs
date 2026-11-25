using UnityEngine;

public class ConsciousCell : MonoBehaviour
{
    public string title;
    [TextArea(3, 6)]
    public string description;
    [System.NonSerialized] public string value;

    public void OnClick()
    {
        string d = description;
        if (!string.IsNullOrEmpty(value)) d += "\n\nТекущее значение: " + value;
        ConsciousInfoPanel.Instance?.Show(title, d);
    }
}