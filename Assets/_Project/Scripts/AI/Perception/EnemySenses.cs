using UnityEngine;

// Görüş algılama: menzil + görüş açısı + Raycast2D ile görüş hattı (duvar arkasını görmez).
// Kendi Update'i yok; EnemyBase her frame Refresh() çağırır (çalışma sırası belli olsun diye).
public class EnemySenses : MonoBehaviour
{
    [SerializeField] private LayerMask obstacleMask; // Wall

    private EnemyData data;
    private EnemyPathFollower mover;

    public Transform Player { get; private set; }
    public LayerMask ObstacleMask => obstacleMask;
    public bool CanSeePlayer { get; private set; }
    public Vector2 LastKnownPlayerPosition { get; private set; }
    public float TimeSinceLastSeen { get; private set; } = float.MaxValue;

    public float DistanceToPlayer =>
        Player != null ? Vector2.Distance(transform.position, Player.position) : float.MaxValue;

    public void Init(EnemyData enemyData, Transform player, EnemyPathFollower pathFollower)
    {
        data = enemyData;
        Player = player;
        mover = pathFollower;
    }

    public void Refresh()
    {
        CanSeePlayer = CheckLineOfSight();

        if (CanSeePlayer)
        {
            LastKnownPlayerPosition = Player.position;
            TimeSinceLastSeen = 0f;
        }
        else
        {
            TimeSinceLastSeen += Time.deltaTime;
        }
    }

    private bool CheckLineOfSight()
    {
        if (Player == null || data == null) return false;

        Vector2 origin = transform.position;
        Vector2 toPlayer = (Vector2)Player.position - origin;
        float distance = toPlayer.magnitude;
        if (distance < 0.01f) return true;

        // 1) Menzil
        if (distance > data.viewDistance) return false;

        // 2) Görüş açısı (çok yakınsa açı önemsiz)
        if (distance > data.proximityRadius &&
            Vector2.Angle(mover.Facing, toPlayer) > data.viewAngle * 0.5f)
            return false;

        // 3) Görüş hattı: oyuncuya kadar ışın at, duvara çarparsa göremez
        RaycastHit2D hit = Physics2D.Raycast(origin, toPlayer / distance, distance, obstacleMask);
        return hit.collider == null;
    }

    private void OnDrawGizmosSelected()
    {
        if (data == null) return;
        Gizmos.color = CanSeePlayer ? Color.red : Color.gray;
        Gizmos.DrawWireSphere(transform.position, data.viewDistance);
        if (CanSeePlayer && Player != null) Gizmos.DrawLine(transform.position, Player.position);
    }
}
