using UnityEngine;

// Para kesesi: düşmanları oyalamak için atılabilir para verir.
public class CoinPickup : Pickup
{
    [SerializeField] private int amount = 2;

    protected override bool TryCollect(GameObject player)
    {
        if (!player.TryGetComponent(out PlayerInventory inventory) || !inventory.AddCoins(amount)) return false;
        Sfx.Play(SfxId.CoinCollect);
        return true;
    }
}
