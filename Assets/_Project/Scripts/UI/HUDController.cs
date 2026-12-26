using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD: can, flaş şarjı, para, fener ve süre. Değerler yalnızca C# event'leriyle güncellenir (süre hariç).
public class HUDController : MonoBehaviour
{
    [Header("Kaynaklar")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Lantern lantern;
    [SerializeField] private RunStats stats;

    [Header("Can")]
    [SerializeField] private Image[] lives;       // ankh simgeleri; zorluğa göre gereken kadarı açılır
    [SerializeField] private Sprite lifeFull;
    [SerializeField] private Sprite lifeEmpty;

    [Header("Flaş (her bölme bir flaş)")]
    [SerializeField] private Image[] chargeSegments;
    [SerializeField] private Image flashIcon;
    [SerializeField] private Color readyColor = new Color(1f, 0.83f, 0.42f);
    [SerializeField] private Color fillingColor = new Color(0.55f, 0.5f, 0.42f);
    [SerializeField] private Color warningColor = new Color(1f, 0.3f, 0.2f);

    [Header("Diğer")]
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private RectTransform coinIcon;
    [SerializeField] private Image lanternIcon;
    [SerializeField] private TMP_Text timerText;

    private int lastHealth = -1, lastCoins = -1, lastSecond = -1;
    private Coroutine warning;

    private void OnEnable()
    {
        playerHealth.OnHealthChanged += UpdateHealth;
        flashCamera.OnChargeChanged += UpdateCharge;
        flashCamera.OnFlashFailed += Warn;
        inventory.OnCoinsChanged += UpdateCoins;
        lantern.OnToggled += UpdateLantern;
    }

    private void OnDisable()
    {
        playerHealth.OnHealthChanged -= UpdateHealth;
        flashCamera.OnChargeChanged -= UpdateCharge;
        flashCamera.OnFlashFailed -= Warn;
        inventory.OnCoinsChanged -= UpdateCoins;
        lantern.OnToggled -= UpdateLantern;
    }

    private void Update()
    {
        int second = (int)stats.Elapsed;
        if (second == lastSecond) return; // saniyede bir metin üret (çöp oluşmasın)
        lastSecond = second;
        timerText.text = TurkishText.Time(second);
    }

    private void UpdateHealth(int current, int max)
    {
        for (int i = 0; i < lives.Length; i++)
        {
            lives[i].gameObject.SetActive(i < max);
            lives[i].sprite = i < current ? lifeFull : lifeEmpty;
        }
        if (lastHealth >= 0 && current != lastHealth)
            StartCoroutine(Pop(lives[Mathf.Clamp(current < lastHealth ? current : current - 1, 0, lives.Length - 1)].rectTransform));
        lastHealth = current;
    }

    private void UpdateCharge(float current, float max)
    {
        float perSegment = max / chargeSegments.Length;
        for (int i = 0; i < chargeSegments.Length; i++)
        {
            float fill = Mathf.Clamp01((current - i * perSegment) / perSegment);
            chargeSegments[i].fillAmount = fill;
            chargeSegments[i].color = fill >= 1f ? readyColor : fillingColor;
        }
        flashIcon.color = current >= flashCamera.FlashCost ? readyColor : fillingColor;
    }

    private void UpdateCoins(int coins)
    {
        coinText.text = coins.ToString();
        if (lastCoins >= 0 && coins > lastCoins) StartCoroutine(Pop(coinIcon));
        lastCoins = coins;
    }

    private void UpdateLantern(bool on) => lanternIcon.color = on ? readyColor : new Color(0.45f, 0.45f, 0.5f, 0.7f);

    // Şarj yetmedi: flaş simgesi kırmızı titrer
    private void Warn()
    {
        if (warning != null) StopCoroutine(warning);
        warning = StartCoroutine(WarnRoutine());
    }

    private IEnumerator WarnRoutine()
    {
        RectTransform icon = flashIcon.rectTransform;
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
        {
            flashIcon.color = warningColor;
            icon.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 60f) * 14f * (1f - t / 0.4f));
            yield return null;
        }
        icon.localRotation = Quaternion.identity;
        flashIcon.color = fillingColor;
        warning = null;
    }

    private static IEnumerator Pop(RectTransform target)
    {
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
        {
            target.localScale = Vector3.one * (1f + 0.6f * (1f - Ease.OutCubic(t)));
            yield return null;
        }
        target.localScale = Vector3.one;
    }
}
