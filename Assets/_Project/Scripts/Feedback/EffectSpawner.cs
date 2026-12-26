using UnityEngine;

// Tek seferlik parçacık efektlerini oluşturup iş bitince yok eden küçük yardımcı.
// (Prototip için yeterli; büyük projede object pooling kullanılır.)
public static class EffectSpawner
{
    public static void Spawn(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null) return;

        ParticleSystem instance = Object.Instantiate(prefab, position, Quaternion.identity);
        instance.Play();
        ParticleSystem.MainModule main = instance.main;
        Object.Destroy(instance.gameObject, main.duration + main.startLifetime.constantMax);
    }
}
