// Uykuda: sıradan bir heykel gibi durur. Oyuncu yeterince yakında ve görünürken uyanır.
public class SentinelDormantState : EnemyState<HorusSentinel>
{
    public override string Name => "Uykuda";
    public SentinelDormantState(HorusSentinel sentinel) : base(sentinel) { }

    public override void Enter() => Enemy.SetThreat(ThreatLevel.Calm);

    public override void Tick()
    {
        if (Enemy.Senses.DistanceToPlayer > Enemy.SentinelData.wakeDistance) return;
        if (Enemy.Senses.CanSeePlayer) Enemy.SpotPlayer();
    }
}
