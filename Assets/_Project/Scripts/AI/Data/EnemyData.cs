using UnityEngine;

// Tüm düşmanların ortak ayarları. Somut tipler (Guard/Wisp/Sentinel) bundan türetilir.
// ScriptableObject sayesinde değerler kodda değil, Inspector'da asset olarak tutulur.
public abstract class EnemyData : ScriptableObject
{
    [Header("Devriye")]
    public float patrolSpeed = 1.5f;
    public float patrolWaitTime = 1.2f;
    [Tooltip("Devriye noktası verilmezse doğduğu yerin etrafında bu yarıçapta rastgele nokta seçilir.")]
    public float patrolRadius = 4f;

    [Header("Görme")]
    public float viewDistance = 6f;
    [Range(10f, 360f)] public float viewAngle = 90f;
    [Tooltip("Bu mesafenin içinde açıya bakılmaz (arkasından çok yaklaşırsan fark eder). Sessiz yürürken yarıya iner.")]
    public float proximityRadius = 1.2f;
    [Tooltip("Orta ışıkta, orta mesafede oyuncuyu tam fark etme süresi (sn).")]
    public float detectionTime = 0.9f;
    [Tooltip("Oyuncuyu bu kadar süre göremezse kovalamayı bırakıp aramaya başlar.")]
    public float loseSightTime = 2.5f;

    [Header("Duyma ve arama")]
    [Tooltip("1 = normal kulak, 0 = sağır")] public float hearing = 1f;
    public float investigateSpeed = 2.2f;
    public float lookAroundTime = 2.2f;
    public float searchTime = 7f;
    public float searchRadius = 3.5f;
    [Tooltip("Oyuncuyu fark edince bu mesafedeki arkadaşlarını uyarır.")] public float alertRadius = 6f;

    [Header("Yol bulma")]
    public float repathInterval = 0.35f;
}
