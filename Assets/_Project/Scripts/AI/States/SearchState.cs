using UnityEngine;

// Arama: kovaladığı oyuncuyu kaybeden düşman, son görülen yerin çevresindeki rastgele noktaları yoklar.
public class SearchState : EnemyState<EnemyBase>
{
    private Vector2 center, point;
    private float timer, lookTimer;

    public override string Name => "Arama";
    public SearchState(EnemyBase enemy) : base(enemy) { }

    public override void Enter()
    {
        Enemy.SetThreat(ThreatLevel.Suspicious);
        Sfx.Play(SfxId.GuardHuh, Enemy.transform.position);
        center = Enemy.Senses.LastKnownPlayerPosition;
        point = PathGrid.Instance != null ? PathGrid.Instance.GetNearestWalkablePoint(center) : center;
        timer = Enemy.Data.searchTime;
        lookTimer = 0.9f;
    }

    public override void Tick()
    {
        if (Enemy.Senses.Awareness >= 1f) { Enemy.SpotPlayer(); return; }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Enemy.Senses.Forget();
            Enemy.Machine.ChangeState(Enemy.PatrolState);
            return;
        }

        Enemy.Mover.MoveTo(point, Enemy.Data.investigateSpeed);
        if (!Enemy.Mover.HasArrived) return;
        Enemy.Mover.LookAround(lookTimer);
        lookTimer -= Time.deltaTime;
        if (lookTimer > 0f) return;
        lookTimer = 0.9f;
        if (PathGrid.Instance != null) point = PathGrid.Instance.GetRandomWalkablePoint(center, Enemy.Data.searchRadius);
    }

    public override void Exit() => Enemy.Mover.Stop();
}
