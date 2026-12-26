using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Flaşla yakalanan düşmanın fotoğrafı sağ altta polaroid olarak belirir: önce beyaz, sonra "banyo olur".
public class PolaroidPopup : MonoBehaviour
{
    [SerializeField] private RectTransform card;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private RawImage photo;
    [SerializeField] private float holdTime = 1.9f;

    private Coroutine routine;
    private Vector2 home;

    private void Awake()
    {
        home = card.anchoredPosition;
        group.alpha = 0f;
    }

    private void OnEnable() => PhotoCapture.OnPhotoTaken += Show;
    private void OnDisable() => PhotoCapture.OnPhotoTaken -= Show;

    private void Show(Texture texture)
    {
        photo.texture = texture;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        Sfx.Play(SfxId.Photo);
        float tilt = Random.Range(-9f, 4f);
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.45f)
        {
            float k = Ease.OutBack(t);
            group.alpha = Mathf.Clamp01(t * 3f);
            card.anchoredPosition = home + new Vector2(0f, Mathf.LerpUnclamped(-260f, 0f, k));
            card.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(18f, tilt, k));
            photo.color = Color.Lerp(new Color(0.15f, 0.13f, 0.1f), Color.white, t);
            yield return null;
        }
        photo.color = Color.white;
        yield return new WaitForSecondsRealtime(holdTime);
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
        {
            group.alpha = 1f - t;
            card.anchoredPosition = home + new Vector2(0f, -120f * t * t);
            yield return null;
        }
        group.alpha = 0f;
    }
}
