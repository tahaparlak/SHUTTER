using System;
using UnityEngine;

// Merkezi oyun durumu yöneticisi: MainMenu, Playing, Paused, GameOver, Win.
// Durum değişince OnStateChanged yayınlanır; arayüz, ses ve istatistikler buna abone olur.
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    // Sahnede yönetici yoksa (test sahnesi) oyun "oynanıyor" kabul edilir.
    public static bool IsPlaying => Instance == null || Instance.CurrentState == GameState.Playing;

    [SerializeField] private GameState initialState = GameState.Playing;
    [SerializeField] private PlayerHealth playerHealth;

    public GameState CurrentState { get; private set; }
    public event Action<GameState> OnStateChanged;

    private void Awake()
    {
        Instance = this;
        CurrentState = initialState;
    }

    private void OnEnable()
    {
        if (playerHealth != null) playerHealth.OnDied += TriggerGameOver;
    }

    private void OnDisable()
    {
        if (playerHealth != null) playerHealth.OnDied -= TriggerGameOver;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        Time.timeScale = 1f;
    }

    private void Start() => SetState(initialState);

    // ---- Arayüzün çağırdığı metotlar (duraklatma tuşunu GameScreens dinler) ----
    public void TogglePause()
    {
        if (CurrentState == GameState.Playing) SetState(GameState.Paused);
        else if (CurrentState == GameState.Paused) SetState(GameState.Playing);
    }

    public void TriggerWin()
    {
        if (CurrentState == GameState.Playing) SetState(GameState.Win);
    }

    public void TriggerGameOver()
    {
        if (CurrentState == GameState.Playing) SetState(GameState.GameOver);
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        // Zaman yalnızca duraklatmada durur. Bitiş ekranlarında akmaya devam eder ki ölüm animasyonu,
        // alevler ve parçacıklar donup kalmasın; oynanış kodu zaten IsPlaying'e bakar.
        Time.timeScale = newState == GameState.Paused ? 0f : 1f;

        if (newState == GameState.GameOver) Sfx.Play(SfxId.GameOver);
        else if (newState == GameState.Win) Sfx.Play(SfxId.Win);
        OnStateChanged?.Invoke(newState);
    }
}
