using UnityEngine;

// Düşman 3 - Horus Nöbetçisi: taş heykel. Oyuncu ona bakarken kıpırdayamaz, bakışını çevirince hızla yaklaşır.
// Uykuda -> Sinsi Takip <-> Donuk -> Saldırı
public class HorusSentinel : EnemyBase
{
    [SerializeField] private SentinelData data;

    public override EnemyData Data => data;
    public SentinelData SentinelData => data;
    public SentinelDormantState DormantState { get; private set; }
    public SentinelStalkState StalkState { get; private set; }
    public SentinelFrozenState FrozenState { get; private set; }
    public SentinelAttackState AttackState { get; private set; }

    private PlayerAim playerAim;

    protected override IState InitialState => DormantState;
    protected override IState HostileState => StalkState;
    protected override SfxId SpottedSound => SfxId.SentinelWake;
    protected override bool CountsAsDetection => false; // heykel zaten uyanacaktı; gizlilik puanını bozmaz

    protected override void BuildStates()
    {
        DormantState = new SentinelDormantState(this);
        StalkState = new SentinelStalkState(this);
        FrozenState = new SentinelFrozenState(this);
        AttackState = new SentinelAttackState(this);
        if (Player != null) playerAim = Player.GetComponent<PlayerAim>();
    }

    // Oyuncu şu an heykele bakıyor mu? (mesafe + bakış açısı + arada duvar olmaması)
    public bool IsWatched()
    {
        if (playerAim == null) return false;
        Vector2 toMe = transform.position - Player.position;
        if (!IsInGaze(playerAim.AimDirection, toMe, data.gazeHalfAngle, data.gazeDistance)) return false;
        return Physics2D.Linecast(Player.position, transform.position, Senses.ObstacleMask).collider == null;
    }

    public static bool IsInGaze(Vector2 aim, Vector2 toTarget, float halfAngle, float maxDistance) =>
        toTarget.magnitude <= maxDistance && Vector2.Angle(aim, toTarget) <= halfAngle;

    public override bool Investigate(Vector2 position) => false; // taş kulak: ses ve uyarı onu etkilemez

    protected override void ReactToFlash(Vector2 origin)
    {
        if (Machine.CurrentState == DormantState) return; // uyuyan heykel flaşla uyanmaz
        Machine.ChangeState(FrozenState);
        FrozenState.HoldFor(data.flashFreezeTime * GameSession.Difficulty.stunTime); // geçişten sonra: zaten donuksa Exit süreyi sıfırlar
    }
}
