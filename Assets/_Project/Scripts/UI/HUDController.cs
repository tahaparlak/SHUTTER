using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD: can, flaş şarjı ve Relic sayısı. Update() YOK -> sadece C# event'leri ile güncellenir.
public class HUDController : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private PlayerInventory inventory;

    [Header("Health")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private TMP_Text healthText;

    [Header("Flash Charge")]
    [SerializeField] private Slider chargeBar;
    [SerializeField] private Image chargeFill;
    [SerializeField] private Color chargeNormalColor = new Color(1f, 0.95f, 0.6f);
    [SerializeField] private Color chargeLowColor = new Color(1f, 0.3f, 0.3f);
    [SerializeField, Range(0f, 1f)] private float lowChargeThreshold = 0.25f;

    [Header("Relics")]
    [SerializeField] private TMP_Text relicText;

    private void OnEnable()
    {
        playerHealth.OnHealthChanged += UpdateHealth;
        flashCamera.OnChargeChanged += UpdateCharge;
        flashCamera.OnFlashFailed += BlinkChargeBar;
        inventory.OnRelicsChanged += UpdateRelics;
    }

    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= UpdateHealth;
        flashCamera.OnChargeChanged -= UpdateCharge;
        flashCamera.OnFlashFailed -= BlinkChargeBar;
        inventory.OnRelicsChanged -= UpdateRelics;
    }

    private void UpdateHealth(int current, int max)
    {
        healthBar.maxValue = max;
        healthBar.value = current;
        if (healthText != null) healthText.text = $"CAN {current}/{max}";
    }

    private void UpdateCharge(float current, float max)
    {
        float ratio = current / max;
        chargeBar.value = ratio;
        if (chargeFill != null) chargeFill.color = ratio < lowChargeThreshold ? chargeLowColor : chargeNormalColor;
    }

    private void UpdateRelics(int collected, int total)
    {
        relicText.text = $"EMANET {collected}/{total}";
    }

    // Şarj yetmediğinde barı kısa süre yanıp söndür
    private void BlinkChargeBar()
    {
        if (chargeFill != null && isActiveAndEnabled) StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        Color original = chargeFill.color;
        for (int i = 0; i < 3; i++)
        {
            chargeFill.color = Color.white;
            yield return new WaitForSecondsRealtime(0.06f);
            chargeFill.color = chargeLowColor;
            yield return new WaitForSecondsRealtime(0.06f);
        }
        chargeFill.color = original;
    }
}
