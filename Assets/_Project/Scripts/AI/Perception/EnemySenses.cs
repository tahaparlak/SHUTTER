using UnityEngine;

// Düşmanın gözü. İki aşamalıdır:
//  1) Görebiliyor mu? -> menzil + görüş açısı + Raycast2D ile görüş hattı (duvar arkasını görmez)
//  2) Fark etti mi?   -> Awareness (0-1) zamanla dolar: yakınlık, ışık ve sessiz yürüyüş hızını değiştirir.
// Kendi Update'i yok; EnemyBase her karede Refresh() çağırır (çalışma sırası belli olsun diye).
public class EnemySenses : MonoBehaviour
{
    public const float SuspicionThreshold = 0.45f; // bu değerde şüphelenip bakmaya gelir
    private const float ForgetPerSecond = 0.35f;

    [SerializeField] private LayerMask obstacleMask; // Wall

    private EnemyData data;
    private EnemyPathFollower mover;
    private PlayerVisibility visibility;
    private PlayerMovement playerMovement;

    public Transform Player { get; private set; }
    public LayerMask ObstacleMask => obstacleMask;
    public bool CanSeePlayer { get; private set; }
    public float Awareness { get; private set; }
    public Vector2 LastKnownPlayerPosition { get; private set; }
    public float TimeSinceLastSeen { get; private set; } = float.MaxValue;
    public float DistanceToPlayer =>
        Player != null ? Vector2.Distance(transform.position, Player.position) : float.MaxValue;

    public void Init(EnemyData enemyData, Transform player, EnemyPathFollower pathFollower)
    {
        data = enemyData;
        Player = player;
        mover = pathFollower;
        if (player == null) return;
        visibility = player.GetComponent<PlayerVisibility>();
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    public void Refresh(bool alreadyHostile)
    {
        CanSeePlayer = CheckLineOfSight(out bool touching);
        if (!CanSeePlayer)
        {
            TimeSinceLastSeen += Time.deltaTime;
            Awareness = Mathf.MoveTowards(Awareness, 0f, ForgetPerSecond * Time.deltaTime);
            return;
        }

        if (alreadyHostile || touching) Awareness = 1f;
        else
        {
            float light = visibility != null ? visibility.Visibility : 1f;
            Awareness = Mathf.Clamp01(Awareness + DetectionRate(DistanceToPlayer / data.viewDistance, light,
                data.detectionTime, GameSession.Difficulty.detection) * Time.deltaTime);
        }
        // Şüphe eşiğine kadar yerini tam bilmez; eşiği geçince son görülen yer güncellenir.
        if (Awareness < SuspicionThreshold) return;
        LastKnownPlayerPosition = Player.position;
        TimeSinceLastSeen = 0f;
    }

    // Saniyede dolan fark etme miktarı (saf fonksiyon, birim testli).
    // Yakınlık 4 kata, ışık yaklaşık 4 kata kadar fark yaratır.
    public static float DetectionRate(float distance01, float visibility01, float detectionTime, float difficulty)
    {
        float byDistance = Mathf.Lerp(2.4f, 0.6f, Mathf.Clamp01(distance01));
        float byLight = Mathf.Lerp(0.3f, 1.3f, Mathf.Clamp01(visibility01));
        return byDistance * byLight * difficulty / Mathf.Max(0.05f, detectionTime);
    }

    public void Forget() => Awareness = 0f;

    private bool CheckLineOfSight(out bool touching)
    {
        touching = false;
        if (Player == null || data == null) return false;

        Vector2 origin = transform.position;
        Vector2 toPlayer = (Vector2)Player.position - origin;
        float distance = toPlayer.magnitude;
        if (distance < 0.01f) return touching = true;
        // 1) Menzil
        if (distance > data.viewDistance) return false;
        // 2) Görüş açısı (dip dibeyse açı önemsiz; sessiz yaklaşan oyuncu yarı mesafeye kadar sokulabilir)
        bool sneaking = playerMovement != null && playerMovement.IsSneaking;
        touching = distance <= data.proximityRadius * (sneaking ? 0.5f : 1f);
        if (!touching && Vector2.Angle(mover.Facing, toPlayer) > data.viewAngle * 0.5f) return false;
        // 3) Görüş hattı: oyuncuya kadar ışın at, duvara çarparsa göremez
        bool clear = Physics2D.Raycast(origin, toPlayer / distance, distance, obstacleMask).collider == null;
        touching &= clear;
        return clear;
    }

    private void OnDrawGizmosSelected()
    {
        if (data == null) return;
        Gizmos.color = CanSeePlayer ? Color.red : Color.gray;
        Gizmos.DrawWireSphere(transform.position, data.viewDistance);
        if (CanSeePlayer && Player != null) Gizmos.DrawLine(transform.position, Player.position);
    }
}
