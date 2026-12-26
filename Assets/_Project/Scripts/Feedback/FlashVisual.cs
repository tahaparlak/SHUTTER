using UnityEngine;

// Flaş anında lensten çıkan ışık huzmesi: duvarlarda kesilen koni + parçacıklar + lens parıltısı.
// Bu objenin +X ekseni flaş yönüdür (AimPivot'un çocuğu olduğu için nişana döner).
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class FlashVisual : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private Color flashColor = new Color(1f, 0.96f, 0.82f, 0.85f);
    [SerializeField] private ParticleSystem flashParticles;
    [SerializeField] private SpriteRenderer star;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private int sortingOrder = 20;

    private ConeMesh cone;
    private MeshRenderer meshRenderer;
    private float timer, range, angle;
    private Vector2 origin;
    private float direction;

    private void Awake()
    {
        cone = new ConeMesh("FlashCone", 40);
        GetComponent<MeshFilter>().sharedMesh = cone.Mesh;
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = sortingOrder;
        meshRenderer.enabled = false;
        star.enabled = false;
    }

    private void OnDestroy() => Destroy(cone.Mesh);

    public void Play(float flashRange, float flashAngle)
    {
        range = flashRange;
        angle = flashAngle;
        timer = fadeDuration;
        origin = transform.position;
        direction = transform.eulerAngles.z;
        meshRenderer.enabled = star.enabled = true;
        if (flashParticles != null) flashParticles.Play();
        Draw();
    }

    private void LateUpdate()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;
        if (timer <= 0f) meshRenderer.enabled = star.enabled = false;
        else Draw();
    }

    private void Draw()
    {
        float k = Mathf.Clamp01(timer / fadeDuration);
        Color near = flashColor;
        near.a *= k * k;
        Color far = near;
        far.a *= 0.18f;
        // Huzme patladığı yerde kalır; oyuncu yürüse de uzayda sürüklenmez.
        transform.SetPositionAndRotation(origin, Quaternion.identity);
        cone.Build(origin, direction, angle, 0.1f, range, wallMask, near, far);
        star.color = new Color(1f, 1f, 1f, k);
        star.transform.localScale = Vector3.one * Mathf.Lerp(1.9f, 0.7f, k);
    }
}
