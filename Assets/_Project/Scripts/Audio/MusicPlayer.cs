using UnityEngine;

// Uyarlanabilir müzik: keşif ve kovalamaca katmanları aynı anda (senkron) çalar; tehlike arttıkça
// kovalamaca katmanı açılır. Menüde ayrı parça, duraklatmada boğuk ses, can azken kalp atışı.
public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private SfxLibrary library;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.55f;
    [SerializeField, Range(0f, 1f)] private float ambientVolume = 0.35f;
    [SerializeField] private float heartbeatInterval = 0.95f;

    private AudioSource menu, explore, chase, ambient;
    private AudioLowPassFilter lowPass;
    private float danger, heartbeatTimer;
    private PlayerHealth playerHealth;

    // 0: sakin, 0.35: şüphelenen var, 1: kovalanıyorsun (HUD'daki kırmızı kenar da bunu okur)
    public static float Danger { get; private set; }

    private void Awake()
    {
        // Müzik ayrı objede: boğuklaştırma filtresi ses efektlerini etkilemesin.
        menu = CreateLoop(library.menuMusic);
        explore = CreateLoop(library.exploreMusic);
        chase = CreateLoop(library.chaseMusic);
        ambient = CreateLoop(library.ambientLoop);
        lowPass = gameObject.AddComponent<AudioLowPassFilter>();
        lowPass.cutoffFrequency = 22000f;
    }

    private AudioSource CreateLoop(AudioClip clip)
    {
        AudioSource s = gameObject.AddComponent<AudioSource>();
        s.clip = clip;
        s.loop = true;
        s.volume = 0f;
        s.playOnAwake = false;
        s.priority = 0;
        return s;
    }

    private void Update()
    {
        GameState state = GameStateManager.Instance != null ? GameStateManager.Instance.CurrentState : GameState.MainMenu;
        bool inLevel = state != GameState.MainMenu;
        bool ended = state == GameState.GameOver || state == GameState.Win;

        danger = Mathf.MoveTowards(danger, ended ? 0f : MeasureDanger(), Time.unscaledDeltaTime * (danger < 0.5f ? 1.6f : 0.5f));
        Danger = danger;

        float v = musicVolume * GameSettings.MusicVolume;
        Fade(menu, inLevel ? 0f : v);
        Fade(explore, inLevel && !ended ? v * Mathf.Lerp(1f, 0.55f, danger) : 0f);
        Fade(chase, inLevel && !ended ? v * Mathf.Clamp01((danger - 0.15f) * 1.3f) : 0f);
        Fade(ambient, inLevel ? ambientVolume * GameSettings.MusicVolume : 0f);
        if (chase.isPlaying && explore.isPlaying && Mathf.Abs(chase.timeSamples - explore.timeSamples) > 4000)
            chase.timeSamples = explore.timeSamples % chase.clip.samples; // katmanlar aynı vuruşta kalsın

        float cutoff = state == GameState.Paused ? 700f : 22000f;
        lowPass.cutoffFrequency = Mathf.Lerp(lowPass.cutoffFrequency, cutoff, 1f - Mathf.Exp(-7f * Time.unscaledDeltaTime));
        if (state == GameState.Playing) TickHeartbeat();
    }

    private static float MeasureDanger()
    {
        float d = 0f;
        foreach (EnemyBase e in EnemyBase.All)
        {
            if (e.Threat == ThreatLevel.Hostile) return 1f;
            if (e.Threat == ThreatLevel.Suspicious) d = 0.35f;
        }
        return d;
    }

    private void Fade(AudioSource s, float target)
    {
        if (s.clip == null) return;
        if (target > 0f && !s.isPlaying) s.Play();
        s.volume = Mathf.MoveTowards(s.volume, target, Time.unscaledDeltaTime * 0.7f);
        if (target <= 0f && s.volume <= 0f && s.isPlaying) s.Stop();
    }

    private void TickHeartbeat()
    {
        if (playerHealth == null) playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth == null || playerHealth.Current != 1) { heartbeatTimer = 0f; return; }
        heartbeatTimer -= Time.deltaTime;
        if (heartbeatTimer > 0f) return;
        heartbeatTimer = heartbeatInterval;
        Sfx.Play(SfxId.Heartbeat);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Danger = 0f;
}
