using UnityEngine;

// Bir noktanın ne kadar aydınlık olduğunu hesaplar (0 = zifiri karanlık, 1 = tam ışık).
// Ekrandaki piksellere değil, ışık kaynaklarının uzaklığına ve duvarlara bakar: hızlı ve öngörülebilir.
public static class LightExposure
{
    public const float Ambient = 0.12f;      // karanlık müzede her yerde olan taban ışık
    public const float BrightAmbient = 0.7f; // "Karanlık müze" kapalıyken

    public static float Evaluate(Vector2 point, LayerMask walls)
    {
        if (!MuseumLighting.DarkMode) return BrightAmbient;

        float total = Ambient;
        foreach (ExposureSource source in ExposureSource.All)
        {
            Vector2 lightPos = source.transform.position;
            float contribution = Contribution(Vector2.Distance(point, lightPos), source.Radius, source.Strength);
            if (contribution <= 0.01f) continue;
            if (Physics2D.Linecast(lightPos, point, walls)) continue; // duvarın gölgesindeyiz
            total += contribution;
        }
        return Mathf.Clamp01(total);
    }

    // Işığın gücü merkezden kenara yumuşakça azalır (saf fonksiyon, testte kullanılır).
    public static float Contribution(float distance, float radius, float strength)
    {
        float t = Mathf.Clamp01(1f - distance / Mathf.Max(0.01f, radius));
        return strength * t * (2f - t);
    }
}
