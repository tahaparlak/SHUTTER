using System.Collections;
using UnityEngine;

// Oyun içi ekranları duruma göre açar: HUD, duraklatma, kaybetme, kazanma. Duraklatma tuşunu da burası dinler,
// çünkü Esc önce üstte açık olan ekranı (ör. ayarlar) kapatmalıdır.
[RequireComponent(typeof(UINavigator))]
public class GameScreens : MonoBehaviour
{
    [SerializeField] private GameStateManager gameState;
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private CanvasGroup hud;
    [SerializeField] private UIScreen pauseScreen, settingsScreen, helpScreen, gameOverScreen, winScreen;
    [SerializeField] private float gameOverDelay = 1.5f; // ölüm animasyonu görülsün
    [SerializeField] private float winDelay = 0.7f;

    private UINavigator navigator;

    private void Awake()
    {
        navigator = GetComponent<UINavigator>();
        foreach (UIScreen s in new[] { pauseScreen, settingsScreen, helpScreen, gameOverScreen, winScreen }) s.HideImmediate();
    }

    private void OnEnable()
    {
        gameState.OnStateChanged += HandleState;
        input.OnPausePressed += HandlePauseKey;
    }

    private void OnDisable()
    {
        gameState.OnStateChanged -= HandleState;
        input.OnPausePressed -= HandlePauseKey;
    }

    private void Update()
    {
        float target = gameState.CurrentState == GameState.Playing ? 1f : gameState.CurrentState == GameState.Paused ? 0.25f : 0f;
        hud.alpha = Mathf.MoveTowards(hud.alpha, target, Time.unscaledDeltaTime * 4f);
    }

    private void HandlePauseKey()
    {
        if (ScreenTransition.IsBusy) return;
        if (navigator.Depth > 1) navigator.Back();
        else gameState.TogglePause();
    }

    private void HandleState(GameState state)
    {
        StopAllCoroutines();
        switch (state)
        {
            case GameState.Playing: navigator.CloseAll(); break;
            case GameState.Paused: navigator.Open(pauseScreen); break;
            case GameState.GameOver: StartCoroutine(OpenAfter(gameOverScreen, gameOverDelay)); break;
            case GameState.Win: StartCoroutine(OpenAfter(winScreen, winDelay)); break;
        }
    }

    private IEnumerator OpenAfter(UIScreen screen, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        navigator.Open(screen);
    }

    // ---- Düğmeler ----
    public void Resume() => gameState.TogglePause();
    public void OpenSettings() => navigator.Open(settingsScreen);
    public void OpenHelp() => navigator.Open(helpScreen);
    public void Back() => navigator.Back();
    public void NextLevel() => SceneFlow.NextLevel();
    public void MainMenu() => SceneFlow.GoToMenu();

    public void Restart()
    {
        // Sonsuz Gece'de ölmek koşuyu bitirir: baştan, yeni bir müzeyle başlanır.
        if (SceneFlow.IsEndless && gameState.CurrentState == GameState.GameOver) SceneFlow.PlayEndless();
        else SceneFlow.Restart();
    }
}
