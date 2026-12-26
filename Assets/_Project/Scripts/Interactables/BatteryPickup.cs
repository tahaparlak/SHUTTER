using UnityEngine;

// Flaş şarjını doldurur. Şarj zaten doluysa alınmaz (boşa gitmesin).
public class BatteryPickup : Pickup
{
    [SerializeField] private float chargeAmount = 50f;

    protected override bool TryCollect(GameObject player)
    {
        if (!player.TryGetComponent(out FlashCamera flash) || flash.IsFull) return false;
        flash.AddCharge(chargeAmount);
        Sfx.Play(SfxId.BatteryCollect);
        return true;
    }
}
