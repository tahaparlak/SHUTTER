using UnityEngine;

[CreateAssetMenu(fileName = "SentinelData", menuName = "SHUTTER/Enemy Data/Horus Sentinel")]
public class SentinelData : EnemyData
{
    [Header("Heykel")]
    public float wakeDistance = 7f;     // oyuncu bu mesafede görünürse uyanır
    public float stalkSpeed = 4.4f;     // bakılmadığı sürece
    [Tooltip("Oyuncunun bakış yönünden en çok bu kadar sapan açı 'bakılıyor' sayılır (tek taraf).")]
    public float gazeHalfAngle = 50f;
    public float gazeDistance = 9f;
    public float flashFreezeTime = 4f;  // flaş yiyince bakılmasa da donuk kalma süresi

    [Header("Saldırı")]
    public float attackRange = 1.05f;
    public float attackWindup = 0.35f;
    public float attackCooldown = 1.3f;
    public int attackDamage = 1;
}
