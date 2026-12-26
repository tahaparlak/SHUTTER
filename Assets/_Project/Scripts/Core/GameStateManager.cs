using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Merkezi oyun durumu yöneticisi: MainMenu, Playing, Paused, GameOver, Win.
// Durum değişince OnStateChanged event'i yayınlanır; UI ve diğer sistemler buna abone olur.
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    // Sahnede GameStateManager yoksa (test sahnesi) oyun "oynanıyor" kabul edilir.
    public static bool IsPlaying => Instance == null || Instance.CurrentState == GameState.Playing;

    // Restart'ta ana menüyü atlayıp direkt oyuna başlamak için kullanılır.
    private static bool skipMenuOnNextLoad;

    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerHealth playerHealth;

    public GameState CurrentState { get; private set; }
    public event Action<GameState> OnStateChanged;

    // "Enter Play Mode Options" ile domain reload kapalıysa static alanı sıfırlar.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => skipMenuOnNextLoad = false;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        if (input != null) input.OnPausePressed += TogglePause;
        if (playerHealth != null) playerHealth.OnDied += HandlePlayerDied;
    }

    private void OnDisable()
    {
        if (input != null) input.OnPausePressed -= TogglePause;
        if (playerHealth != null) playerHealth.OnDied -= HandlePlayerDied;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        SetState(skipMenuOnNextLoad ? GameState.Playing : GameState.MainMenu);
        skipMenuOnNextLoad = false;
    }

    // ---- UI butonlarının çağırdığı public metotlar ----

    public void StartGame() => SetState(GameState.Playing);

    public void TogglePause()
    {
        if (CurrentState == GameState.Playing) SetState(GameState.Paused);
        else if (CurrentState == GameState.Paused) SetState(GameState.Playing);
    }

    public void TriggerWin()
    {
        if (CurrentState == GameState.Playing) SetState(GameState.Win);
    }

    public void Restart()
    {
        skipMenuOnNextLoad = true;
        ReloadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        skipMenuOnNextLoad = false;
        ReloadScene(SceneManager.GetActiveScene().name);
    }

    // Bir sonraki bölüme geçiş (LevelExit kullanır). Sahne Build Profiles listesinde olmalı.
    public void LoadLevel(string sceneName)
    {
        skipMenuOnNextLoad = true;
        ReloadScene(sceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---- İç mantık ----

    private void HandlePlayerDied()
    {
        if (CurrentState == GameState.Playing) SetState(GameState.GameOver);
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        if (newState == GameState.GameOver) Sfx.Play(SfxId.GameOver);
        else if (newState == GameState.Win) Sfx.Play(SfxId.Win);
        // Sadece Playing'de zaman akar; menü/pause/bitiş ekranlarında fizik ve AI durur.
        Time.timeScale = newState == GameState.Playing ? 1f : 0f;
        OnStateChanged?.Invoke(newState);
    }

    private static void ReloadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
