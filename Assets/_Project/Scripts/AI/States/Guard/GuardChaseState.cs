using UnityEngine;

// Oyuncuyu A* ile kovalar. Görürse güncel konuma, göremezse son görüldüğü yere gider.
// loseSightTime boyunca göremezse devriyeye döner.
public class GuardChaseState : IState
{
    private readonly ShadowGuard guard;

    public string Name => "Takip";

    public GuardChaseState(ShadowGuard guard)
    {
        this.guard = guard;
    }

    public void Enter()
    {
        guard.SetVisionMode(VisionConeRenderer.Mode.Alert);
    }

    public void Tick()
    {
        EnemySenses senses = guard.Senses;

        if (senses.CanSeePlayer)
        {
            if (senses.DistanceToPlayer <= guard.GuardData.attackRange)
            {
                guard.Machine.ChangeState(guard.AttackState);
                return;
            }
            guard.Mover.MoveTo(guard.Player.position, guard.GuardData.chaseSpeed);
        }
        else if (senses.TimeSinceLastSeen > guard.Data.loseSightTime)
        {
            guard.Machine.ChangeState(guard.PatrolState);
        }
        else
        {
            guard.Mover.MoveTo(senses.LastKnownPlayerPosition, guard.GuardData.chaseSpeed);
        }
    }

    public void Exit()
    {
        guard.Mover.Stop();
    }
}
