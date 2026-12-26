using UnityEngine;

// Tehditten (oyuncu veya flaş) uzaklaşan yürünebilir bir noktaya kaçar.
// Süre dolunca oyuncuyu görüyorsa Attack'a, görmüyorsa Patrol'e döner.
public class WispFleeState : IState
{
    private readonly PhantomWisp wisp;
    private Vector2 threatPosition;
    private Vector2 fleeTarget;
    private float timer;

    public string Name => "Kaçış";

    public WispFleeState(PhantomWisp wisp)
    {
        this.wisp = wisp;
    }

    // Kaçmadan önce neyden kaçacağını belirt.
    public void SetThreat(Vector2 position) => threatPosition = position;

    public void Enter()
    {
        timer = wisp.WispData.fleeDuration;
        wisp.SetVisionMode(VisionConeRenderer.Mode.Disabled);
        wisp.FlashColor(new Color(0.6f, 1f, 0.9f), 0.25f);

        Vector2 myPos = wisp.transform.position;
        Vector2 away = myPos - threatPosition;
        if (away.sqrMagnitude < 0.01f) away = Random.insideUnitCircle;
        Vector2 rawTarget = myPos + away.normalized * wisp.WispData.fleeDistance;

        fleeTarget = PathGrid.Instance != null ? PathGrid.Instance.GetNearestWalkablePoint(rawTarget) : rawTarget;
    }

    public void Tick()
    {
        wisp.Mover.MoveTo(fleeTarget, wisp.WispData.fleeSpeed);

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        bool canFight = wisp.Senses.CanSeePlayer && wisp.Senses.DistanceToPlayer >= wisp.WispData.tooCloseDistance;
        wisp.Machine.ChangeState(canFight ? wisp.AttackState : wisp.PatrolState);
    }

    public void Exit()
    {
        wisp.Mover.Stop();
    }
}
