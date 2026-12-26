using System.Collections.Generic;
using UnityEngine;

// Düşmanın hareket "motoru": hedefe A* yolu ister ve Rigidbody2D ile waypoint'leri takip eder.
// Hedef açıkça görünüyorsa (arada duvar yoksa) A*'a gerek duymadan düz gider -> daha doğal hareket.
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPathFollower : MonoBehaviour
{
    [SerializeField] private float waypointTolerance = 0.15f;
    [SerializeField] private float bodyRadius = 0.35f;   // CircleCast için (collider yarıçapı kadar)
    [SerializeField] private LayerMask obstacleMask;      // Wall

    private Rigidbody2D rb;
    private readonly List<Vector2> path = new List<Vector2>();
    private int pathIndex;
    private Vector2 destination;
    private float speed;
    private float repathInterval = 0.35f;
    private float repathTimer;
    private Transform lookTarget;

    public bool IsMoving { get; private set; }
    public bool HasArrived { get; private set; } = true;
    public Vector2 Facing { get; private set; } = Vector2.down;
    public IReadOnlyList<Vector2> CurrentPath => path;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetRepathInterval(float interval) => repathInterval = interval;

    // Her frame çağrılabilir: yol sadece hedef belirgin şekilde değiştiyse ve süre dolduysa yeniden hesaplanır.
    public void MoveTo(Vector2 target, float moveSpeed)
    {
        speed = moveSpeed;
        bool sameTarget = (target - destination).sqrMagnitude < 0.25f;
        if (sameTarget && HasArrived) return;   // zaten vardık, bekle

        if (!sameTarget || !IsMoving)
        {
            destination = target;
            HasArrived = false;
            IsMoving = true;
            if (repathTimer <= 0f || path.Count == 0) RecalculatePath();
        }
    }

    public void Stop()
    {
        IsMoving = false;
        path.Clear();
        rb.linearVelocity = Vector2.zero;
    }

    // Saldırı sırasında oyuncuya bakmak için (hareket yönü yerine).
    public void SetLookTarget(Transform target) => lookTarget = target;
    public void ClearLookTarget() => lookTarget = null;

    private void FixedUpdate()
    {
        if (!GameStateManager.IsPlaying) return;

        repathTimer -= Time.fixedDeltaTime;
        if (IsMoving && repathTimer <= 0f) RecalculatePath();

        Vector2 position = rb.position;
        Vector2 velocity = Vector2.zero;

        if (IsMoving && pathIndex < path.Count)
        {
            Vector2 waypoint = path[pathIndex];
            Vector2 toWaypoint = waypoint - position;

            if (toWaypoint.magnitude <= waypointTolerance)
            {
                pathIndex++;
                if (pathIndex >= path.Count) Arrive();
            }
            else
            {
                velocity = toWaypoint.normalized * speed;
            }
        }
        else if (IsMoving)
        {
            Arrive();
        }

        rb.linearVelocity = velocity;

        // Bakış yönü: önce lookTarget, yoksa hareket yönü
        if (lookTarget != null)
        {
            Vector2 toTarget = (Vector2)lookTarget.position - position;
            if (toTarget.sqrMagnitude > 0.001f) Facing = toTarget.normalized;
        }
        else if (velocity.sqrMagnitude > 0.01f)
        {
            Facing = velocity.normalized;
        }
    }

    private void Arrive()
    {
        HasArrived = true;
        IsMoving = false;
        rb.linearVelocity = Vector2.zero;
    }

    private void RecalculatePath()
    {
        repathTimer = repathInterval;
        path.Clear();
        pathIndex = 0;

        Vector2 from = rb.position;

        // Kısa yol: hedef doğrudan görünüyorsa düz git
        if (HasClearLine(from, destination))
        {
            path.Add(destination);
            return;
        }

        if (PathGrid.Instance == null) return;
        List<Vector2> newPath = PathGrid.Instance.FindPath(from, destination);
        if (newPath == null || newPath.Count == 0) return;

        path.AddRange(newPath);
        path[path.Count - 1] = destination;          // son nokta: gerçek hedef
        if (path.Count > 1) pathIndex = 1;           // ilk nokta kendi hücremiz, atla
    }

    private bool HasClearLine(Vector2 from, Vector2 to)
    {
        Vector2 dir = to - from;
        float dist = dir.magnitude;
        if (dist < 0.01f) return true;
        return Physics2D.CircleCast(from, bodyRadius, dir / dist, dist, obstacleMask).collider == null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        for (int i = pathIndex; i < path.Count; i++)
        {
            Vector2 a = i == pathIndex ? (Vector2)transform.position : path[i - 1];
            Gizmos.DrawLine(a, path[i]);
        }
    }
}
