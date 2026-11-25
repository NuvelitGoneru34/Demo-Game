using TMPro;
using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    public static InfoPanel Instance;

    public GameObject panelRoot;
    public TMP_Text titleText;
    public TMP_Text paramsText;
    public TMP_Text descriptionText;

    void Awake()
    {
        Instance = this;
        Hide();
    }

    public void Show(InteractableObject obj)
    {
        if (panelRoot != null) panelRoot.SetActive(true);
        if (titleText != null) titleText.text = obj.title;
        if (paramsText != null) paramsText.text = obj.BuildInfoText();
        if (descriptionText != null) descriptionText.text = obj.description;
    }

    public void Hide()
    {
        if (panelRoot != null) panelRoot.SetActive(false);
    }
}