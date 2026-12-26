using System;
using System.Collections.Generic;
using UnityEngine;

public enum ThreatLevel { Calm, Suspicious, Hostile, Disabled }

// Tüm düşmanların ortak iskeleti: bileşen referansları, FSM, devriye, işitme, haberleşme, flaş tepkisi.
// Somut düşmanlar (ShadowGuard, PhantomWisp, HorusSentinel) yalnızca kendi durumlarını ve tepkilerini tanımlar.
[RequireComponent(typeof(Rigidbody2D), typeof(EnemyPathFollower), typeof(EnemySenses))]
public abstract class EnemyBase : MonoBehaviour, IFlashable
{
    public static readonly List<EnemyBase> All = new List<EnemyBase>();

    [Header("Devriye (boş bırakılırsa otomatik rastgele devriye)")]
    [SerializeField] private Transform[] patrolPoints;
    [Header("Geri bildirim")]
    [SerializeField] private CharacterVisual visual;
    [SerializeField] private DamageFlash damageFlash;
    [SerializeField] private ParticleSystem flashedParticlesPrefab;

    public abstract EnemyData Data { get; }
    public EnemyPathFollower Mover { get; private set; }
    public EnemySenses Senses { get; private set; }
    public StateMachine Machine { get; private set; }
    public CharacterVisual Visual => visual;
    public Transform Player { get; private set; }
    public IDamageable PlayerDamageable { get; private set; }
    public Vector2 SpawnPosition { get; private set; }
    public ThreatLevel Threat { get; private set; }
    public event Action<ThreatLevel> OnThreatChanged;

    // İki veya daha çok düşman tipinin ortak kullandığı durumlar
    public PatrolState PatrolState { get; private set; }
    public InvestigateState InvestigateState { get; private set; }
    public SearchState SearchState { get; private set; }

    private Vector2[] patrolPositions; // child olsalar bile düşmanla birlikte kaymasınlar diye kopyalanır
    private int patrolIndex;

    protected virtual void Awake()
    {
        Mover = GetComponent<EnemyPathFollower>();
        Senses = GetComponent<EnemySenses>();
        Machine = new StateMachine();
        SpawnPosition = transform.position;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Player = playerObj.transform;
            PlayerDamageable = playerObj.GetComponent<IDamageable>();
        }

        Senses.Init(Data, Player, Mover);
        Mover.Configure(Data.repathInterval, GameSession.Difficulty.enemySpeed);

        patrolPositions = new Vector2[patrolPoints != null ? patrolPoints.Length : 0];
        for (int i = 0; i < patrolPositions.Length; i++) patrolPositions[i] = patrolPoints[i].position;

        PatrolState = new PatrolState(this);
        InvestigateState = new InvestigateState(this);
        SearchState = new SearchState(this);
        BuildStates();
    }

    protected virtual void OnEnable()
    {
        All.Add(this);
        NoiseSystem.OnNoise += HandleNoise;
    }

    protected virtual void OnDisable()
    {
        All.Remove(this);
        NoiseSystem.OnNoise -= HandleNoise;
    }

    private void Start() => Machine.ChangeState(InitialState);

    private void Update()
    {
        if (!GameStateManager.IsPlaying) return;
        Senses.Refresh(Threat == ThreatLevel.Hostile); // önce algıla
        Machine.Tick();                                // sonra karar ver
    }

    // ---- Alt sınıfların doldurduğu kısımlar ----
    protected abstract void BuildStates();
    protected virtual IState InitialState => PatrolState;
    protected abstract IState HostileState { get; }          // oyuncuyu fark edince geçilecek durum
    protected abstract void ReactToFlash(Vector2 origin);    // Guard: sersemle, Wisp: kaç, Sentinel: don
    protected virtual SfxId SpottedSound => SfxId.GuardAlert;
    protected virtual bool CountsAsDetection => true;        // istatistikte "fark edildin" sayılır mı?

    // IFlashable: ortak geri bildirim + düşmana özel tepki
    public void OnFlashed(Vector2 flashOrigin)
    {
        EffectSpawner.Spawn(flashedParticlesPrefab, transform.position);
        if (damageFlash != null) damageFlash.Hit(0f);
        GameEvents.RaiseEnemyFlashed(this);
        ReactToFlash(flashOrigin);
    }

    // ---- Tehdit düzeyi: görüş konisi rengi, kafa üstü simge ve müzik bunu izler ----
    public void SetThreat(ThreatLevel level)
    {
        if (level == Threat) return;
        Threat = level;
        OnThreatChanged?.Invoke(level);
    }

    // Oyuncu tamamen fark edildi: ses çıkar, arkadaşlarını uyar, saldırıya geç.
    public void SpotPlayer()
    {
        Sfx.Play(SpottedSound, transform.position);
        if (CountsAsDetection) GameEvents.RaisePlayerSpotted(this);
        Vector2 where = Player.position;
        Machine.ChangeState(HostileState);
        foreach (EnemyBase other in All)
            if (other != this && Vector2.Distance(other.transform.position, transform.position) <= Data.alertRadius)
                other.Investigate(where);
    }

    // Şüpheli bir yere bakmaya git. Saldıran veya sersemlemiş düşman bunu yok sayar; dönüş: kabul etti mi?
    public virtual bool Investigate(Vector2 position)
    {
        if (Threat == ThreatLevel.Hostile || Threat == ThreatLevel.Disabled) return false;
        InvestigateState.SetTarget(position);
        Machine.ChangeState(InvestigateState);
        return true;
    }

    private void HandleNoise(Noise noise)
    {
        if (!GameStateManager.IsPlaying || Data.hearing <= 0f) return;
        Vector2 position = transform.position;
        float distance = Vector2.Distance(position, noise.Position);
        if (distance > noise.Radius * Data.hearing) return; // ucuz ön eleme
        bool wall = Physics2D.Linecast(position, noise.Position, Senses.ObstacleMask);
        if (!NoiseSystem.IsAudible(distance, noise.Radius, Data.hearing, wall)) return;
        if (Investigate(noise.Position) && noise.Kind == NoiseKind.Coin) GameEvents.RaiseEnemyDistracted(this);
    }

    public Vector2 GetNextPatrolPoint()
    {
        if (patrolPositions.Length > 0)
        {
            Vector2 point = patrolPositions[patrolIndex];
            patrolIndex = (patrolIndex + 1) % patrolPositions.Length;
            return point;
        }
        return PathGrid.Instance != null
            ? PathGrid.Instance.GetRandomWalkablePoint(SpawnPosition, Data.patrolRadius)
            : SpawnPosition;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => All.Clear();
}
