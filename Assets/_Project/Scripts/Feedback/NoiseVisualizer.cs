using System.Collections.Generic;
using UnityEngine;

// Gürültüyü görünür kılar: ses çıkan yerden, duyulma yarıçapına kadar büyüyen halka yayılır.
// Oyuncu "bu adım kaça kadar duyulur?" sorusunun cevabını ekranda görür.
public class NoiseVisualizer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer ringPrefab;
    [SerializeField] private float duration = 0.6f;

    private class Ring { public SpriteRenderer Renderer; public float Time, Radius, Alpha; }
    private readonly List<Ring> active = new List<Ring>();

    private void OnEnable() => NoiseSystem.OnNoise += Show;
    private void OnDisable() => NoiseSystem.OnNoise -= Show;

    private void Show(Noise noise)
    {
        float alpha = noise.Kind == NoiseKind.Footstep ? 0.1f : 0.4f;
        SpriteRenderer r = PrefabPool.Get(ringPrefab, noise.Position, Quaternion.identity);
        active.Add(new Ring { Renderer = r, Radius = noise.Radius, Alpha = alpha });
        Animate(active[active.Count - 1]);
    }

    private void Update()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            active[i].Time += Time.deltaTime;
            if (active[i].Time < duration) { Animate(active[i]); continue; }
            PrefabPool.Release(active[i].Renderer);
            active.RemoveAt(i);
        }
    }

    private void Animate(Ring ring)
    {
        float t = ring.Time / duration;
        float eased = 1f - (1f - t) * (1f - t);
        Color c = ringPrefab.color;
        c.a = ring.Alpha * (1f - t);
        ring.Renderer.color = c;
        // Halka görselinin parlak çizgisi yarıçapın %82'sindedir; ölçek buna göre düzeltilir.
        float size = ringPrefab.sprite.bounds.extents.x * 0.82f;
        ring.Renderer.transform.localScale = Vector3.one * (ring.Radius * eased / size);
    }
}
