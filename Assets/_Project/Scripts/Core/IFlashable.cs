using UnityEngine;

// Flaştan etkilenen her şey (düşmanlar, sensörlü kapı) bu arayüzü uygular.
// FlashCamera hedefin türünü bilmez, sadece OnFlashed() çağırır.
public interface IFlashable
{
    void OnFlashed(Vector2 flashOrigin);
}
