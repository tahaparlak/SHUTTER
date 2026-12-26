using UnityEngine;

// Animasyon yumuşatma eğrileri (t: 0-1)
public static class Ease
{
    public static float OutCubic(float t) { t = 1f - Mathf.Clamp01(t); return 1f - t * t * t; }
    public static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
    public static float OutBack(float t) // hedefi hafifçe aşıp geri döner
    {
        t = Mathf.Clamp01(t) - 1f;
        return 1f + 2.7f * t * t * t + 1.7f * t * t;
    }
}
