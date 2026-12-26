using UnityEngine;

// Devriye: noktalar arasında yürür. Oyuncuyu göz ucuyla görürse durup o yöne bakar;
// şüphe eşiğini geçerse bakmaya gider, tam fark ederse saldırır.
public class PatrolState : EnemyState<EnemyBase>
{
    private const float NoticeThreshold = 0.12f;
    private Vector2 target;
    private float waitTimer;

    public override string Name => "Devriye";
    public PatrolState(EnemyBase enemy) : base(enemy) { }

    public override void Enter()
    {
        Enemy.SetThreat(ThreatLevel.Calm);
        target = Enemy.GetNextPatrolPoint();
        waitTimer = 0f;
    }

    public override void Tick()
    {
        EnemySenses senses = Enemy.Senses;
        if (senses.Awareness >= 1f) { Enemy.SpotPlayer(); return; }
        if (senses.Awareness >= EnemySenses.SuspicionThreshold && Enemy.Investigate(senses.LastKnownPlayerPosition)) return;

        if (senses.CanSeePlayer && senses.Awareness > NoticeThreshold) // "Orada bir şey mi var?"
        {
            Enemy.Mover.Stop();
            Enemy.Mover.LookAt(Enemy.Player.position);
            return;
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f) target = Enemy.GetNextPatrolPoint();
            return;
        }

        Enemy.Mover.MoveTo(target, Enemy.Data.patrolSpeed);
        if (!Enemy.Mover.HasArrived) return;
        Enemy.Mover.Stop();
        waitTimer = Enemy.Data.patrolWaitTime;
    }

    public override void Exit() => Enemy.Mover.Stop();
}
