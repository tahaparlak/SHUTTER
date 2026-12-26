using UnityEngine;

// Flaş yiyince belirli süre donar: hareket etmez, göremez (görüş konisi kapanır).
public class GuardStunnedState : IState
{
    private readonly ShadowGuard guard;
    private float timer;

    public string Name => "Sersem";

    public GuardStunnedState(ShadowGuard guard)
    {
        this.guard = guard;
    }

    public void Enter()
    {
        timer = guard.GuardData.stunDuration;
        guard.Mover.Stop();
        guard.SetVisionMode(VisionConeRenderer.Mode.Disabled);
        guard.FlashColor(new Color(0.4f, 0.7f, 1f), timer);
        Sfx.Play(SfxId.GuardStunned, guard.transform.position);
    }

    public void Tick()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (guard.Senses.CanSeePlayer) guard.Machine.ChangeState(guard.ChaseState);
        else guard.Machine.ChangeState(guard.PatrolState);
    }

    public void Exit()
    {
        guard.ResetColor();
    }
}
