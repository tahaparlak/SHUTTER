using UnityEngine;

// Toplanması gereken antik obje. Sahnedeki aktif Relic sayısı statik sayaçla tutulur,
// PlayerInventory toplam hedefi buradan alır.
public class Relic : Pickup
{
    public static int ActiveCount { get; private set; }

    private void OnEnable() => ActiveCount++;
    private void OnDisable() => ActiveCount--;

    protected override bool TryCollect(GameObject player)
    {
        if (!player.TryGetComponent(out PlayerInventory inventory)) return false;
        inventory.AddRelic();
        Sfx.Play(SfxId.RelicCollect);
        return true;
    }
}
