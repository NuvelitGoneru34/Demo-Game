using UnityEngine;
using TMPro;

public class AbilityInfoPanel : MonoBehaviour
{
    public static AbilityInfoPanel Instance;

    public GameObject root;
    public TMP_Text titleText;
    public TMP_Text descText;

    void Awake()
    {
        Instance = this;
        if (root != null) root.SetActive(false);
    }

    public void Show(string t, string d)
    {
        if (root != null) root.SetActive(true);
        if (titleText != null) titleText.text = t;
        if (descText != null) descText.text = d;
    }
}