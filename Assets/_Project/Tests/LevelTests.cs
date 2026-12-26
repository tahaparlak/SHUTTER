using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// Bölüm haritaları, rastgele üretici ve otomatik karo
public class LevelTests
{
    [TestCase("Level01_Layout")]
    [TestCase("Level02_Layout")]
    [TestCase("Level03_Layout")]
    public void ElYapimiBolumler_Gecerlidir(string file)
    {
        var asset = AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/_Project/Levels/{file}.txt");
        CollectionAssert.IsEmpty(LevelValidator.Validate(LevelBuilder.Parse(asset)));
    }

    [Test]
    public void Dogrulayici_UlasilamayanEmanetiBulur()
    {
        string[] map = { "#######", "#P.E#R#", "#######" };
        List<string> errors = LevelValidator.Validate(map);
        Assert.AreEqual(1, errors.Count);
        StringAssert.Contains("Emanete ulaşılamıyor", errors[0]);
    }

    [Test]
    public void Dogrulayici_SutunGovdesindenGecmez()
    {
        // Sütunun üstündeki hücre boş görünür ama gövde oradadır: tek geçit kapanmış sayılır.
        string[] map = { "######", "#P.RE#", "##I###", "######" };
        Assert.IsTrue(LevelValidator.Validate(map).Any(e => e.StartsWith("Çıkışa ulaşılamıyor")));
    }

    [TestCase("Column")]
    [TestCase("Sarcophagus")]
    [TestCase("AnubisShrine")]
    public void YuksekDekor_GovdesiKatidir(string prefab)
    {
        var go = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/Decor/{prefab}.prefab");
        var box = go.GetComponent<BoxCollider2D>();
        Assert.IsFalse(box.isTrigger);
        Assert.AreEqual(LayerMask.NameToLayer("Wall"), go.layer);
        // Üstteki hücre dolu, onun üstündeki hücre boş kalmalı (harita kuralı: LevelSymbols.Tall)
        float top = box.offset.y + box.size.y * 0.5f;
        Assert.That(top, Is.InRange(1f, 1.6f));
        // Görselin çarpışmasız kalan üst kısmı küçük olmalı
        var sprite = go.GetComponentInChildren<SpriteRenderer>();
        float visualTop = sprite.transform.localPosition.y + sprite.sprite.bounds.max.y * sprite.transform.localScale.y;
        Assert.Less(visualTop - top, 0.5f);
    }

    [Test]
    public void Oyuncu_DuvarGovdesiTekKarelikKoridoraSigar()
    {
        var go = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Characters/Player.prefab");
        var body = go.GetComponentInChildren<CapsuleCollider2D>();
        Assert.Less(body.size.x, 1f);
        Assert.Less(body.size.y, 1f);
        Assert.AreEqual(1 << LayerMask.NameToLayer("Wall"), body.includeLayers.value);
        Assert.AreEqual(~(1 << LayerMask.NameToLayer("Wall")), body.excludeLayers.value);
    }

    // (üst boşluk, alt boşluk) -> görselin aşağı kayması; baş 1, ayak 0,5
    [TestCase(5f, 5f, 0f)]        // açık alan: kaymaz
    [TestCase(0.7f, 5f, 0.3f)]    // üst duvara yaslı: aşağı
    [TestCase(5f, 0.3f, -0.2f)]   // alt duvara yaslı: yukarı
    [TestCase(0.7f, 0.3f, 0.05f)] // dar koridor: ortala
    public void Gorsel_DuvardanUzakDurur(float up, float down, float expected) =>
        Assert.AreEqual(expected, KeepOffWall.ShiftDown(up, down, 1f, 0.5f), 0.001f);

    [Test]
    public void Dogrulayici_AcikSiniriBulur()
    {
        Assert.IsTrue(LevelValidator.Validate(new[] { "#####", "#PRE.", "#####" }).Any(e => e.StartsWith("Sınır açık")));
    }

    [Test]
    public void Uretici_AyniTohumAyniHarita()
    {
        CollectionAssert.AreEqual(LevelGenerator.Generate(1234, 3), LevelGenerator.Generate(1234, 3));
        CollectionAssert.AreNotEqual(LevelGenerator.Generate(1234, 3), LevelGenerator.Generate(1235, 3));
    }

    [Test]
    public void Uretici_YuzlerceTohumdaOynanabilirHaritaVerir()
    {
        for (int seed = 1; seed <= 300; seed++)
        {
            int depth = 1 + seed % 12;
            string[] rows = LevelGenerator.Generate(seed * 104729, depth);
            CollectionAssert.IsEmpty(LevelValidator.Validate(rows), $"tohum {seed * 104729}, derinlik {depth}");
            string all = string.Concat(rows);
            Assert.GreaterOrEqual(all.Count(c => c == LevelSymbols.Relic), 3, $"emanet az: tohum {seed}");
            Assert.GreaterOrEqual(all.Count(c => "GgWwS".IndexOf(c) >= 0), 3, $"düşman az: tohum {seed}");
        }
    }

    [Test]
    public void Uretici_DusmanOyuncununDibindeBaslamaz()
    {
        for (int seed = 1; seed <= 200; seed++)
        {
            string[] rows = LevelGenerator.Generate(seed * 7577, 1 + seed % 10);
            Vector2 player = Positions(rows, "P").First();
            foreach (Vector2 enemy in Positions(rows, "GgWwS")) Assert.Greater(Vector2.Distance(player, enemy), 4f, $"tohum {seed}");
        }
    }

    [Test]
    public void OtomatikKaro_47FarkliGorseleIner()
    {
        var seen = new HashSet<int>();
        for (int mask = 0; mask < 256; mask++)
        {
            int m = mask;
            seen.Add(AutoTile.IndexFor((dx, dy) => (m & Bit(dx, dy)) != 0));
        }
        Assert.AreEqual(AutoTile.Count, seen.Count);
        Assert.AreEqual(0, AutoTile.IndexFor((dx, dy) => false));
        Assert.AreEqual(AutoTile.Count - 1, AutoTile.IndexFor((dx, dy) => true));
    }

    private static int Bit(int dx, int dy) =>
        (dx, dy) switch { (0, 1) => 1, (1, 1) => 2, (1, 0) => 4, (1, -1) => 8, (0, -1) => 16, (-1, -1) => 32, (-1, 0) => 64, _ => 128 };

    private static IEnumerable<Vector2> Positions(string[] rows, string symbols)
    {
        for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++)
            if (symbols.IndexOf(rows[y][x]) >= 0) yield return new Vector2(x, y);
    }
}
