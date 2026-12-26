using UnityEngine;

// Kandil yağı: flaş şarjını doldurur. Şarj zaten doluysa alınmaz (boşa gitmesin).
public class OilPickup : Pickup
{
    [SerializeField] private float chargeAmount = 50f;

    protected override bool TryCollect(GameObject player)
    {
        if (!player.TryGetComponent(out FlashCamera flash) || flash.IsFull) return false;
        flash.AddCharge(chargeAmount);
        Sfx.Play(SfxId.OilCollect);
        return true;
    }
}
