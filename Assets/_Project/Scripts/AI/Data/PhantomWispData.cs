using UnityEngine;

[CreateAssetMenu(fileName = "PhantomWispData", menuName = "SHUTTER/Enemy Data/Phantom Wisp")]
public class PhantomWispData : EnemyData
{
    [Header("Menzilli saldırı")]
    public float combatMoveSpeed = 2.2f;
    public float preferredDistance = 5f;  // bu mesafeyi korumaya çalışır
    public float fireCooldown = 1.4f;
    public float castTime = 0.45f;        // ateş etmeden önceki toplanma animasyonu (uyarı)
    public float projectileSpeed = 6f;
    public int projectileDamage = 1;
    public int projectilesPerShot = 1;
    public float spreadAngle = 12f;
    [Tooltip("0: olduğun yere, 1: gittiğin yere nişan alır")] [Range(0f, 1f)] public float aimPrediction = 0.35f;

    [Header("Kaçış")]
    public float tooCloseDistance = 2.2f; // oyuncu bundan yakınsa kaçar
    public float fleeSpeed = 4f;
    public float fleeDistance = 6f;
    public float fleeDuration = 2f;
}
