using UnityEngine;

// Flaş anında oyuncunun önünde kısa süre görünen, sönen bir koni (kodla üretilen mesh) + parçacık patlaması.
// Bu objenin +X ekseni flaş yönüdür (AimPivot'un çocuğu olduğu için mouse'a döner).
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FlashVisual : MonoBehaviour
{
    [SerializeField] private int segments = 16;
    [SerializeField] private float fadeDuration = 0.18f;
    [SerializeField] private Color flashColor = new Color(1f, 1f, 0.85f, 0.9f);
    [SerializeField] private ParticleSystem flashParticles;
    [SerializeField] private int sortingOrder = 20;

    private Mesh mesh;
    private MeshRenderer meshRenderer;
    private Color[] colors;
    private float timer;

    private void Awake()
    {
        mesh = new Mesh { name = "FlashCone" };
        GetComponent<MeshFilter>().mesh = mesh;
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = sortingOrder;
        meshRenderer.enabled = false;
    }

    public void Play(float range, float angle)
    {
        BuildCone(range, angle);
        timer = fadeDuration;
        meshRenderer.enabled = true;
        ApplyAlpha(1f);
        if (flashParticles != null) flashParticles.Play();
    }

    private void Update()
    {
        if (timer <= 0f) return;

        timer -= Time.deltaTime;
        ApplyAlpha(Mathf.Clamp01(timer / fadeDuration));
        if (timer <= 0f) meshRenderer.enabled = false;
    }

    private void BuildCone(float range, float angle)
    {
        var vertices = new Vector3[segments + 2];
        var triangles = new int[segments * 3];
        colors = new Color[vertices.Length];

        vertices[0] = Vector3.zero;
        for (int i = 0; i <= segments; i++)
        {
            float a = (-angle * 0.5f + angle * i / segments) * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * range;
        }

        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 2;
            triangles[i * 3 + 2] = i + 1;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
    }

    private void ApplyAlpha(float alpha01)
    {
        if (colors == null) return;
        for (int i = 0; i < colors.Length; i++)
        {
            float edgeFade = i == 0 ? 1f : 0.25f; // merkez parlak, kenarlar sönük
            Color c = flashColor;
            c.a *= alpha01 * edgeFade;
            colors[i] = c;
        }
        mesh.colors = colors;
    }
}
