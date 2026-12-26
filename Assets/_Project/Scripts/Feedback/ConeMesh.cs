using UnityEngine;

// Yelpaze biçimli mesh üretici: düşmanın görüş konisi ve flaş huzmesi aynı kodu kullanır.
// Işınlar duvarda kesilir; diziler bir kez ayrılır, her karede çöp oluşmaz.
public class ConeMesh
{
    private readonly Vector3[] vertices;
    private readonly Color[] colors;
    private readonly int rays;
    public readonly Mesh Mesh;

    public ConeMesh(string name, int rayCount)
    {
        rays = rayCount;
        vertices = new Vector3[(rays + 1) * 2]; // iç kenar + dış kenar
        colors = new Color[vertices.Length];
        var triangles = new int[rays * 6];
        for (int i = 0; i < rays; i++)
        {
            int a = i * 2, t = i * 6;
            triangles[t] = a; triangles[t + 1] = a + 2; triangles[t + 2] = a + 1;
            triangles[t + 3] = a + 1; triangles[t + 4] = a + 2; triangles[t + 5] = a + 3;
        }
        Mesh = new Mesh { name = name };
        Mesh.MarkDynamic();
        Mesh.vertices = vertices;
        Mesh.triangles = triangles;
    }

    // origin: dünya konumu; mesh köşeleri origin'e göre yerel yazılır.
    public void Build(Vector2 origin, float baseAngle, float fullAngle, float inner, float range, LayerMask walls, Color near, Color far)
    {
        near = near.linear; // mesh köşe renkleri doğrusal renk uzayında beklenir
        far = far.linear;
        for (int i = 0; i <= rays; i++)
        {
            float a = (baseAngle - fullAngle * 0.5f + fullAngle * i / rays) * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            RaycastHit2D hit = Physics2D.Raycast(origin, dir, range, walls);
            float length = hit.collider != null ? hit.distance : range;
            vertices[i * 2] = dir * Mathf.Min(inner, length);
            vertices[i * 2 + 1] = dir * length;
            float edge = Mathf.Clamp01(Mathf.Min(i, rays - i) / (rays * 0.12f)); // yan kenarlar yumuşak
            colors[i * 2] = Fade(near, edge);
            colors[i * 2 + 1] = Fade(Color.Lerp(near, far, length / range), edge);
        }
        Mesh.vertices = vertices;
        Mesh.colors = colors;
        Mesh.RecalculateBounds();
    }

    private static Color Fade(Color c, float k) { c.a *= k; return c; }
}
