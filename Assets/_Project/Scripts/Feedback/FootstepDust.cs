using UnityEngine;

// Yürürken ayak altından küçük toz kalkar; sessiz yürürken kalkmaz.
public class FootstepDust : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private ParticleSystem dustPrefab;
    [SerializeField] private Vector2 footOffset = new Vector2(0f, -0.25f);

    private void OnEnable() => movement.OnStep += Spawn;
    private void OnDisable() => movement.OnStep -= Spawn;

    private void Spawn(bool silent)
    {
        if (!silent) EffectSpawner.Spawn(dustPrefab, transform.position + (Vector3)footOffset);
    }
}
