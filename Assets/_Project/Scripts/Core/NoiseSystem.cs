using System;
using UnityEngine;

public enum NoiseKind { Footstep, Flash, Coin, Door }

// Gürültü olayı: nerede, ne kadar uzaktan duyulur, neyden geldi.
public readonly struct Noise
{
    public readonly Vector2 Position;
    public readonly float Radius;
    public readonly NoiseKind Kind;
    public Noise(Vector2 position, float radius, NoiseKind kind) { Position = position; Radius = radius; Kind = kind; }
}

// Ses yayılımı: ses çıkaran Emit() der, düşmanlar OnNoise'u dinleyip kendi işitme menziline göre tepki verir.
public static class NoiseSystem
{
    public const float WallDamping = 0.6f; // arada duvar varsa sesin menzili bu orana düşer

    public static event Action<Noise> OnNoise;
    public static void Emit(Vector2 position, float radius, NoiseKind kind) => OnNoise?.Invoke(new Noise(position, radius, kind));

    // Saf kural (test edilebilir): dinleyici bu sesi duyar mı?
    public static bool IsAudible(float distance, float radius, float hearing, bool wallBetween) =>
        distance <= radius * hearing * (wallBetween ? WallDamping : 1f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => OnNoise = null;
}
