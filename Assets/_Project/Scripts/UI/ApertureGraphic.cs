using UnityEngine;
using UnityEngine.UI;

// Kamera diyaframı: ortasında sekizgen açıklık olan tam ekran kapatma. Kanatlar açılırken döner.
// Görsel dosyası yok; köşeler kodla hesaplanır, bu yüzden her çözünürlükte keskindir.
public class ApertureGraphic : MaskableGraphic
{
    private const int Blades = 8;
    [SerializeField, Range(0f, 1f)] private float openness = 1f; // 0: kapalı, 1: tamamen açık
    [SerializeField] private Color bladeColor = new Color(0.05f, 0.07f, 0.09f);
    [SerializeField] private Color bladeAlternate = new Color(0.08f, 0.11f, 0.14f);
    [SerializeField] private Color edgeColor = new Color(0.89f, 0.72f, 0.35f);

    public float Openness
    {
        get => openness;
        set { openness = Mathf.Clamp01(value); SetVerticesDirty(); }
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (openness >= 1f) return;
        Rect r = GetPixelAdjustedRect();
        float outer = r.size.magnitude * 0.62f, inner = outer * openness;
        float spin = (1f - openness) * 70f;
        Vector2 center = r.center;

        for (int i = 0; i < Blades; i++)
        {
            float a0 = (i * 360f / Blades + spin) * Mathf.Deg2Rad, a1 = ((i + 1) * 360f / Blades + spin) * Mathf.Deg2Rad;
            float twist = (1f - openness) * 0.5f; // kanatlar birbirinin üstüne biner
            Vector2 i0 = center + Dir(a0) * inner, i1 = center + Dir(a1) * inner;
            Vector2 o0 = center + Dir(a0 - twist) * outer * 1.4f, o1 = center + Dir(a1 - twist) * outer * 1.4f;
            Quad(vh, i0, o0, o1, i1, i % 2 == 0 ? bladeColor : bladeAlternate);
            Line(vh, i0, o0, 3f);
            if (openness > 0.002f) Line(vh, i0, i1, 5f);
        }
    }

    private static Vector2 Dir(float a) => new Vector2(Mathf.Cos(a), Mathf.Sin(a));

    private static void Quad(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
    {
        int n = vh.currentVertCount;
        vh.AddVert(a, color, Vector2.zero); vh.AddVert(b, color, Vector2.zero);
        vh.AddVert(c, color, Vector2.zero); vh.AddVert(d, color, Vector2.zero);
        vh.AddTriangle(n, n + 1, n + 2);
        vh.AddTriangle(n, n + 2, n + 3);
    }

    private void Line(VertexHelper vh, Vector2 a, Vector2 b, float width)
    {
        Vector2 n = Vector2.Perpendicular((b - a).normalized) * width * 0.5f;
        Quad(vh, a - n, b - n, b + n, a + n, edgeColor);
    }
}
