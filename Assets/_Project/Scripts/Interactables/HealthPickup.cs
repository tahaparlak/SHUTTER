using UnityEngine;

// Yaşam iksiri: bir can geri verir. Can doluysa alınmaz.
public class HealthPickup : Pickup
{
    [SerializeField] private int amount = 1;

    protected override bool TryCollect(GameObject player)
    {
        if (!player.TryGetComponent(out PlayerHealth health) || !health.Heal(amount)) return false;
        Sfx.Play(SfxId.HealthCollect);
        return true;
    }
}
