using UnityEngine;

// Toplanması gereken emanet. Sahnedeki aktif emanet sayısı statik sayaçla tutulur,
// PlayerInventory toplam hedefi buradan alır.
public class Relic : Pickup
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    public static int ActiveCount { get; private set; }
    public Sprite Sprite => spriteRenderer.sprite;

    private void OnEnable() => ActiveCount++;
    private void OnDisable() => ActiveCount--;

    protected override bool TryCollect(GameObject player)
    {
        if (!player.TryGetComponent(out PlayerInventory inventory)) return false;
        inventory.AddRelic(Sprite);
        Sfx.Play(SfxId.RelicCollect);
        GameEvents.RaiseRelicCollected(this);
        return true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => ActiveCount = 0;
}
