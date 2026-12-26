using UnityEngine;

// Para atma (sağ tık): para düştüğü yerde ses çıkarır ve duyan düşmanlar oraya bakmaya gider.
public class CoinThrower : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerAim aim;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ThrownCoin coinPrefab;
    [SerializeField] private float maxDistance = 7f;
    [SerializeField] private float cooldown = 0.4f;
    [SerializeField] private LayerMask wallMask;

    private float timer;

    private void OnEnable() => input.OnThrowPressed += TryThrow;
    private void OnDisable() => input.OnThrowPressed -= TryThrow;
    private void Update() => timer -= Time.deltaTime;

    public void TryThrow()
    {
        if (!GameStateManager.IsPlaying || timer > 0f) return;
        if (!inventory.TrySpendCoin()) { Sfx.Play(SfxId.FlashEmpty, 0.6f); return; }
        timer = cooldown;
        ThrownCoin coin = PrefabPool.Get(coinPrefab, transform.position, Quaternion.identity);
        coin.Launch(transform.position, FindLandingPoint());
        Sfx.Play(SfxId.CoinThrow);
        GameEvents.RaiseCoinThrown();
    }

    // İmlecin gösterdiği yer; menzille sınırlı ve duvarın önünde durur.
    private Vector2 FindLandingPoint()
    {
        Vector2 from = transform.position;
        Vector2 toAim = Vector2.ClampMagnitude(aim.AimPoint - from, maxDistance);
        RaycastHit2D hit = Physics2D.CircleCast(from, 0.12f, toAim.normalized, toAim.magnitude, wallMask);
        return hit.collider != null ? hit.centroid : from + toAim;
    }
}
