using UnityEngine;

[CreateAssetMenu(fileName = "PhantomWispData", menuName = "SHUTTER/Enemy Data/Phantom Wisp")]
public class PhantomWispData : EnemyData
{
    [Header("Ranged Attack")]
    public float combatMoveSpeed = 2.2f;
    public float preferredDistance = 5f;  // bu mesafeyi korumaya çalışır
    public float fireCooldown = 1.4f;
    public float projectileSpeed = 6f;
    public int projectileDamage = 1;

    [Header("Flee")]
    public float tooCloseDistance = 2.2f; // oyuncu bundan yakınsa kaçar
    public float fleeSpeed = 4f;
    public float fleeDistance = 6f;
    public float fleeDuration = 2f;
}
