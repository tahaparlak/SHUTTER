using UnityEngine;

// İki düşman tipinin ortak kullandığı devriye durumu.
// Oyuncuyu görünce enemy.OnPlayerSpotted() çağırır; nereye geçileceğine düşman karar verir.
public class PatrolState : IState
{
    private readonly EnemyBase enemy;
    private Vector2 currentTarget;
    private float waitTimer;

    public string Name => "Devriye";

    public PatrolState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void Enter()
    {
        enemy.SetVisionMode(VisionConeRenderer.Mode.Calm);
        currentTarget = enemy.GetNextPatrolPoint();
        waitTimer = 0f;
    }

    public void Tick()
    {
        if (enemy.Senses.CanSeePlayer)
        {
            enemy.OnPlayerSpotted();
            return;
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f) currentTarget = enemy.GetNextPatrolPoint();
            return;
        }

        enemy.Mover.MoveTo(currentTarget, enemy.Data.patrolSpeed);

        if (enemy.Mover.HasArrived)
        {
            enemy.Mover.Stop();
            waitTimer = enemy.Data.patrolWaitTime;
        }
    }

    public void Exit()
    {
        enemy.Mover.Stop();
    }
}
