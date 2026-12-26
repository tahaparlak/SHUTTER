using System;
using UnityEngine;

// Toplanan Relic sayısını tutar. Toplam sayı sahnedeki Relic'lerden otomatik alınır,
// böylece yeni bir bölümde kod değiştirmeden farklı sayıda Relic kullanılabilir.
public class PlayerInventory : MonoBehaviour
{
    public event Action<int, int> OnRelicsChanged; // (collected, total)

    public int Collected { get; private set; }
    public int Total { get; private set; }
    public bool HasAllRelics => Collected >= Total;

    private void Start()
    {
        Total = Relic.ActiveCount;
        OnRelicsChanged?.Invoke(Collected, Total);
    }

    public void AddRelic()
    {
        Collected++;
        OnRelicsChanged?.Invoke(Collected, Total);
    }
}
