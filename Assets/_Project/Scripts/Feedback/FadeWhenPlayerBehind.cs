using UnityEngine;

// Sütun gibi yüksek dekorlar, oyuncu arkasına geçince yarı saydamlaşır (kontrolü kaybetmemek için).
public class FadeWhenPlayerBehind : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float halfWidth = 0.75f;
    [SerializeField] private float height = 2.2f;
    [SerializeField, Range(0f, 1f)] private float fadedAlpha = 0.45f;

    private Transform player;

    private void Start()
    {
        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found != null) player = found.transform;
    }

    private void Update()
    {
        if (player == null) return;
        Vector2 offset = player.position - transform.position;
        bool behind = offset.y > 0f && offset.y < height && Mathf.Abs(offset.x) < halfWidth;
        Color c = spriteRenderer.color;
        float target = behind ? fadedAlpha : 1f;
        if (Mathf.Approximately(c.a, target)) return;
        c.a = Mathf.MoveTowards(c.a, target, Time.deltaTime * 4f);
        spriteRenderer.color = c;
    }
}
