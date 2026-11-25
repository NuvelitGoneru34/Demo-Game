using System.Collections.Generic;
using System.Text;
using UnityEngine;

[System.Serializable]
public class ParamLine
{
    public string name = "Параметр";
    public string value = "Значение";
}

public class InteractableObject : MonoBehaviour
{
    public string title = "Объект";
    public List<ParamLine> parameters = new List<ParamLine>();
    [TextArea(3, 8)]
    public string description = "";
    public Color highlightColor = new Color(0.2f, 0.8f, 1f);
    public float highlightStrength = 0.6f;

    Renderer[] renderers;
    MaterialPropertyBlock block;

    static readonly int EmissionID = Shader.PropertyToID("_EmissionColor");

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        block = new MaterialPropertyBlock();
        SetHighlight(false);
    }

    public void SetHighlight(bool on)
    {
        Color c = on ? highlightColor * highlightStrength : Color.black;

        foreach (Renderer r in renderers)
        {
            r.GetPropertyBlock(block);
            block.SetColor(EmissionID, c);
            r.SetPropertyBlock(block);
        }
    }

    public string BuildInfoText()
    {
        StringBuilder sb = new StringBuilder();
        foreach (ParamLine p in parameters)
            sb.Append(p.name).Append(": ").Append(p.value).Append('\n');
        return sb.ToString();
    }
}