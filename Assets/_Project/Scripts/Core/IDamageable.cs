using UnityEngine;

// Hasar alabilen her şey (şu an sadece Player) bu arayüzü uygular.
// Düşman/mermi/tuzak "kime vurduğunu" bilmek zorunda kalmaz -> gevşek bağlılık.
public interface IDamageable
{
    void TakeDamage(int amount, Vector2 sourcePosition);
}
