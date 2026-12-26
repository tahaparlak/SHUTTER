using System.Collections.Generic;
using UnityEngine;

// Düşmanın hareket "motoru": hedefe A* yolu ister ve Rigidbody2D ile ara noktaları izler.
// Hedef doğrudan görünüyorsa A*'a gerek duymadan düz gider; ızgara yolunu da "ip gerdirme" ile düzleştirir.
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPathFollower : MonoBehaviour
{
    [SerializeField] private float waypointTolerance = 0.15f;
    [SerializeField] private float bodyRadius = 0.32f;    // CircleCast için (collider yarıçapı kadar)
    [SerializeField] private float acceleration = 22f;
    [SerializeField] private float turnSpeed = 420f;      // derece/sn: kafa çevirme hızı
    [SerializeField] private float separationRadius = 0.9f;
    [SerializeField] private LayerMask obstacleMask;      // Wall

    private Rigidbody2D rb;
    private readonly List<Vector2> path = new List<Vector2>();
    private int pathIndex;
    private Vector2 destination, desiredFacing = Vector2.down;
    private float speed, speedScale = 1f, repathInterval = 0.35f, repathTimer, stuckTimer, lookSeed;
    private Transform lookTarget;
    private bool pathOutdated; // hedef değişti ama yol henüz yeniden hesaplanmadı

    public bool IsMoving { get; private set; }
    public bool HasArrived { get; private set; } = true;
    public Vector2 Facing { get; private set; } = Vector2.down;
    public Vector2 Velocity => rb.linearVelocity;
    public IReadOnlyList<Vector2> CurrentPath => path;
    public int PathIndex => pathIndex;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        lookSeed = transform.position.x * 3.1f; // herkes aynı anda aynı yöne bakmasın
    }

    public void Configure(float interval, float difficultySpeedScale)
    {
        repathInterval = interval;
        speedScale = difficultySpeedScale;
    }

    // Her karede çağrılabilir: yol yalnızca hedef belirgin değiştiyse ve süre dolduysa yeniden hesaplanır.
    public void MoveTo(Vector2 target, float moveSpeed)
    {
        speed = moveSpeed * speedScale;
        bool sameTarget = (target - destination).sqrMagnitude < 0.25f;
        if (sameTarget && (HasArrived || IsMoving)) return;
        destination = target;
        HasArrived = false;
        IsMoving = true;
        if (repathTimer <= 0f || path.Count == 0) RecalculatePath();
        else pathOutdated = true;
    }

    public void Stop()
    {
        IsMoving = false;
        HasArrived = false;
        destination = new Vector2(float.MaxValue, 0f); // aynı hedefe tekrar gidilebilsin
        path.Clear();
    }

    // ---- Bakış yönü ----
    public void SetLookTarget(Transform target) => lookTarget = target;
    public void ClearLookTarget() => lookTarget = null;

    public void LookAt(Vector2 point)
    {
        Vector2 d = point - rb.position;
        if (d.sqrMagnitude > 0.01f) desiredFacing = d.normalized;
    }

    // Olduğu yerde sağa sola bakınma (t: durumun geri sayımı)
    public void LookAround(float t)
    {
        float angle = Mathf.Sin(t * 3.2f + lookSeed) * 95f * Time.deltaTime;
        desiredFacing = Quaternion.Euler(0f, 0f, angle) * desiredFacing;
    }

    private void FixedUpdate()
    {
        if (!GameStateManager.IsPlaying)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        repathTimer -= Time.fixedDeltaTime;
        if (IsMoving && repathTimer <= 0f) RecalculatePath();

        Vector2 desired = IsMoving ? FollowPath() : Vector2.zero;
        if (IsMoving) desired = Vector2.ClampMagnitude(desired + Separation() * speed, speed);
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, desired, acceleration * Time.fixedDeltaTime);
        CheckStuck();
        UpdateFacing(desired);
    }

    private Vector2 FollowPath()
    {
        if (pathIndex >= path.Count) { Arrive(); return Vector2.zero; }
        Vector2 toWaypoint = path[pathIndex] - rb.position;
        if (toWaypoint.magnitude > waypointTolerance) return toWaypoint.normalized * speed;
        pathIndex++;
        if (pathIndex < path.Count) return (path[pathIndex] - rb.position).normalized * speed; // köşede duraksama
        Arrive();
        return Vector2.zero;
    }

    // Sürü davranışı (separation): düşmanlar üst üste binmesin diye birbirinden hafifçe uzaklaşır.
    private Vector2 Separation()
    {
        Vector2 push = Vector2.zero;
        foreach (EnemyBase other in EnemyBase.All)
        {
            if (other.Mover == this) continue;
            Vector2 away = rb.position - (Vector2)other.transform.position;
            float d = away.magnitude;
            if (d > 0.01f && d < separationRadius) push += away / d * (1f - d / separationRadius);
        }
        return push;
    }

    // Köşeye takıldıysa (gitmek istiyor ama ilerlemiyor) yolu ızgara üzerinden yeniden iste.
    private void CheckStuck()
    {
        bool blocked = IsMoving && rb.linearVelocity.magnitude < speed * 0.15f;
        stuckTimer = blocked ? stuckTimer + Time.fixedDeltaTime : 0f;
        if (stuckTimer < 0.7f) return;
        stuckTimer = 0f;
        RecalculatePath(allowDirect: false);
    }

    private void UpdateFacing(Vector2 velocity)
    {
        if (lookTarget != null) LookAt(lookTarget.position);
        else if (velocity.sqrMagnitude > 0.05f) desiredFacing = velocity.normalized;
        float current = Mathf.Atan2(Facing.y, Facing.x) * Mathf.Rad2Deg;
        float wanted = Mathf.Atan2(desiredFacing.y, desiredFacing.x) * Mathf.Rad2Deg;
        float angle = Mathf.MoveTowardsAngle(current, wanted, turnSpeed * Time.fixedDeltaTime) * Mathf.Deg2Rad;
        Facing = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }

    // Yol bitti. Bu arada hedef değiştiyse aslında varılmadı: beklemeden yeni hedefe yol iste.
    private void Arrive()
    {
        if (pathOutdated) { RecalculatePath(); return; }
        HasArrived = true;
        IsMoving = false;
    }

    private void RecalculatePath(bool allowDirect = true)
    {
        repathTimer = repathInterval;
        pathOutdated = false;
        path.Clear();
        pathIndex = 0;

        Vector2 from = rb.position;
        if (allowDirect && HasClearLine(from, destination)) { path.Add(destination); return; }
        if (PathGrid.Instance == null) return;

        List<Vector2> raw = PathGrid.Instance.FindPath(from, destination);
        if (raw == null || raw.Count == 0) return;
        Smooth(from, raw);
    }

    // İp gerdirme (string pulling): araya duvar girmeyen en uzak noktaya düz git, gereksiz ara noktaları at.
    private void Smooth(Vector2 from, List<Vector2> raw)
    {
        Vector2 anchor = from;
        int i = 0;
        while (i < raw.Count)
        {
            int furthest = i;
            for (int j = Mathf.Min(raw.Count - 1, i + 12); j > i; j--)
                if (HasClearLine(anchor, raw[j])) { furthest = j; break; }
            path.Add(raw[furthest]);
            anchor = raw[furthest];
            i = furthest + 1;
        }
    }

    private bool HasClearLine(Vector2 from, Vector2 to)
    {
        Vector2 d = to - from;
        float distance = d.magnitude;
        return distance < 0.01f || Physics2D.CircleCast(from, bodyRadius, d / distance, distance, obstacleMask).collider == null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        for (int i = pathIndex; i < path.Count; i++)
            Gizmos.DrawLine(i == pathIndex ? (Vector2)transform.position : path[i - 1], path[i]);
    }
}
