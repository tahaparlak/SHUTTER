using UnityEngine;

// Düşman 1 - Anubis Muhafızı: Devriye -> (Şüphe) -> Kovalama -> Saldırı; kaybederse Arama; flaş yerse Sersem.
public class ShadowGuard : EnemyBase
{
    [SerializeField] private ShadowGuardData data;

    public override EnemyData Data => data;
    public ShadowGuardData GuardData => data;
    public GuardChaseState ChaseState { get; private set; }
    public GuardAttackState AttackState { get; private set; }
    public GuardStunnedState StunnedState { get; private set; }

    protected override IState HostileState => ChaseState;

    protected override void BuildStates()
    {
        ChaseState = new GuardChaseState(this);
        AttackState = new GuardAttackState(this);
        StunnedState = new GuardStunnedState(this);
    }

    protected override void ReactToFlash(Vector2 origin) => Machine.ChangeState(StunnedState);
}
