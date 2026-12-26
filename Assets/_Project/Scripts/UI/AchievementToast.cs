using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Başarım açılınca üstten kayan bildirim. Aynı anda birden fazlası açılırsa sıraya girer.
public class AchievementToast : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Image medal;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private Sprite[] medals;
    [SerializeField] private float showTime = 2.8f;

    private readonly Queue<(Achievement, int)> queue = new Queue<(Achievement, int)>();
    private bool showing;

    private void Awake() => group.alpha = 0f;
    private void OnEnable() => Achievements.OnUnlocked += Enqueue;
    private void OnDisable() => Achievements.OnUnlocked -= Enqueue;

    private void Enqueue(Achievement a, int index)
    {
        queue.Enqueue((a, index));
        if (!showing) StartCoroutine(ShowAll());
    }

    private IEnumerator ShowAll()
    {
        showing = true;
        while (queue.Count > 0)
        {
            (Achievement a, int index) = queue.Dequeue();
            title.text = TurkishText.Upper(a.Title);
            description.text = a.Description;
            medal.sprite = medals[index % medals.Length];
            Sfx.Play(SfxId.Achievement);
            yield return Slide(0f, 1f);
            yield return new WaitForSecondsRealtime(showTime);
            yield return Slide(1f, 0f);
        }
        showing = false;
    }

    // Oyun sırasında sayaçların altında, sonuç ekranında ise başlığı kapatmamak için en üstte durur.
    private static float RestY => GameStateManager.IsPlaying ? -116f : -8f;

    private IEnumerator Slide(float from, float to)
    {
        float rest = RestY;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 0.35f)
        {
            float k = Mathf.Lerp(from, to, 1f - (1f - t) * (1f - t));
            group.alpha = k;
            panel.anchoredPosition = new Vector2(-28f, Mathf.Lerp(150f, rest, k));
            yield return null;
        }
        group.alpha = to;
        panel.anchoredPosition = new Vector2(-28f, Mathf.Lerp(150f, rest, to));
    }
}
