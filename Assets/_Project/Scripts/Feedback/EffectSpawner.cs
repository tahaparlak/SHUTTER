using UnityEngine;

// Tek seferlik parçacık efektlerini havuzdan çıkarıp oynatır; bitince PooledEffect havuza geri koyar.
public static class EffectSpawner
{
    public static ParticleSystem Spawn(ParticleSystem prefab, Vector3 position, float angle = 0f)
    {
        if (prefab == null) return null;
        ParticleSystem effect = PrefabPool.Get(prefab, position, Quaternion.Euler(0f, 0f, angle));
        effect.Clear(true);
        effect.Play(true);
        return effect;
    }
}
