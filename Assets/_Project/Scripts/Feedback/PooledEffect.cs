using UnityEngine;

// Parçacık sistemi durunca Unity OnParticleSystemStopped çağırır (Stop Action: Callback) -> havuza dön.
[RequireComponent(typeof(ParticleSystem))]
public class PooledEffect : MonoBehaviour
{
    private void OnParticleSystemStopped() => PrefabPool.Release(GetComponent<ParticleSystem>());
}
