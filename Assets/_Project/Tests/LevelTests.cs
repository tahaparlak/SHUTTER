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
