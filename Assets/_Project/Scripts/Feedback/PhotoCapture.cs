using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Flaş bir düşmanı yakalayınca o anın gerçek fotoğrafını çeker: ikinci bir kamera, flaşın önündeki alanı
// küçük bir dokuya çizer. Fotoğraflar HUD'da polaroid olarak belirir ve bitiş ekranında albüm olur.
public class PhotoCapture : MonoBehaviour
{
    private const int MaxPhotos = 4, Size = 256;

    [SerializeField] private Camera photoCamera;
    [SerializeField] private float exposureDelay = 0.09f; // flaşın en parlak anı fotoğrafı beyaza boğmasın

    private Vector2 subjectSum;
    private int subjectCount;

    public static event Action<Texture> OnPhotoTaken;
    public static readonly List<RenderTexture> Album = new List<RenderTexture>();

    private void Awake()
    {
        ClearAlbum();
        photoCamera.enabled = false; // yalnızca fotoğraf anında çizer
    }

    private void OnEnable()
    {
        GameEvents.EnemyFlashed += AddSubject;
        GameEvents.FlashResolved += HandleFlash;
    }

    private void OnDisable()
    {
        GameEvents.EnemyFlashed -= AddSubject;
        GameEvents.FlashResolved -= HandleFlash;
    }

    private void OnDestroy() => ClearAlbum();

    // Kadraj: flaşın yakaladığı düşmanların ortası
    private void AddSubject(EnemyBase enemy) { subjectSum += (Vector2)enemy.transform.position; subjectCount++; }

    private void HandleFlash(int hits)
    {
        if (hits > 0 && subjectCount > 0) StartCoroutine(Capture(subjectSum / subjectCount + Vector2.up * 0.5f));
        subjectSum = Vector2.zero;
        subjectCount = 0;
    }

    private IEnumerator Capture(Vector2 center)
    {
        yield return new WaitForSecondsRealtime(exposureDelay);
        photoCamera.transform.position = new Vector3(center.x, center.y, -10f);
        var photo = new RenderTexture(Size, Size, 16) { name = "Photo" };
        photoCamera.targetTexture = photo;
        photoCamera.enabled = true;
        yield return null; // kamera bu karenin sonunda bir kez çizdi
        photoCamera.enabled = false;
        photoCamera.targetTexture = null;

        if (Album.Count >= MaxPhotos) { Release(Album[0]); Album.RemoveAt(0); }
        Album.Add(photo);
        OnPhotoTaken?.Invoke(photo);
    }

    private static void ClearAlbum()
    {
        foreach (RenderTexture t in Album) Release(t);
        Album.Clear();
    }

    private static void Release(RenderTexture t)
    {
        if (t == null) return;
        t.Release();
        Destroy(t);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { OnPhotoTaken = null; Album.Clear(); }
}
