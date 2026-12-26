// Kovalama: oyuncuyu A* ile izler. Görürse güncel konuma, göremezse son görüldüğü yere gider.
// loseSightTime boyunca göremezse aramaya geçer.
public class GuardChaseState : EnemyState<ShadowGuard>
{
    public override string Name => "Kovalama";
    public GuardChaseState(ShadowGuard guard) : base(guard) { }

    public override void Enter() => Enemy.SetThreat(ThreatLevel.Hostile);

    public override void Tick()
    {
        EnemySenses senses = Enemy.Senses;
        if (senses.CanSeePlayer)
        {
            if (senses.DistanceToPlayer <= Enemy.GuardData.attackRange) Enemy.Machine.ChangeState(Enemy.AttackState);
            else Enemy.Mover.MoveTo(Enemy.Player.position, Enemy.GuardData.chaseSpeed);
        }
        else if (senses.TimeSinceLastSeen > Enemy.Data.loseSightTime) Enemy.Machine.ChangeState(Enemy.SearchState);
        else Enemy.Mover.MoveTo(senses.LastKnownPlayerPosition, Enemy.GuardData.chaseSpeed);
    }

    public override void Exit() => Enemy.Mover.Stop();
}
