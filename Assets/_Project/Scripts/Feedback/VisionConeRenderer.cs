using UnityEngine;

// Düşmanın görüş alanını yerde yarı saydam koni olarak çizer. Işınlar duvarda kesildiği için oyuncu
// nerede görünmez olduğunu okuyabilir. Renk, fark etme düzeyiyle altından kırmızıya döner.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VisionConeRenderer : MonoBehaviour
{
    [SerializeField] private EnemyBase enemy;
    [SerializeField] private int rayCount = 32;
    [SerializeField] private int sortingOrder = -10;
    [SerializeField] private Color calmColor = new Color(1f, 0.86f, 0.5f, 0.16f);
    [SerializeField] private Color suspiciousColor = new Color(1f, 0.6f, 0.1f, 0.3f);
    [SerializeField] private Color hostileColor = new Color(1f, 0.15f, 0.08f, 0.34f);

    private ConeMesh cone;
    private MeshRenderer meshRenderer;
    private Color color;
    private Camera cam;

    private void Awake()
    {
        cone = new ConeMesh("VisionCone", rayCount);
        GetComponent<MeshFilter>().sharedMesh = cone.Mesh;
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = sortingOrder;
        color = calmColor;
        cam = Camera.main;
    }

    private void OnDestroy() => Destroy(cone.Mesh);

    private void LateUpdate()
    {
        // Ekranın çok uzağındaki düşman için ışın atma (performans).
        bool near = cam == null || Vector2.Distance(cam.transform.position, enemy.transform.position) <
                    cam.orthographicSize * cam.aspect + enemy.Data.viewDistance + 1f;
        meshRenderer.enabled = near && enemy.Threat != ThreatLevel.Disabled;
        if (!meshRenderer.enabled) return;

        Color wanted = enemy.Threat == ThreatLevel.Hostile ? hostileColor
            : enemy.Threat == ThreatLevel.Suspicious ? suspiciousColor
            : Color.Lerp(calmColor, suspiciousColor, enemy.Senses.Awareness * 2f);
        color = Color.Lerp(color, wanted, 1f - Mathf.Exp(-8f * Time.deltaTime));
        Color far = color;
        far.a *= 0.1f;

        Vector2 facing = enemy.Mover.Facing;
        transform.rotation = Quaternion.identity;
        cone.Build(transform.position, Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg, enemy.Data.viewAngle, 0.25f,
            enemy.Data.viewDistance, enemy.Senses.ObstacleMask, color, far);
    }
}
