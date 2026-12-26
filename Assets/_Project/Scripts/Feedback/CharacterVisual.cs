using UnityEngine;

// Karakterin Animator'ünü sürer: bakış yönü (ön/yan/arka), yürüme, saldırı, sersemleme, hasar ve ölüm.
// Kararları vermez; yalnızca oyun kodunun durumunu animasyon parametrelerine çevirir.
[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class CharacterVisual : MonoBehaviour
{
    private static readonly int DirId = Animator.StringToHash("Dir");        // 0 ön, 1 yan, 2 arka
    private static readonly int MovingId = Animator.StringToHash("Moving");
    private static readonly int WalkSpeedId = Animator.StringToHash("WalkSpeed");
    private static readonly int AttackId = Animator.StringToHash("Attack");
    private static readonly int AttackSpeedId = Animator.StringToHash("AttackSpeed");
    private static readonly int StunnedId = Animator.StringToHash("Stunned");
    private static readonly int HitId = Animator.StringToHash("Hit");
    private static readonly int FlashId = Animator.StringToHash("Flash");
    private static readonly int DeadId = Animator.StringToHash("Dead");

    [Tooltip("Yürüme animasyonunun 1x oynadığı hız (birim/sn)")]
    [SerializeField] private float referenceSpeed = 3f;
    [Tooltip("Saldırı klibinde vuruş karesine kadar geçen süre (sn)")]
    [SerializeField] private float attackClipWindup = 0.3f;
    [SerializeField] private GameObject[] hideOnDeath = new GameObject[0];

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private PlayerAim aim;
    private EnemyPathFollower follower;
    private PlayerHealth health;
    private FlashCamera flashCamera;
    private bool vertical = true;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponentInParent<Rigidbody2D>();
        aim = GetComponentInParent<PlayerAim>();
        follower = GetComponentInParent<EnemyPathFollower>();
        health = GetComponentInParent<PlayerHealth>();
        flashCamera = GetComponentInParent<FlashCamera>();
    }

    private void OnEnable()
    {
        if (health != null) { health.OnDamaged += PlayHit; health.OnDied += PlayDeath; }
        if (flashCamera != null) flashCamera.OnFlashFired += PlayFlash;
    }

    private void OnDisable()
    {
        if (health != null) { health.OnDamaged -= PlayHit; health.OnDied -= PlayDeath; }
        if (flashCamera != null) flashCamera.OnFlashFired -= PlayFlash;
    }

    private void Update()
    {
        Vector2 facing = aim != null ? aim.AimDirection : follower != null ? follower.Facing : Vector2.down;
        // Çapraz bakarken iki görünüm arasında titremesin diye eşik, mevcut yöne göre kayar (histerezis).
        float bias = vertical ? 0.8f : 1.25f;
        vertical = Mathf.Abs(facing.y) > Mathf.Abs(facing.x) * bias;
        animator.SetFloat(DirId, vertical ? (facing.y > 0f ? 2f : 0f) : 1f);
        spriteRenderer.flipX = !vertical && facing.x < 0f;

        float speed = rb.linearVelocity.magnitude;
        animator.SetBool(MovingId, speed > 0.25f);
        animator.SetFloat(WalkSpeedId, Mathf.Clamp(speed / referenceSpeed, 0.5f, 2.2f));
    }

    // windup: oyun kuralındaki uyarı süresi; klip buna göre hızlanıp yavaşlar, vuruş karesi tam zamanında gelir.
    public void PlayAttack(float windup)
    {
        animator.SetFloat(AttackSpeedId, attackClipWindup / Mathf.Max(0.05f, windup));
        animator.SetTrigger(AttackId);
    }

    public void SetStunned(bool stunned)
    {
        if (stunned) animator.ResetTrigger(AttackId);
        animator.SetBool(StunnedId, stunned);
    }

    private void PlayHit() { if (!health.IsDead) animator.SetTrigger(HitId); }
    private void PlayFlash() => animator.SetTrigger(FlashId);

    private void PlayDeath()
    {
        foreach (GameObject part in hideOnDeath) part.SetActive(false); // eldeki makine havada kalmasın
        animator.SetBool(DeadId, true);
        spriteRenderer.flipX = false;
        enabled = false;
    }
}
