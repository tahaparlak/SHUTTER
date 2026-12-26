using UnityEngine;

// Aynı prefab'ın kopyaları farklı görünsün: konuma göre (deterministik) listeden bir sprite seçer.
// Örn. emanetler: altın maske / ankh / scarab.
public class SpriteVariant : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] variants;

    private void Awake()
    {
        if (spriteRenderer == null || variants == null || variants.Length == 0) return;
        Vector3 p = transform.position;
        int h = Mathf.Abs(Mathf.RoundToInt(p.x) * 73856093 ^ Mathf.RoundToInt(p.y) * 19349663);
        spriteRenderer.sprite = variants[h % variants.Length];
    }
}
