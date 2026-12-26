using UnityEngine;
using UnityEngine.Rendering.Universal;

// Firavun Kapısı: tüm emanetler toplanmadan mühürlüdür. Açılınca portal parlar; oyuncu içine girince bölüm biter.
[RequireComponent(typeof(Collider2D))]
public class LevelExit : MonoBehaviour
{
    [SerializeField] private SpriteRenderer portal;       // kapının içindeki parıltı
    [SerializeField] private Light2D exitLight;
    [SerializeField] private ParticleSystem portalParticles;
    [SerializeField] private ParticleSystem unlockEffectPrefab;
    [SerializeField] private Color lockedColor = new Color(0.6f, 0.1f, 0.06f, 0.45f);
    [SerializeField] private Color unlockedColor = new Color(0.3f, 1f, 0.85f, 0.95f);

    private PlayerInventory inventory;
    private bool unlocked;
    private float hintCooldown;

    private void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) inventory = player.GetComponent<PlayerInventory>();
        ApplyLook();
    }

    private void OnEnable() { if (inventory != null) inventory.OnRelicsChanged += HandleRelicsChanged; }
    private void OnDisable() { if (inventory != null) inventory.OnRelicsChanged -= HandleRelicsChanged; }

    private void HandleRelicsChanged(int collected, int total)
    {
        bool now = collected >= total;
        if (now && !unlocked && collected > 0)
        {
            Sfx.Play(SfxId.ExitUnlocked);
            EffectSpawner.Spawn(unlockEffectPrefab, portal.transform.position);
            GameEvents.ShowHint("Tüm emanetler sende. FİRAVUN KAPISI açıldı!");
        }
        unlocked = now;
        ApplyLook();
    }

    private void ApplyLook()
    {
        portal.color = unlocked ? unlockedColor : lockedColor;
        exitLight.color = unlocked ? unlockedColor : new Color(1f, 0.25f, 0.15f);
        ParticleSystem.EmissionModule emission = portalParticles.emission;
        emission.enabled = unlocked;
    }

    private void Update()
    {
        hintCooldown -= Time.deltaTime;
        float pulse = Mathf.Sin(Time.time * (unlocked ? 3f : 1.4f));
        exitLight.intensity = unlocked ? 1.7f + pulse * 0.25f : 0.55f + pulse * 0.1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || inventory == null || GameStateManager.Instance == null) return;
        if (unlocked)
        {
            Sfx.Play(SfxId.LevelComplete);
            GameStateManager.Instance.TriggerWin();
        }
        else if (hintCooldown <= 0f)
        {
            hintCooldown = 4f;
            GameEvents.ShowHint($"Kapı mühürlü. Kalan emanet: {inventory.Total - inventory.Collected}");
        }
    }
}
