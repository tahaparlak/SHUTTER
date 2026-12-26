using UnityEngine;

// Karakterin görseli duvarın üstüne binmesin: başı üst duvara, ayakları alt duvarın kenarına girecekse
// çizimi boş tarafa kaydırır. Yalnızca görüntüyü etkiler; fizik ve yapay zekâ konumu değişmez.
public class KeepOffWall : MonoBehaviour
{
    [SerializeField] private Transform[] parts;            // gövde, gölge gibi birlikte kayan parçalar
    [SerializeField] private float headHeight = 1f;        // başın tepesi, konumun bu kadar üstünde
    [SerializeField] private float footDepth = 0.62f;    // ayaklar (0,27) + alttaki duvarın zemine taşan üst kenarı (0,35)
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private float castRadius = 0.2f;
    [SerializeField] private float smoothSpeed = 7f;       // birim/sn

    private Vector3[] home;
    private float shift;

    private void Awake()
    {
        home = new Vector3[parts.Length];
        for (int i = 0; i < parts.Length; i++) home[i] = parts[i].localPosition;
    }

    private void LateUpdate()
    {
        float limit = headHeight + footDepth;
        float target = ShiftDown(SpaceTowards(Vector2.up, limit), SpaceTowards(Vector2.down, limit), headHeight, footDepth);
        if (Mathf.Approximately(shift, target)) return;
        shift = Mathf.MoveTowards(shift, target, smoothSpeed * Time.deltaTime);
        for (int i = 0; i < parts.Length; i++) parts[i].localPosition = home[i] + Vector3.down * shift;
    }

    // Görsel ne kadar aşağı (eksi ise yukarı) kaymalı? İki tarafa birden yer yoksa (dar koridor) farkı ortalar.
    public static float ShiftDown(float spaceUp, float spaceDown, float head, float foot)
    {
        float atLeast = head - spaceUp, atMost = spaceDown - foot;
        return atLeast <= atMost ? Mathf.Clamp(0f, atLeast, atMost) : (atLeast + atMost) * 0.5f;
    }

    // Verilen yönde duvara kadar olan boşluk (en çok "limit")
    private float SpaceTowards(Vector2 direction, float limit)
    {
        RaycastHit2D hit = Physics2D.CircleCast(transform.position, castRadius, direction, limit - castRadius, wallMask);
        return hit.collider != null ? hit.distance + castRadius : limit;
    }
}
