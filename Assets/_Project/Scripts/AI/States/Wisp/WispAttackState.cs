using UnityEngine;

// Menzilli saldırı: tercih edilen mesafeyi korur (uzaksa yaklaşır, yakınsa geri çekilir) ve ateş eder.
// Oyuncu çok yaklaşırsa Flee'ye, uzun süre göremezse Patrol'e geçer.
public class WispAttackState : IState
{
    private const float DistanceTolerance = 0.75f;

    private readonly PhantomWisp wisp;
    private float fireTimer;

    public string Name => "Saldırı";

    public WispAttackState(PhantomWisp wisp)
    {
        this.wisp = wisp;
    }

    public void Enter()
    {
        wisp.SetVisionMode(VisionConeRenderer.Mode.Alert);
        wisp.Mover.SetLookTarget(wisp.Player);
        fireTimer = wisp.WispData.fireCooldown * 0.5f; // görür görmez değil, kısa gecikmeyle ilk atış
    }

    public void Tick()
    {
        PhantomWispData d = wisp.WispData;
        EnemySenses senses = wisp.Senses;

        if (!senses.CanSeePlayer)
        {
            if (senses.TimeSinceLastSeen > d.loseSightTime) wisp.Machine.ChangeState(wisp.PatrolState);
            else wisp.Mover.MoveTo(senses.LastKnownPlayerPosition, d.combatMoveSpeed);
            return;
        }

        float distance = senses.DistanceToPlayer;
        if (distance < d.tooCloseDistance)
        {
            wisp.FleeState.SetThreat(wisp.Player.position);
            wisp.Machine.ChangeState(wisp.FleeState);
            return;
        }

        // Mesafe koruma
        Vector2 myPos = wisp.transform.position;
        Vector2 playerPos = wisp.Player.position;
        if (distance > d.preferredDistance + DistanceTolerance)
        {
            wisp.Mover.MoveTo(playerPos, d.combatMoveSpeed);
        }
        else if (distance < d.preferredDistance - DistanceTolerance)
        {
            Vector2 away = (myPos - playerPos).normalized;
            wisp.Mover.MoveTo(myPos + away * 1.5f, d.combatMoveSpeed);
        }
        else
        {
            wisp.Mover.Stop();
        }

        // Ateş
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            wisp.FireAtPlayer();
            fireTimer = d.fireCooldown;
        }
    }

    public void Exit()
    {
        wisp.Mover.ClearLookTarget();
        wisp.Mover.Stop();
    }
}
