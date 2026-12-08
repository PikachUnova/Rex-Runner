using UnityEngine;
using TMPro;

// Cycles the colors of a text that uses a vertical gradient (for the 'New Record!' text).
// The top and bottom colors move around the color wheel together, so the text keeps a
// smooth top-to-bottom gradient while the colors change over and over.
[RequireComponent(typeof(TMP_Text))]
public class RecordTextColorCycle : MonoBehaviour
{
    public float cyclesPerSecond = 0.5f;                   // 0.5 = one full trip around the colors every 2 seconds
    [Range(0f, 1f)] public float gradientOffset = 0.15f;   // how different the bottom color is from the top
    [Range(0f, 1f)] public float saturation = 0.85f;
    [Range(0f, 1f)] public float brightness = 1f;

    private TMP_Text label;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        label.enableVertexGradient = true;
    }

    void Update()
    {
        // unscaledTime keeps the colors moving even when Time.timeScale is 0.
        float h = Mathf.Repeat(Time.unscaledTime * cyclesPerSecond, 1f);
        Color top = Color.HSVToRGB(h, saturation, brightness);
        Color bottom = Color.HSVToRGB(Mathf.Repeat(h + gradientOffset, 1f), saturation, brightness);
        label.color = Color.white;   // the gradient is multiplied by this, so keep it white
        label.colorGradient = new VertexGradient(top, top, bottom, bottom);
    }
}
