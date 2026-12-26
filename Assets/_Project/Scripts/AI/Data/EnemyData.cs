using UnityEngine;

// Tüm düşmanların ortak ayarları. Somut tipler (Guard/Wisp) bundan türetilir.
// ScriptableObject sayesinde değerler kodda değil, Inspector'da asset olarak tutulur.
public abstract class EnemyData : ScriptableObject
{
    [Header("Patrol")]
    public float patrolSpeed = 1.5f;
    public float patrolWaitTime = 1.2f;
    [Tooltip("Devriye noktası verilmezse spawn etrafında bu yarıçapta rastgele nokta seçilir.")]
    public float patrolRadius = 4f;

    [Header("Perception")]
    public float viewDistance = 6f;
    [Range(10f, 360f)] public float viewAngle = 90f;
    [Tooltip("Bu mesafenin içinde açıya bakılmaz (arkasından çok yaklaşırsan fark eder).")]
    public float proximityRadius = 1.2f;
    [Tooltip("Oyuncuyu bu kadar süre göremezse devriyeye döner.")]
    public float loseSightTime = 2.5f;

    [Header("Pathfinding")]
    public float repathInterval = 0.35f;
}
