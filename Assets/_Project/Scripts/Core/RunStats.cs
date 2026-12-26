using UnityEngine;

// Bölüm boyunca olayları sayar; kazanınca puanı hesaplatır ve kaydeder. Başarım koşullarını da burada denetler.
public class RunStats : MonoBehaviour
{
    public static RunStats Instance { get; private set; }

    [SerializeField] private GameStateManager gameState;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private Lantern lantern;

    public float Elapsed { get; private set; }
    public int Relics { get; private set; }
    public int Flashes { get; private set; }
    public int EnemiesFlashed { get; private set; }
    public int Detections { get; private set; }
    public int DamageTaken { get; private set; }
    public bool LanternUsed { get; private set; }
    public ScoreBreakdown Score { get; private set; }
    public bool IsNewRecord { get; private set; }

    private static float staredownSeconds; // bölümler arası birikir
    private float lastSpotted = -10f;

    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }

    private void OnEnable()
    {
        gameState.OnStateChanged += HandleState;
        playerHealth.OnDamaged += HandleDamage;
        flashCamera.OnFlashFired += HandleFlash;
        GameEvents.PlayerSpotted += HandleSpotted;
        GameEvents.EnemyFlashed += HandleEnemyFlashed;
        GameEvents.FlashResolved += HandleFlashResolved;
        GameEvents.RelicCollected += HandleRelic;
        GameEvents.CoinThrown += HandleCoin;
        GameEvents.EnemyDistracted += HandleDistracted;
    }

    private void OnDisable()
    {
        gameState.OnStateChanged -= HandleState;
        playerHealth.OnDamaged -= HandleDamage;
        flashCamera.OnFlashFired -= HandleFlash;
        GameEvents.PlayerSpotted -= HandleSpotted;
        GameEvents.EnemyFlashed -= HandleEnemyFlashed;
        GameEvents.FlashResolved -= HandleFlashResolved;
        GameEvents.RelicCollected -= HandleRelic;
        GameEvents.CoinThrown -= HandleCoin;
        GameEvents.EnemyDistracted -= HandleDistracted;
    }

    private void Update()
    {
        if (!GameStateManager.IsPlaying) return;
        Elapsed += Time.deltaTime;
        if (lantern != null && lantern.IsOn) LanternUsed = true;
    }

    private void HandleDamage() => DamageTaken++;
    private void HandleRelic(Relic r) { Relics++; SaveSystem.Data.relics++; }
    private void HandleCoin() => SaveSystem.Data.coinsThrown++;
    private void HandleFlash() { Flashes++; SaveSystem.Data.flashes++; }
    private void HandleSpotted(EnemyBase e)
    {
        // Aynı anda haberleşen düşmanlar tek yakalanma sayılır.
        if (Elapsed - lastSpotted < 3f) { lastSpotted = Elapsed; return; }
        lastSpotted = Elapsed;
        Detections++;
        SaveSystem.Data.timesSpotted++;
    }

    private void HandleEnemyFlashed(EnemyBase e)
    {
        EnemiesFlashed++;
        SaveSystem.Data.enemiesFlashed++;
        Achievements.Unlock("first_photo");
    }

    private void HandleFlashResolved(int hits) { if (hits >= 2) Achievements.Unlock("double"); }

    private void HandleDistracted(EnemyBase e)
    {
        if (++SaveSystem.Data.distractions >= 10) Achievements.Unlock("coin_master");
    }

    // Horus Nöbetçisi oyuncunun bakışıyla donduğu her karede bildirir.
    public static void AddStaredown(float seconds)
    {
        staredownSeconds += seconds;
        if (staredownSeconds >= 10f) Achievements.Unlock("staredown");
    }

    private void HandleState(GameState state)
    {
        if (state == GameState.GameOver) SaveSystem.Data.deaths++;
        if (state == GameState.Win) FinishLevel();
        if (state != GameState.Win && state != GameState.GameOver) return;
        SaveSystem.Data.playTime += Elapsed;
        SaveSystem.Save();
    }

    private void FinishLevel()
    {
        GameConfig.LevelInfo info = SceneFlow.CurrentLevel;
        Score = ScoreCalculator.Calculate(new LevelResult
        {
            relics = Relics, time = Elapsed, parTime = info != null ? info.parTime : 120f, detections = Detections,
            damageTaken = DamageTaken, enemiesFlashed = EnemiesFlashed, multiplier = GameSession.Difficulty.scoreMultiplier
        });

        SaveData save = SaveSystem.Data;
        save.levelsCompleted++;
        int level = SceneFlow.CurrentLevelIndex;
        if (SceneFlow.IsEndless)
        {
            GameSession.EndlessScore += Score.total;
            IsNewRecord = GameSession.EndlessScore > save.bestEndlessScore;
            save.bestEndlessScore = Mathf.Max(save.bestEndlessScore, GameSession.EndlessScore);
            save.bestEndlessDepth = Mathf.Max(save.bestEndlessDepth, GameSession.EndlessDepth);
            if (GameSession.EndlessDepth >= 2) Achievements.Unlock("endless"); // 2. salonu geçen 3.'ye ulaşır
        }
        else if (level >= 0)
        {
            IsNewRecord = SaveSystem.RecordLevel(level, Score, Elapsed);
            bool all = true;
            for (int i = 0; i < GameConfig.Instance.levels.Length; i++) all &= save.RecordFor(i).bestRank >= 0;
            if (all) Achievements.Unlock("archaeologist");
        }

        if (Detections == 0) Achievements.Unlock("ghost");
        if (DamageTaken == 0) Achievements.Unlock("untouched");
        if (!LanternUsed) Achievements.Unlock("darkness");
        if (Score.rank == Rank.S) Achievements.Unlock("rank_s");
        if (info != null && Elapsed <= info.parTime) Achievements.Unlock("speed");
        if (GameConfig.Instance != null && GameSession.DifficultyIndex >= GameConfig.Instance.difficulties.Length - 1) Achievements.Unlock("nightmare");
    }
}
