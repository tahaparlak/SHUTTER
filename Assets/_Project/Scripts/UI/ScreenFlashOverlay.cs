using UnityEngine;
using UnityEngine.UI;

// Flaş anında tüm ekranı kısa süre beyaza boyayan tam ekran Image (game feel).
[RequireComponent(typeof(Image))]
public class ScreenFlashOverlay : MonoBehaviour
{
    [SerializeField] private FlashCamera flashCamera;
    [SerializeField, Range(0f, 1f)] private float peakAlpha = 0.35f;
    [SerializeField] private float fadeSpeed = 4f;

    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
        image.raycastTarget = false;
        SetAlpha(0f);
    }

    private void OnEnable() => flashCamera.OnFlashFired += HandleFlash;
    private void OnDisable() => flashCamera.OnFlashFired -= HandleFlash;

    private void HandleFlash() => SetAlpha(peakAlpha);

    private void Update()
    {
        if (image.color.a > 0f) SetAlpha(Mathf.MoveTowards(image.color.a, 0f, fadeSpeed * Time.unscaledDeltaTime));
    }

    private void SetAlpha(float a)
    {
        Color c = image.color;
        c.a = a;
        image.color = c;
    }
}
