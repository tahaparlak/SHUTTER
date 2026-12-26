using UnityEngine;

// İlk bölümde kontrolleri yaptırarak öğretir: her adım, oyuncu o hareketi yapınca tamamlanır.
// Bölüm daha önce bitirildiyse hiç görünmez.
public class TutorialDirector : MonoBehaviour
{
    [SerializeField] private HintPanel hints;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private Lantern lantern;
    [SerializeField] private float startDelay = 4.2f; // bölüm başlığı kapansın

    private static readonly string[] Steps =
    {
        "<color=#FFD36B>W A S D</color>  ile yürü, <color=#FFD36B>fare</color> ile makineni çevir",
        "<color=#FFD36B>SOL TIK</color>  flaş patlatır: muhafızları sersemletir, mühürlü kapıları açar",
        "<color=#FFD36B>SHIFT</color>  basılıyken sessiz yürürsün, adımların duyulmaz",
        "<color=#FFD36B>SAĞ TIK</color>  para atar: düşmanlar sesin geldiği yere bakmaya gider",
        "<color=#FFD36B>F</color>  feneri söndürür: karanlıkta daha zor görülürsün",
        "Parlayan <color=#FFD36B>emanetleri</color> topla, sonra <color=#6BFFE0>Firavun Kapısı</color>'na ulaş",
    };

    private int step = -1;
    private float progress, timer;

    private void Start()
    {
        bool firstTime = SceneFlow.CurrentLevelIndex == 0 && SaveSystem.Data.RecordFor(0).bestRank < 0;
        if (!firstTime) { enabled = false; return; }
        timer = startDelay;
    }

    private void OnEnable()
    {
        flashCamera.OnFlashFired += OnFlash;
        lantern.OnToggled += OnLantern;
        GameEvents.CoinThrown += OnCoin;
        GameEvents.RelicCollected += OnRelic;
    }

    private void OnDisable()
    {
        flashCamera.OnFlashFired -= OnFlash;
        lantern.OnToggled -= OnLantern;
        GameEvents.CoinThrown -= OnCoin;
        GameEvents.RelicCollected -= OnRelic;
    }

    private void OnFlash() => Complete(1);
    private void OnCoin() => Complete(3);
    private void OnLantern(bool on) => Complete(4);
    private void OnRelic(Relic r) => Complete(5);

    private void Update()
    {
        if (!GameStateManager.IsPlaying) return;
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) Next();
            return;
        }
        // 1. ve 3. adım süreyle ölçülür: toplam 1,2 sn yürü / sessiz yürü
        bool doing = step == 0 ? movement.IsMoving : step == 2 && movement.IsMoving && movement.IsSneaking;
        if (!doing) return;
        progress += Time.deltaTime;
        if (progress > 1.2f) Complete(step);
    }

    private void Complete(int finished)
    {
        if (finished != step || timer > 0f) return;
        Sfx.Play(SfxId.Tick);
        hints.SetSticky(null);
        timer = 0.7f;
    }

    private void Next()
    {
        step++;
        progress = 0f;
        if (step < Steps.Length) hints.SetSticky(Steps[step]);
        else enabled = false;
    }
}
