using UnityEngine;

// Düşmanın görüş alanını LineRenderer ile çizer. Işınlar duvarlarda kesilir,
// böylece oyuncu "nereden görünmez olduğunu" ekranda okuyabilir. Renk FSM durumuna göre değişir.
[RequireComponent(typeof(LineRenderer))]
public class VisionConeRenderer : MonoBehaviour
{
    public enum Mode { Calm, Alert, Disabled }

    [SerializeField] private int rayCount = 24;
    [SerializeField] private Color calmColor = new Color(1f, 1f, 1f, 0.35f);
    [SerializeField] private Color alertColor = new Color(1f, 0.2f, 0.2f, 0.8f);

    private LineRenderer line;
    private EnemyBase enemy;
    private Vector3[] points;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        enemy = GetComponentInParent<EnemyBase>();
        line.useWorldSpace = true;
        line.loop = true;
        points = new Vector3[rayCount + 2];
        line.positionCount = points.Length;
        SetMode(Mode.Calm);
    }

    public void SetMode(Mode mode)
    {
        line.enabled = mode != Mode.Disabled;
        Color c = mode == Mode.Alert ? alertColor : calmColor;
        line.startColor = c;
        line.endColor = c;
    }

    private void LateUpdate()
    {
        if (!line.enabled || enemy == null || enemy.Data == null) return;

        Vector2 origin = enemy.transform.position;
        Vector2 facing = enemy.Mover.Facing;
        float viewDistance = enemy.Data.viewDistance;
        float viewAngle = enemy.Data.viewAngle;
        LayerMask obstacles = enemy.Senses.ObstacleMask;

        float baseAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
        points[0] = origin;

        for (int i = 0; i <= rayCount; i++)
        {
            float angle = baseAngle - viewAngle * 0.5f + viewAngle * i / rayCount;
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, viewDistance, obstacles);
            points[i + 1] = hit.collider != null ? (Vector3)hit.point : (Vector3)(origin + dir * viewDistance);
        }

        line.SetPositions(points);
    }
}
