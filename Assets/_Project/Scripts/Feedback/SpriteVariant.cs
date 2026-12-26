using UnityEngine;

// Aynı prefab'ın kopyaları farklı görünsün: bölümdeki kaçıncı kopya olduğuna göre listeden sırayla sprite seçer.
// Böylece bir bölümdeki emanetler (maske, ankh, scarab, göz) birbirini tekrarlamaz ve her açılışta aynı kalır.
public class SpriteVariant : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] variants;

    private void Awake()
    {
        if (variants.Length > 0) spriteRenderer.sprite = variants[CopiesBefore() % variants.Length];
    }

    private int CopiesBefore()
    {
        // Emanetin sprite'ı alt objededir; sayılan, sahnedeki kök kopyalardır.
        Transform root = transform;
        while (root.parent != null && root.parent.name != "Spawned") root = root.parent;
        if (root.parent == null) return 0;
        int count = 0;
        for (int i = 0; i < root.GetSiblingIndex(); i++)
            if (root.parent.GetChild(i).name == root.name) count++;
        return count;
    }
}
