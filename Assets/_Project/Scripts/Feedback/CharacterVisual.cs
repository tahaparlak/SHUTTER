using UnityEngine;

// Karakter görseli: yürürken iki kare arasında geçiş yapar, baktığı yöne göre sağa/sola döner, adımda hafifçe zıplar.
// Yön kaynağı: oyuncuda nişan yönü (PlayerAim), düşmanda yol takipçisinin baktığı yön, yoksa hız.
public class CharacterVisual : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite stepSprite;
    [SerializeField] private float frameTime = 0.15f;
    [SerializeField] private float bobAmount = 0.04f;
    [SerializeField] private bool floating; // Phantom Wisp: yürümez, sürekli süzülür

    private const float MoveThreshold = 0.05f;

    private Rigidbody2D rb;
    private PlayerAim aim;
    private EnemyPathFollower follower;
    private Vector3 baseLocalPosition;
    private float frameTimer;
    private bool onStepFrame;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponentInParent<Rigidbody2D>();
        aim = GetComponentInParent<PlayerAim>();
        follower = GetComponentInParent<EnemyPathFollower>();
        baseLocalPosition = transform.localPosition;
    }

    private void Update()
    {
        if (spriteRenderer == null) return;

        Vector2 velocity = rb != null ? rb.linearVelocity : Vector2.zero;
        bool moving = velocity.sqrMagnitude > MoveThreshold * MoveThreshold;

        // Yön (sprite'lar sağa bakacak şekilde çizildi)
        float faceX = aim != null ? aim.AimDirection.x
                    : follower != null ? follower.Facing.x
                    : velocity.x;
        if (Mathf.Abs(faceX) > 0.1f) spriteRenderer.flipX = faceX < 0f;

        // Kare animasyonu
        if (moving || floating)
        {
            frameTimer += Time.deltaTime;
            if (frameTimer >= frameTime)
            {
                frameTimer = 0f;
                onStepFrame = !onStepFrame;
                if (aim != null && !floating) Sfx.Play(SfxId.Footstep); // sadece oyuncunun adımları duyulur
            }
        }
        else
        {
            frameTimer = 0f;
            onStepFrame = false;
        }
        spriteRenderer.sprite = onStepFrame && stepSprite != null ? stepSprite : idleSprite;

        // Zıplama / süzülme
        float bob = 0f;
        if (floating) bob = Mathf.Sin(Time.time * 3f) * bobAmount * 1.5f;
        else if (moving) bob = Mathf.Abs(Mathf.Sin(Time.time * Mathf.PI / frameTime)) * bobAmount;
        transform.localPosition = baseLocalPosition + new Vector3(0f, bob, 0f);
    }
}
