using System;
using UnityEngine;

// İvmelenme / yavaşlama ile akıcı top-down hareket. Fizik FixedUpdate'te Rigidbody2D üzerinden yapılır.
// Normal yürüyüş hızlı ama gürültülüdür; sessiz yürüyüş (Shift) yavaştır, düşmanlar adımları duymaz.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerInputReader input;
    [Header("Hız")]
    [SerializeField] private float maxSpeed = 4.8f;
    [SerializeField] private float sneakSpeed = 2.3f;
    [SerializeField] private float acceleration = 32f;   // birim/sn^2
    [SerializeField] private float deceleration = 42f;
    [Tooltip("X: mevcut hız / hedef hız (0-1), Y: ivme çarpanı. Başta güçlü, tepe hızda yumuşak.")]
    [SerializeField] private AnimationCurve accelerationCurve =
        new AnimationCurve(new Keyframe(0f, 1.6f), new Keyframe(1f, 0.6f));

    [Header("Adım sesi")]
    [SerializeField] private float strideLength = 1.05f;    // kaç birimde bir adım sesi
    [SerializeField] private float walkNoiseRadius = 3.4f;

    public bool IsSneaking { get; private set; }
    public bool IsMoving => rb.linearVelocity.sqrMagnitude > 0.05f;
    public event Action<bool> OnStep; // (sessiz mi)

    private Rigidbody2D rb;
    private float stride;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void FixedUpdate()
    {
        bool playing = GameStateManager.IsPlaying;
        Vector2 direction = playing ? Vector2.ClampMagnitude(input.Move, 1f) : Vector2.zero;
        IsSneaking = playing && input.IsSneaking;
        float targetSpeed = IsSneaking ? sneakSpeed : maxSpeed;

        Vector2 current = rb.linearVelocity;
        float rate = direction.sqrMagnitude > 0.01f
            ? acceleration * accelerationCurve.Evaluate(Mathf.Clamp01(current.magnitude / targetSpeed))
            : deceleration;
        // Mevcut hızı hedefe doğru "rate" kadar yaklaştır -> ani başlama/durma yok.
        rb.linearVelocity = Vector2.MoveTowards(current, direction * targetSpeed, rate * Time.fixedDeltaTime);

        if (playing) TrackSteps(rb.linearVelocity.magnitude * Time.fixedDeltaTime);
    }

    private void TrackSteps(float distance)
    {
        stride += distance;
        if (stride < (IsSneaking ? strideLength * 0.8f : strideLength)) return;
        stride = 0f;
        Sfx.Play(SfxId.Footstep, IsSneaking ? 0.25f : 1f);
        if (!IsSneaking) NoiseSystem.Emit(rb.position, walkNoiseRadius, NoiseKind.Footstep);
        OnStep?.Invoke(IsSneaking);
    }
}
