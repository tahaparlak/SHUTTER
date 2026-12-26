using UnityEngine;

// Zorluk seviyesi: kural değiştirmez, yalnızca sayıları ölçekler.
// Yeni zorluk = yeni asset -> kod değişmez.
[CreateAssetMenu(fileName = "Difficulty", menuName = "SHUTTER/Difficulty Profile")]
public class DifficultyProfile : ScriptableObject
{
    public string displayName = "NORMAL";
    [TextArea] public string description;
    public Color color = Color.white;

    [Header("Oyuncu")]
    public int playerHealth = 5;
    public int startCoins = 3;
    [Tooltip("Flaşın saniyede kendiliğinden dolan şarjı")] public float flashRecharge = 2f;

    [Header("Düşman")]
    [Tooltip("Fark edilme hızı çarpanı")] public float detection = 1f;
    [Tooltip("Hareket hızı çarpanı")] public float enemySpeed = 1f;
    [Tooltip("Flaşla sersemleme süresi çarpanı")] public float stunTime = 1f;

    [Header("Puan")]
    public float scoreMultiplier = 1f;
}
