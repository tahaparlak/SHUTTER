using UnityEngine;

// Donuk: oyuncu bakarken taş kesilir. Flaş yediyse bakılmasa bile bir süre donuk kalır.
public class SentinelFrozenState : EnemyState<HorusSentinel>
{
    private const float ReleaseDelay = 0.25f; // bakış kaçar kaçmaz fırlamasın
    private float holdTimer, releaseTimer;

    public override string Name => "Donuk";
    public SentinelFrozenState(HorusSentinel sentinel) : base(sentinel) { }

    public void HoldFor(float seconds) => holdTimer = seconds;

    public override void Enter()
    {
        Enemy.Mover.Stop();
        Enemy.Visual.SetStunned(true);
        releaseTimer = ReleaseDelay;
        Sfx.Play(SfxId.SentinelFreeze, Enemy.transform.position);
    }

    public override void Tick()
    {
        holdTimer -= Time.deltaTime;
        bool watched = Enemy.IsWatched();
        if (watched) RunStats.AddStaredown(Time.deltaTime);
        if (watched || holdTimer > 0f) { releaseTimer = ReleaseDelay; return; }
        releaseTimer -= Time.deltaTime;
        if (releaseTimer <= 0f) Enemy.Machine.ChangeState(Enemy.StalkState);
    }

    public override void Exit()
    {
        holdTimer = 0f;
        Enemy.Visual.SetStunned(false);
    }
}
