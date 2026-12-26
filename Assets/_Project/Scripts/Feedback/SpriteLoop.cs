using UnityEngine;

// Tek bir sprite dizisini döngüde oynatır (mangal alevi, enerji mermisi). Animator kurmaya değmeyen küçük objeler için.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteLoop : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 14f;

    private SpriteRenderer spriteRenderer;
    private float offset;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        offset = Mathf.Abs(transform.position.x * 5.3f + transform.position.y * 2.9f); // yan yana alevler eş zamanlı olmasın
    }

    private void Update()
    {
        if (frames.Length > 0) spriteRenderer.sprite = frames[(int)(Time.time * framesPerSecond + offset) % frames.Length];
    }
}
