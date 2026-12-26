using System.Collections;
using UnityEngine;

// SpriteRenderer'ları kısa süreliğine başka renge boyar (hasar, stun, saldırı uyarısı).
public class DamageFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] renderers;

    private Color[] originalColors;
    private Coroutine routine;

    private void Awake()
    {
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<SpriteRenderer>();

        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) originalColors[i] = renderers[i].color;
    }

    public void Flash(Color color, float duration)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine(color, duration));
    }

    public void ResetColor()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        for (int i = 0; i < renderers.Length; i++) renderers[i].color = originalColors[i];
    }

    private IEnumerator FlashRoutine(Color color, float duration)
    {
        foreach (SpriteRenderer sr in renderers) sr.color = color;
        yield return new WaitForSeconds(duration);
        ResetColor();
    }
}
