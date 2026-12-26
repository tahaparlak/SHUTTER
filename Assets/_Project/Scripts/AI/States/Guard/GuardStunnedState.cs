using UnityEngine;

// Sersem: flaş yiyince bir süre hareket etmez ve göremez. Kendine gelince oyuncuyu görüyorsa kovalar, yoksa arar.
public class GuardStunnedState : EnemyState<ShadowGuard>
{
    private float timer;

    public override string Name => "Sersem";
    public GuardStunnedState(ShadowGuard guard) : base(guard) { }

    public override void Enter()
    {
        timer = Enemy.GuardData.stunDuration * GameSession.Difficulty.stunTime;
        Enemy.Mover.Stop();
        Enemy.SetThreat(ThreatLevel.Disabled);
        Enemy.Visual.SetStunned(true);
        Sfx.Play(SfxId.GuardStunned, Enemy.transform.position);
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        if (Enemy.Senses.CanSeePlayer) Enemy.Machine.ChangeState(Enemy.ChaseState);
        else Enemy.Machine.ChangeState(Enemy.SearchState);
    }

    public override void Exit() => Enemy.Visual.SetStunned(false);
}
