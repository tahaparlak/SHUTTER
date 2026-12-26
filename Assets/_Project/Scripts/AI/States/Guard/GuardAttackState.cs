using UnityEngine;

// Yakın dövüş: önce mızrağı kaldırır (uyarı süresi), sonra vurur, sonra bekler.
// Vuruş anında oyuncu hâlâ menzildeyse hasar verir (oyuncunun kaçma şansı var).
public class GuardAttackState : EnemyState<ShadowGuard>
{
    private float timer;
    private bool hasStruck;

    public override string Name => "Saldırı";
    public GuardAttackState(ShadowGuard guard) : base(guard) { }

    public override void Enter()
    {
        Enemy.SetThreat(ThreatLevel.Hostile);
        Enemy.Mover.Stop();
        Enemy.Mover.SetLookTarget(Enemy.Player);
        timer = Enemy.GuardData.attackWindup;
        hasStruck = false;
        Enemy.Visual.PlayAttack(Enemy.GuardData.attackWindup);
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        if (hasStruck) // bekleme bitti: kovalamaya dön (yakınsa hemen tekrar saldırır)
        {
            Enemy.Machine.ChangeState(Enemy.ChaseState);
            return;
        }

        hasStruck = true;
        timer = Enemy.GuardData.attackCooldown;
        Enemy.Mover.ClearLookTarget(); // vuruştan sonra dönemez: arkasına kaçmak ödüllendirilir
        Sfx.Play(SfxId.GuardSwing, Enemy.transform.position);
        if (Enemy.Senses.DistanceToPlayer <= Enemy.GuardData.attackRange + 0.35f)
            Enemy.PlayerDamageable?.TakeDamage(Enemy.GuardData.attackDamage, Enemy.transform.position);
    }

    public override void Exit() => Enemy.Mover.ClearLookTarget();
}
