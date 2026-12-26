using System.Collections;
using UnityEngine;

// Vurulma geri bildirimi: karakter bir an bembeyaz siluet olur, sonra (oyuncuda) dokunulmazlık boyunca yanıp söner.
public class DamageFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] renderers;
    [SerializeField] private Material solidMaterial;   // ışıktan etkilenmeyen düz renk
    [SerializeField] private float solidTime = 0.09f;

    private Material[] originals;
    private Coroutine routine;

    private void Awake()
    {
        originals = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) originals[i] = renderers[i].sharedMaterial;
    }

    public void Hit(float blinkTime)
    {
        if (routine != null) StopCoroutine(routine);
        Restore();
        if (isActiveAndEnabled) routine = StartCoroutine(HitRoutine(blinkTime));
    }

    private IEnumerator HitRoutine(float blinkTime)
    {
        foreach (SpriteRenderer r in renderers) r.sharedMaterial = solidMaterial;
        yield return new WaitForSecondsRealtime(solidTime);
        for (int i = 0; i < renderers.Length; i++) renderers[i].sharedMaterial = originals[i];

        for (float t = 0f; t < blinkTime; t += Time.deltaTime)
        {
            SetAlpha(Mathf.Repeat(t * 9f, 1f) < 0.5f ? 0.35f : 1f);
            yield return null;
        }
        Restore();
    }

    private void Restore()
    {
        for (int i = 0; i < renderers.Length; i++) renderers[i].sharedMaterial = originals[i];
        SetAlpha(1f);
        routine = null;
    }

    private void SetAlpha(float a)
    {
        foreach (SpriteRenderer r in renderers) { Color c = r.color; c.a = a; r.color = c; }
    }
}
