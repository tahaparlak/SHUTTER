using UnityEngine;

// Ana menü arka planı: derinlik katmanları fareyle hafifçe kayar (parallax). Ara sıra flaş patlar ve
// karanlık salonda saklanan muhafızlar bir anlığına görünür.
public class MenuBackdrop : MonoBehaviour
{
    [System.Serializable]
    public struct Layer { public Transform transform; public float shift; }

    [SerializeField] private Layer[] layers;
    [SerializeField] private SpriteRenderer litHall;   // aydınlık hâli; saydamlığı flaşla açılır
    [SerializeField] private SpriteRenderer burst;     // makineden çıkan parıltı
    [SerializeField] private Camera cam;
    [SerializeField] private Vector2 artSize = new Vector2(18f, 10.125f);
    [SerializeField] private Vector2 interval = new Vector2(6f, 10f);

    private Vector3[] home;
    private Vector2 smooth;
    private float timer = 2.2f, glow;

    private void Awake()
    {
        home = new Vector3[layers.Length];
        for (int i = 0; i < layers.Length; i++) home[i] = layers[i].transform.localPosition;
        Apply();
    }

    private void Update()
    {
        // Her en-boy oranında ekranı kaplasın
        float height = cam.orthographicSize * 2f, width = height * cam.aspect;
        transform.localScale = Vector3.one * (Mathf.Max(width / artSize.x, height / artSize.y) * 1.06f);

        Vector2 pointer = UnityEngine.InputSystem.Pointer.current != null ? UnityEngine.InputSystem.Pointer.current.position.ReadValue() : Vector2.zero;
        Vector2 p = new Vector2(Mathf.Clamp01(pointer.x / Screen.width), Mathf.Clamp01(pointer.y / Screen.height)) * 2f - Vector2.one;
        Vector2 drift = new Vector2(Mathf.Sin(Time.time * 0.23f), Mathf.Sin(Time.time * 0.31f)) * 0.25f;
        smooth = Vector2.Lerp(smooth, p + drift, 1f - Mathf.Exp(-3f * Time.deltaTime));
        for (int i = 0; i < layers.Length; i++)
            layers[i].transform.localPosition = home[i] - (Vector3)(smooth * layers[i].shift);

        timer -= Time.deltaTime;
        if (timer <= 0f) Flash(1f);
        glow = Mathf.MoveTowards(glow, 0f, Time.deltaTime * 0.75f);
        Apply();
    }

    public void Flash(float power)
    {
        timer = Random.Range(interval.x, interval.y);
        glow = Mathf.Max(glow, power);
        if (power >= 1f) Sfx.Play(SfxId.Flash, 0.35f);
    }

    private void Apply()
    {
        litHall.color = new Color(1f, 1f, 1f, glow * glow);
        burst.color = new Color(1f, 0.95f, 0.8f, Mathf.Pow(glow, 5f));
    }
}
