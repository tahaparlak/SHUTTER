using UnityEngine;

// Enemy 1: Patrol -> Chase -> Attack, flaş yerse -> Stunned.
public class ShadowGuard : EnemyBase
{
    [SerializeField] private ShadowGuardData data;

    public override EnemyData Data => data;
    public ShadowGuardData GuardData => data;

    public PatrolState PatrolState { get; private set; }
    public GuardChaseState ChaseState { get; private set; }
    public GuardAttackState AttackState { get; private set; }
    public GuardStunnedState StunnedState { get; private set; }

    protected override void BuildStates()
    {
        PatrolState = new PatrolState(this);
        ChaseState = new GuardChaseState(this);
        AttackState = new GuardAttackState(this);
        StunnedState = new GuardStunnedState(this);

        Machine.ChangeState(PatrolState);
    }

    public override void OnPlayerSpotted()
    {
        Sfx.Play(SfxId.GuardAlert, transform.position);
        Machine.ChangeState(ChaseState);
    }

    protected override void ReactToFlash(Vector2 origin) => Machine.ChangeState(StunnedState);
}
