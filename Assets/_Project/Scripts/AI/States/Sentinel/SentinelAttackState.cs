using UnityEngine;

// Taş yumruk: kısa uyarıdan sonra vurur, sonra uzun süre toparlanır. Uyarı sırasında ona bakarsan yine donar.
public class SentinelAttackState : EnemyState<HorusSentinel>
{
    private float timer;
    private bool hasStruck;

    public override string Name => "Saldırı";
    public SentinelAttackState(HorusSentinel sentinel) : base(sentinel) { }

    public override void Enter()
    {
        Enemy.SetThreat(ThreatLevel.Hostile);
        Enemy.Mover.Stop();
        Enemy.Mover.LookAt(Enemy.Player.position);
        timer = Enemy.SentinelData.attackWindup;
        hasStruck = false;
        Enemy.Visual.PlayAttack(timer);
    }

    public override void Tick()
    {
        if (!hasStruck && Enemy.IsWatched()) { Enemy.Machine.ChangeState(Enemy.FrozenState); return; }
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        if (hasStruck) { Enemy.Machine.ChangeState(Enemy.StalkState); return; }

        hasStruck = true;
        timer = Enemy.SentinelData.attackCooldown;
        Sfx.Play(SfxId.SentinelSmash, Enemy.transform.position);
        if (Enemy.Senses.DistanceToPlayer <= Enemy.SentinelData.attackRange + 0.35f)
            Enemy.PlayerDamageable?.TakeDamage(Enemy.SentinelData.attackDamage, Enemy.transform.position);
    }
}
