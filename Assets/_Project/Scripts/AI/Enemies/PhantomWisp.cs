using UnityEngine;

// Düşman 2 - Firavun Hayaleti: Devriye -> Saldırı (mesafe koruyup enerji mermisi atar) -> Kaçış (çok yakınsan veya flaş yerse).
public class PhantomWisp : EnemyBase
{
    [SerializeField] private PhantomWispData data;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float muzzleOffset = 0.6f;

    public override EnemyData Data => data;
    public PhantomWispData WispData => data;
    public WispAttackState AttackState { get; private set; }
    public WispFleeState FleeState { get; private set; }

    protected override IState HostileState => AttackState;
    protected override SfxId SpottedSound => SfxId.WispAlert;
    private Rigidbody2D playerBody;

    protected override void BuildStates()
    {
        AttackState = new WispAttackState(this);
        FleeState = new WispFleeState(this);
        if (Player != null) playerBody = Player.GetComponent<Rigidbody2D>();
    }

    protected override void ReactToFlash(Vector2 origin)
    {
        Sfx.Play(SfxId.WispFlee, transform.position);
        FleeState.SetThreat(origin);
        Machine.ChangeState(FleeState);
    }

    public void FireAtPlayer()
    {
        if (projectilePrefab == null || Player == null) return;

        // Öngörülü nişan: merminin varış süresi kadar sonra oyuncu nerede olacak?
        Vector2 from = transform.position, target = Player.position;
        float travelTime = Vector2.Distance(from, target) / data.projectileSpeed;
        if (playerBody != null) target += playerBody.linearVelocity * (travelTime * data.aimPrediction);
        Vector2 direction = (target - from).normalized;

        int count = Mathf.Max(1, data.projectilesPerShot);
        for (int i = 0; i < count; i++)
        {
            float angle = (i - (count - 1) * 0.5f) * data.spreadAngle; // yelpaze
            Vector2 d = Quaternion.Euler(0f, 0f, angle) * direction;
            Projectile p = PrefabPool.Get(projectilePrefab, from + d * muzzleOffset, Quaternion.identity);
            p.Launch(d, data.projectileSpeed, data.projectileDamage);
        }
        Sfx.Play(SfxId.WispShoot, transform.position);
    }
}
