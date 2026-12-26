using UnityEngine;
using UnityEngine.Rendering.Universal;

// Çıkış kapısı: tüm Relic'ler toplanmadan kilitlidir (renk ile gösterilir).
// nextSceneName doluysa sonraki bölüme geçer, boşsa Win ekranını tetikler.
[RequireComponent(typeof(Collider2D))]
public class LevelExit : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;  // boşsa "Player" tag'inden bulunur
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Light2D exitLight;         // opsiyonel: kapının parıltısı da renk değiştirir
    [SerializeField] private Color lockedColor = new Color(0.35f, 0.1f, 0.1f);
    [SerializeField] private Color unlockedColor = new Color(0.3f, 1f, 0.5f);
    [SerializeField] private string nextSceneName = "";

    private void Awake()
    {
        if (inventory == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) inventory = player.GetComponent<PlayerInventory>();
        }
    }

    private void OnEnable()
    {
        if (inventory != null) inventory.OnRelicsChanged += HandleRelicsChanged;
    }

    private void OnDisable()
    {
        if (inventory != null) inventory.OnRelicsChanged -= HandleRelicsChanged;
    }

    private bool wasUnlocked;

    private void HandleRelicsChanged(int collected, int total)
    {
        bool unlocked = collected >= total;
        if (spriteRenderer != null) spriteRenderer.color = unlocked ? unlockedColor : lockedColor;
        if (exitLight != null)
        {
            exitLight.color = unlocked ? unlockedColor : lockedColor;
            exitLight.intensity = unlocked ? 1.6f : 0.6f;
        }
        if (unlocked && !wasUnlocked && collected > 0) Sfx.Play(SfxId.ExitUnlocked);
        wasUnlocked = unlocked;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || inventory == null || !inventory.HasAllRelics) return;
        if (GameStateManager.Instance == null) return;

        if (string.IsNullOrEmpty(nextSceneName)) GameStateManager.Instance.TriggerWin();
        else
        {
            Sfx.Play(SfxId.LevelComplete); // SfxPlayer sahneler arası yaşadığı için ses kesilmez
            GameStateManager.Instance.LoadLevel(nextSceneName);
        }
    }
}
