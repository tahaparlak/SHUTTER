// Sinsi takip: yalnızca oyuncu bakmıyorken hareket eder. Bakıldığı an donar.
public class SentinelStalkState : EnemyState<HorusSentinel>
{
    public override string Name => "Sinsi Takip";
    public SentinelStalkState(HorusSentinel sentinel) : base(sentinel) { }

    public override void Enter()
    {
        Enemy.SetThreat(ThreatLevel.Hostile);
        Enemy.Visual.SetStunned(false);
    }

    public override void Tick()
    {
        if (Enemy.IsWatched()) { Enemy.Machine.ChangeState(Enemy.FrozenState); return; }
        // Duvarın arkasında olsan da izini bilir: tehdidi hız değil, süreklilik yaratır.
        if (Enemy.Senses.DistanceToPlayer <= Enemy.SentinelData.attackRange && Enemy.Senses.CanSeePlayer)
            Enemy.Machine.ChangeState(Enemy.AttackState);
        else Enemy.Mover.MoveTo(Enemy.Player.position, Enemy.SentinelData.stalkSpeed);
    }

    public override void Exit() => Enemy.Mover.Stop();
}
