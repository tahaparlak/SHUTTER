using UnityEngine;

// İvmelenme / yavaşlama ile akıcı top-down hareket.
// Fizik FixedUpdate'te, Rigidbody2D.linearVelocity üzerinden yapılır (duvarlara doğru çarpar).
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;

    [Header("Speed")]
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float acceleration = 30f;   // birim/sn^2
    [SerializeField] private float deceleration = 40f;

    [Tooltip("X: mevcut hız / maxSpeed (0-1), Y: ivme çarpanı. Başta güçlü, tepe hızda yumuşak.")]
    [SerializeField] private AnimationCurve accelerationCurve =
        new AnimationCurve(new Keyframe(0f, 1.6f), new Keyframe(1f, 0.6f));

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!GameStateManager.IsPlaying) return;

        Vector2 inputDir = Vector2.ClampMagnitude(input.Move, 1f);
        Vector2 targetVelocity = inputDir * maxSpeed;
        Vector2 current = rb.linearVelocity;

        bool isAccelerating = inputDir.sqrMagnitude > 0.01f;
        float rate;
        if (isAccelerating)
        {
            float speed01 = Mathf.Clamp01(current.magnitude / maxSpeed);
            rate = acceleration * accelerationCurve.Evaluate(speed01);
        }
        else
        {
            rate = deceleration;
        }

        // Mevcut hızı hedef hıza doğru "rate" kadar yaklaştır -> ani başlama/durma yok.
        rb.linearVelocity = Vector2.MoveTowards(current, targetVelocity, rate * Time.fixedDeltaTime);
    }
}
