using UnityEngine;

// Enemy 2: Patrol -> Attack (mesafe koruyup mermi atar) -> Flee (çok yakınsan veya flaş yerse).
public class PhantomWisp : EnemyBase
{
    [SerializeField] private PhantomWispData data;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float muzzleOffset = 0.6f;

    public override EnemyData Data => data;
    public PhantomWispData WispData => data;

    public PatrolState PatrolState { get; private set; }
    public WispAttackState AttackState { get; private set; }
    public WispFleeState FleeState { get; private set; }

    protected override void BuildStates()
    {
        PatrolState = new PatrolState(this);
        AttackState = new WispAttackState(this);
        FleeState = new WispFleeState(this);

        Machine.ChangeState(PatrolState);
    }

    public override void OnPlayerSpotted()
    {
        Sfx.Play(SfxId.WispAlert, transform.position);
        Machine.ChangeState(AttackState);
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

        Vector2 dir = ((Vector2)Player.position - (Vector2)transform.position).normalized;
        Vector2 spawnPos = (Vector2)transform.position + dir * muzzleOffset;

        Projectile p = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        p.Launch(dir, data.projectileSpeed, data.projectileDamage);
        Sfx.Play(SfxId.WispShoot, transform.position);
    }
}
