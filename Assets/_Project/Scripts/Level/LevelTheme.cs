using System;
using UnityEngine;
using UnityEngine.Tilemaps;

// Bölümün görünüşü ve hangi harfin hangi prefab olduğu. Yeni tema = yeni asset; LevelBuilder değişmez.
[CreateAssetMenu(fileName = "LevelTheme", menuName = "SHUTTER/Level Theme")]
public class LevelTheme : ScriptableObject
{
    [Serializable]
    public struct Marker
    {
        public string symbol; // tek karakter, örn. "G"
        public GameObject prefab;
    }

    [Header("Karolar")]
    public TileBase[] floor;      // 8x8 dikişsiz desen
    public TileBase[] floorShade; // 47 maske: duvar diplerindeki gölge
    public TileBase[] wallTop;    // 4x4 dikişsiz desen
    public TileBase[] wallTrim;   // 47 maske: duvar üstünün altın kenarı
    public TileBase[] wallFaceA;  // önünde zemin olan duvarların hiyeroglifli yüzü
    public TileBase[] wallFaceB;
    public TileBase collision;    // görünmez, yalnızca çarpışma

    [Header("Prefab'lar")]
    public Marker[] markers;
    public GameObject banner;     // duvar yüzlerine serpiştirilen bayrak
    public GameObject shadowBlock; // 1x1 gölge düşürücü

    public GameObject PrefabFor(char symbol)
    {
        foreach (Marker m in markers)
            if (!string.IsNullOrEmpty(m.symbol) && m.symbol[0] == symbol) return m.prefab;
        return null;
    }
}
