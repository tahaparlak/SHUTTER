using TMPro;
using UnityEngine;

// Tüm düşmanların ortak iskeleti: bileşen referansları, FSM, devriye noktaları, flaş tepkisi.
// Somut düşmanlar (ShadowGuard, PhantomWisp) sadece kendi durumlarını ve tepkilerini tanımlar.
[RequireComponent(typeof(Rigidbody2D), typeof(EnemyPathFollower), typeof(EnemySenses))]
public abstract class EnemyBase : MonoBehaviour, IFlashable
{
    [Header("Patrol (boş bırakılırsa otomatik rastgele devriye)")]
    [SerializeField] private Transform[] patrolPoints;

    [Header("Feedback")]
    [SerializeField] private VisionConeRenderer visionCone;
    [SerializeField] private DamageFlash damageFlash;
    [SerializeField] private ParticleSystem flashedParticlesPrefab;
    [SerializeField] private TMP_Text stateLabel; // opsiyonel: FSM durumunu kafasının üstünde gösterir

    public abstract EnemyData Data { get; }

    public EnemyPathFollower Mover { get; private set; }
    public EnemySenses Senses { get; private set; }
    public StateMachine Machine { get; private set; }
    public Transform Player { get; private set; }
    public IDamageable PlayerDamageable { get; private set; }
    public Vector2 SpawnPosition { get; private set; }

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
        Mover.SetRepathInterval(Data.repathInterval);

        patrolPositions = new Vector2[patrolPoints != null ? patrolPoints.Length : 0];
        for (int i = 0; i < patrolPositions.Length; i++) patrolPositions[i] = patrolPoints[i].position;

        Machine.OnStateChanged += HandleStateChanged;
    }

    private void Start()
    {
        BuildStates(); // alt sınıf durumları oluşturur ve başlangıç durumuna geçer
    }

    private void Update()
    {
        if (!GameStateManager.IsPlaying) return;
        Senses.Refresh();  // önce algıla
        Machine.Tick();    // sonra karar ver
    }

    // ---- Alt sınıfların doldurduğu kısımlar ----
    protected abstract void BuildStates();
    public abstract void OnPlayerSpotted();               // PatrolState çağırır
    protected abstract void ReactToFlash(Vector2 origin);   // Guard: stun, Wisp: flee

    // IFlashable: ortak geri bildirim + düşmana özel tepki
    public void OnFlashed(Vector2 flashOrigin)
    {
        EffectSpawner.Spawn(flashedParticlesPrefab, transform.position);
        ReactToFlash(flashOrigin);
    }

    // ---- Durumların kullandığı küçük yardımcılar (opsiyonel bileşenlerin null kontrolü burada) ----
    public void SetVisionMode(VisionConeRenderer.Mode mode)
    {
        if (visionCone != null) visionCone.SetMode(mode);
    }

    public void FlashColor(Color color, float duration)
    {
        if (damageFlash != null) damageFlash.Flash(color, duration);
    }

    public void ResetColor()
    {
        if (damageFlash != null) damageFlash.ResetColor();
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

    private void HandleStateChanged(IState state)
    {
        if (stateLabel != null) stateLabel.text = state.Name;
    }
}
