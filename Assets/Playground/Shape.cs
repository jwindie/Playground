using UnityEngine;

public abstract class Shape : MonoBehaviour
{
    public Color Fill { get; private set; }
    public bool NoFill { get; private set; }
    public Color Stroke { get; private set; }
    public Color StrokeWeight { get; private set; }
    public bool NoStroke { get; private set; }
}
