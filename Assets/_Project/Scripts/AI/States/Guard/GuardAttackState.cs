using UnityEngine;

// Yakın dövüş saldırısı: önce kısa "windup" (renk uyarısı), sonra vuruş, sonra cooldown.
// Vuruş anında oyuncu hâlâ menzildeyse hasar verir (oyuncunun kaçma şansı var).
public class GuardAttackState : IState
{
    private readonly ShadowGuard guard;
    private float timer;
    private bool hasStruck;

    public string Name => "Saldırı";

    public GuardAttackState(ShadowGuard guard)
    {
        this.guard = guard;
    }

    public void Enter()
    {
        guard.Mover.Stop();
        guard.Mover.SetLookTarget(guard.Player);
        timer = guard.GuardData.attackWindup;
        hasStruck = false;
        guard.FlashColor(new Color(1f, 0.6f, 0.1f), guard.GuardData.attackWindup); // telegraph
    }

    public void Tick()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (!hasStruck)
        {
            hasStruck = true;
            Sfx.Play(SfxId.GuardSwing, guard.transform.position);
            timer = guard.GuardData.attackCooldown;

            bool inRange = guard.Senses.DistanceToPlayer <= guard.GuardData.attackRange + 0.3f;
            if (inRange) guard.PlayerDamageable?.TakeDamage(guard.GuardData.attackDamage, guard.transform.position);
        }
        else
        {
            // Cooldown bitti: kovalamaya dön (yakınsa Chase hemen tekrar Attack'a geçer)
            guard.Machine.ChangeState(guard.ChaseState);
        }
    }

    public void Exit()
    {
        guard.Mover.ClearLookTarget();
    }
}
