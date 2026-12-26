using UnityEngine;

[CreateAssetMenu(fileName = "ShadowGuardData", menuName = "SHUTTER/Enemy Data/Shadow Guard")]
public class ShadowGuardData : EnemyData
{
    [Header("Chase")]
    public float chaseSpeed = 3.2f;

    [Header("Attack")]
    public float attackRange = 1.0f;
    public float attackWindup = 0.35f;   // vurmadan önce "uyarı" süresi
    public float attackCooldown = 0.8f;
    public int attackDamage = 1;

    [Header("Stun")]
    public float stunDuration = 2.5f;
}
