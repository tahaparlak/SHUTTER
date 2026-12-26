using UnityEngine;

// GameStateManager'ın OnStateChanged event'ini dinleyip doğru paneli açar.
// Butonlar doğrudan GameStateManager metotlarına (StartGame, TogglePause, Restart...) bağlanır.
// Bilgi ("Nasıl Oynanır") paneli ana menünün üstünde açılan bir katmandır: oyun ilk açıldığında bir kez
// otomatik görünür, sonra ana menüdeki butonla tekrar açılabilir.
public class UIScreenManager : MonoBehaviour
{
    [SerializeField] private GameStateManager gameState;

    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private bool showInfoOnLaunch = true;

    // Oyun oturumu boyunca bilgi sayfası yalnızca bir kez kendiliğinden açılır (Restart/Ana menüde tekrar çıkmaz).
    private static bool infoShownThisSession;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => infoShownThisSession = false;

    private void OnEnable() => gameState.OnStateChanged += HandleStateChanged;
    private void OnDisable() => gameState.OnStateChanged -= HandleStateChanged;

    private void HandleStateChanged(GameState state)
    {
        mainMenuPanel.SetActive(state == GameState.MainMenu);
        hudPanel.SetActive(state == GameState.Playing || state == GameState.Paused);
        pausePanel.SetActive(state == GameState.Paused);
        gameOverPanel.SetActive(state == GameState.GameOver);
        winPanel.SetActive(state == GameState.Win);

        bool showInfo = state == GameState.MainMenu && showInfoOnLaunch && !infoShownThisSession;
        if (showInfo) infoShownThisSession = true;
        if (infoPanel != null) infoPanel.SetActive(showInfo);
        if (settingsPanel != null) settingsPanel.SetActive(false); // durum değişince ayarlar kapanır
    }

    // ---- Bilgi paneli butonları ----
    public void ShowInfo()
    {
        if (infoPanel != null) infoPanel.SetActive(true);
    }

    public void HideInfo()
    {
        if (infoPanel != null) infoPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }
}
