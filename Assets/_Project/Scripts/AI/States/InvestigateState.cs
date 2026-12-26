using UnityEngine;

// Araştırma: şüpheli sese veya görüntüye yürür, varınca etrafına bakınır, bir şey bulamazsa devriyeye döner.
public class InvestigateState : EnemyState<EnemyBase>
{
    private const float ReactionTime = 0.4f; // "Hı?" anı: önce durur ve o yöne döner
    private Vector2 target;
    private float reactionTimer, lookTimer;

    public override string Name => "Araştırma";
    public InvestigateState(EnemyBase enemy) : base(enemy) { }

    public void SetTarget(Vector2 position) =>
        target = PathGrid.Instance != null ? PathGrid.Instance.GetNearestWalkablePoint(position) : position;

    public override void Enter()
    {
        if (Enemy.Threat == ThreatLevel.Calm) Sfx.Play(SfxId.GuardHuh, Enemy.transform.position);
        Enemy.SetThreat(ThreatLevel.Suspicious);
        Enemy.Mover.Stop();
        Enemy.Mover.LookAt(target);
        reactionTimer = ReactionTime;
        lookTimer = Enemy.Data.lookAroundTime;
    }

    public override void Tick()
    {
        EnemySenses senses = Enemy.Senses;
        if (senses.Awareness >= 1f) { Enemy.SpotPlayer(); return; }
        if (senses.CanSeePlayer) target = senses.Player.position; // gördükçe hedefi tazele

        if (reactionTimer > 0f) { reactionTimer -= Time.deltaTime; return; }

        Enemy.Mover.MoveTo(target, Enemy.Data.investigateSpeed);
        if (!Enemy.Mover.HasArrived) return;

        Enemy.Mover.LookAround(lookTimer);
        lookTimer -= Time.deltaTime;
        if (lookTimer <= 0f) Enemy.Machine.ChangeState(Enemy.PatrolState);
    }

    public override void Exit() => Enemy.Mover.Stop();
}
