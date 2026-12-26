using System;
using UnityEngine;

// Oyun içi olayların yayın noktası. İstatistik, başarım, müzik ve arayüz buraya abone olur;
// olayı üreten sınıflar kimin dinlediğini bilmez (Observer deseni).
public static class GameEvents
{
    public static event Action<EnemyBase> PlayerSpotted;     // düşman oyuncuyu fark etti
    public static event Action<EnemyBase> EnemyFlashed;      // düşman flaş yedi
    public static event Action<int> FlashResolved;           // bir flaşta vurulan düşman sayısı
    public static event Action CoinThrown;
    public static event Action<EnemyBase> EnemyDistracted;   // düşman paranın sesine gitti
    public static event Action<Relic> RelicCollected;
    public static event Action DoorOpened;
    public static event Action<string> HintRequested;        // ekranda kısa ipucu göster

    public static void RaisePlayerSpotted(EnemyBase e) => PlayerSpotted?.Invoke(e);
    public static void RaiseEnemyFlashed(EnemyBase e) => EnemyFlashed?.Invoke(e);
    public static void RaiseFlashResolved(int hits) => FlashResolved?.Invoke(hits);
    public static void RaiseCoinThrown() => CoinThrown?.Invoke();
    public static void RaiseEnemyDistracted(EnemyBase e) => EnemyDistracted?.Invoke(e);
    public static void RaiseRelicCollected(Relic r) => RelicCollected?.Invoke(r);
    public static void RaiseDoorOpened() => DoorOpened?.Invoke();
    public static void ShowHint(string text) => HintRequested?.Invoke(text);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        PlayerSpotted = null; EnemyFlashed = null; FlashResolved = null; CoinThrown = null;
        EnemyDistracted = null; RelicCollected = null; DoorOpened = null; HintRequested = null;
    }
}
