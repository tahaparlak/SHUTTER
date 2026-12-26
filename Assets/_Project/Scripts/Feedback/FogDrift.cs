using UnityEngine;

// Yer sisi: iki dikişsiz doku katmanı kamerayla birlikte gider ama dünyaya göre kayar.
// Doku, mesh'in UV'si kaydırılarak dolaştırılır; tek dörtgenle bütün harita sislenmiş görünür.
[RequireComponent(typeof(MeshRenderer))]
public class FogDrift : MonoBehaviour
{
    [SerializeField] private Vector2 wind = new Vector2(0.18f, 0.05f); // dünya birimi/sn
    [SerializeField] private float tileSize = 11f;                     // dokunun dünyadaki boyu
    [SerializeField] private int sortingOrder = 30;

    private static readonly int MainTexSt = Shader.PropertyToID("_MainTex_ST");
    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock block;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = sortingOrder;
        block = new MaterialPropertyBlock();
    }

    private void LateUpdate()
    {
        Vector2 size = transform.lossyScale;
        Vector2 corner = (Vector2)transform.position - size * 0.5f - wind * Time.time;
        block.SetVector(MainTexSt, new Vector4(size.x / tileSize, size.y / tileSize, Mathf.Repeat(corner.x / tileSize, 1f), Mathf.Repeat(corner.y / tileSize, 1f)));
        meshRenderer.SetPropertyBlock(block);
    }
}
