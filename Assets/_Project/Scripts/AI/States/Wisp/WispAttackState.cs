using UnityEngine;

// Menzilli saldırı: tercih edilen mesafeyi korur (uzaksa yaklaşır, yakınsa geri çekilir) ve ateş eder.
// Oyuncu çok yaklaşırsa kaçar, uzun süre göremezse aramaya geçer.
public class WispAttackState : EnemyState<PhantomWisp>
{
    private const float DistanceTolerance = 0.75f;
    private float fireTimer;
    private bool casting;

    public override string Name => "Saldırı";
    public WispAttackState(PhantomWisp wisp) : base(wisp) { }

    public override void Enter()
    {
        Enemy.SetThreat(ThreatLevel.Hostile);
        Enemy.Mover.SetLookTarget(Enemy.Player);
        fireTimer = Enemy.WispData.fireCooldown * 0.5f; // görür görmez değil, kısa gecikmeyle ilk atış
        casting = false;
    }

    public override void Tick()
    {
        PhantomWispData d = Enemy.WispData;
        EnemySenses senses = Enemy.Senses;
        if (!senses.CanSeePlayer)
        {
            casting = false;
            if (senses.TimeSinceLastSeen > d.loseSightTime) Enemy.Machine.ChangeState(Enemy.SearchState);
            else Enemy.Mover.MoveTo(senses.LastKnownPlayerPosition, d.combatMoveSpeed);
            return;
        }

        float distance = senses.DistanceToPlayer;
        if (distance < d.tooCloseDistance)
        {
            Enemy.FleeState.SetThreat(Enemy.Player.position);
            Enemy.Machine.ChangeState(Enemy.FleeState);
            return;
        }

        KeepDistance(distance, d);
        TickFire(d);
    }

    private void KeepDistance(float distance, PhantomWispData d)
    {
        Vector2 me = Enemy.transform.position, player = Enemy.Player.position;
        if (casting) Enemy.Mover.Stop();
        else if (distance > d.preferredDistance + DistanceTolerance) Enemy.Mover.MoveTo(player, d.combatMoveSpeed);
        else if (distance < d.preferredDistance - DistanceTolerance)
            Enemy.Mover.MoveTo(me + (me - player).normalized * 1.5f, d.combatMoveSpeed);
        else Enemy.Mover.Stop();
    }

    private void TickFire(PhantomWispData d)
    {
        fireTimer -= Time.deltaTime;
        if (!casting && fireTimer <= d.castTime) // toplanma: oyuncu atışın geleceğini görür
        {
            casting = true;
            Enemy.Visual.PlayAttack(d.castTime);
        }
        if (fireTimer > 0f) return;
        casting = false;
        fireTimer = d.fireCooldown;
        Enemy.FireAtPlayer();
    }

    public override void Exit()
    {
        Enemy.Mover.ClearLookTarget();
        Enemy.Mover.Stop();
    }
}
