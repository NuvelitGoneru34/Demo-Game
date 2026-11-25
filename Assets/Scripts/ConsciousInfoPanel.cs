using UnityEngine;
using TMPro;

public class ConsciousInfoPanel : MonoBehaviour
{
    public static ConsciousInfoPanel Instance;
    public GameObject root;
    public TMP_Text titleText;
    public TMP_Text descText;

    void Awake()
    {
        Instance = this;
        if (root) root.SetActive(false);
    }

    public void Show(string t, string d)
    {
        if (root) root.SetActive(true);
        if (titleText) titleText.text = t;
        if (descText) descText.text = d;
    }
}