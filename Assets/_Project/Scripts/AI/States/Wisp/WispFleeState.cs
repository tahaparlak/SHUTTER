using UnityEngine;

// Kaçış: tehditten (oyuncu veya flaş) uzaklaşan yürünebilir bir noktaya gider.
// Süre dolunca oyuncuyu görüyorsa saldırıya, görmüyorsa devriyeye döner.
public class WispFleeState : EnemyState<PhantomWisp>
{
    private Vector2 threatPosition, target;
    private float timer;

    public override string Name => "Kaçış";
    public WispFleeState(PhantomWisp wisp) : base(wisp) { }

    public void SetThreat(Vector2 position) => threatPosition = position; // kaçmadan önce neyden kaçacağını belirt

    public override void Enter()
    {
        timer = Enemy.WispData.fleeDuration * GameSession.Difficulty.stunTime;
        Enemy.SetThreat(ThreatLevel.Disabled);
        Enemy.Visual.SetStunned(true); // korku pozu

        Vector2 me = Enemy.transform.position;
        Vector2 away = me - threatPosition;
        if (away.sqrMagnitude < 0.01f) away = Random.insideUnitCircle;
        Vector2 raw = me + away.normalized * Enemy.WispData.fleeDistance;
        target = PathGrid.Instance != null ? PathGrid.Instance.GetNearestWalkablePoint(raw) : raw;
    }

    public override void Tick()
    {
        Enemy.Mover.MoveTo(target, Enemy.WispData.fleeSpeed);
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        bool canFight = Enemy.Senses.CanSeePlayer && Enemy.Senses.DistanceToPlayer >= Enemy.WispData.tooCloseDistance;
        if (canFight) Enemy.Machine.ChangeState(Enemy.AttackState);
        else Enemy.Machine.ChangeState(Enemy.PatrolState);
    }

    public override void Exit()
    {
        Enemy.Visual.SetStunned(false);
        Enemy.Mover.Stop();
    }
}
