using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Işık mühürlü kapı: flaşla vurulunca yere gömülerek açılır. Wall layer'ındadır (kapalıyken duvar gibi davranır).
// Açılınca collider kapanır ve A* ızgarası yenilenir; artık düşmanlar da buradan geçebilir.
public class FlashDoor : MonoBehaviour, IFlashable
{
    [SerializeField] private Collider2D solidCollider;
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private Sprite frontSprite;            // yatay duvardaki kapı
    [SerializeField] private Sprite sideSprite;             // dikey duvardaki kapı
    [SerializeField] private SpriteRenderer eye;            // ortadaki göz mührü
    [SerializeField] private Light2D eyeLight;
    [SerializeField] private ShadowCaster2D shadowCaster;
    [SerializeField] private ParticleSystem openEffectPrefab;
    [SerializeField] private Color lockedColor = new Color(1f, 0.32f, 0.2f);
    [SerializeField] private Color openColor = new Color(0.4f, 1f, 0.85f);
    [SerializeField] private float openTime = 0.7f;
    [SerializeField] private float sinkDepth = 1.45f;
    [SerializeField] private float noiseRadius = 5f;
    [SerializeField] private float frontEyeHeight = 0.61f;  // göz mührünün kapı görselindeki yüksekliği
    [SerializeField] private float sideEyeHeight = 0.9f;

    public bool IsOpen { get; private set; }

    private void Start()
    {
        // Yönü komşu duvarlardan anla: solu ve sağı duvarsa kapı güneye bakar.
        bool horizontal = IsWall(Vector2.left) && IsWall(Vector2.right);
        doorRenderer.sprite = horizontal ? frontSprite : sideSprite;
        eye.transform.localPosition = new Vector3(0f, horizontal ? frontEyeHeight : sideEyeHeight, 0f);
        SetEye(lockedColor);
    }

    private bool IsWall(Vector2 direction)
    {
        foreach (Collider2D c in Physics2D.OverlapPointAll((Vector2)transform.position + direction, 1 << gameObject.layer))
            if (c != solidCollider) return true;
        return false;
    }

    private void Update()
    {
        if (!IsOpen) eyeLight.intensity = 0.75f + Mathf.Sin(Time.time * 2.6f) * 0.2f; // mühür nefes alır
    }

    public void OnFlashed(Vector2 flashOrigin)
    {
        if (IsOpen) return;
        IsOpen = true;
        StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {
        SetEye(openColor);
        Sfx.Play(SfxId.DoorOpen, transform.position);
        NoiseSystem.Emit(transform.position, noiseRadius, NoiseKind.Door);
        GameEvents.RaiseDoorOpened();
        EffectSpawner.Spawn(openEffectPrefab, transform.position);
        yield return new WaitForSeconds(0.18f);

        solidCollider.enabled = false;
        if (shadowCaster != null) shadowCaster.enabled = false;
        if (PathGrid.Instance != null) PathGrid.Instance.Rebuild();

        // Kapı, maskenin altına doğru iner; SpriteMask yerin altında kalan kısmı gizler.
        Transform t = doorRenderer.transform;
        Vector3 start = t.localPosition;
        for (float p = 0f; p < 1f; p += Time.deltaTime / openTime)
        {
            float shake = Mathf.Sin(p * 90f) * 0.02f * (1f - p);
            t.localPosition = start + new Vector3(shake, -sinkDepth * p * p, 0f);
            eyeLight.intensity = Mathf.Lerp(1.6f, 0f, p);
            yield return null;
        }
        t.gameObject.SetActive(false);
        eyeLight.enabled = false;
    }

    private void SetEye(Color color)
    {
        eye.color = color;
        eyeLight.color = color;
    }
}
