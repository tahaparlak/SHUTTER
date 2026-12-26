using System;
using System.Collections.Generic;
using UnityEngine;

// Toplanan emanetler ve atılabilir paralar. Toplam emanet sayısı sahneden otomatik alınır,
// böylece yeni bölümde (veya rastgele haritada) kod değiştirmeden farklı sayı kullanılabilir.
public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int maxCoins = 9;

    public event Action<int, int> OnRelicsChanged; // (toplanan, toplam)
    public event Action<int> OnCoinsChanged;

    private readonly List<Sprite> relicSprites = new List<Sprite>();
    public IReadOnlyList<Sprite> RelicSprites => relicSprites; // HUD hangi emanetlerin alındığını gösterir
    public int Collected => relicSprites.Count;
    public int Total { get; private set; }
    public int Coins { get; private set; }
    public bool HasAllRelics => Collected >= Total;

    private void Awake() => Coins = GameSession.Difficulty.startCoins;

    private void Start()
    {
        Total = Relic.ActiveCount;
        OnRelicsChanged?.Invoke(Collected, Total);
        OnCoinsChanged?.Invoke(Coins);
    }

    public void AddRelic(Sprite sprite)
    {
        relicSprites.Add(sprite);
        OnRelicsChanged?.Invoke(Collected, Total);
    }

    public bool AddCoins(int amount)
    {
        if (Coins >= maxCoins) return false;
        Coins = Mathf.Min(maxCoins, Coins + amount);
        OnCoinsChanged?.Invoke(Coins);
        return true;
    }

    public bool TrySpendCoin()
    {
        if (Coins <= 0) return false;
        Coins--;
        OnCoinsChanged?.Invoke(Coins);
        return true;
    }
}
