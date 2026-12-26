using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Durum makinesi ve duyu kuralları
public class AiRulesTests
{
    private class LogState : IState
    {
        private readonly List<string> log;
        public string Name { get; }
        public LogState(string name, List<string> log) { Name = name; this.log = log; }
        public void Enter() => log.Add(Name + ".Enter");
        public void Tick() => log.Add(Name + ".Tick");
        public void Exit() => log.Add(Name + ".Exit");
    }

    [Test]
    public void DurumMakinesi_OnceCikarSonraGirer()
    {
        var log = new List<string>();
        var machine = new StateMachine();
        IState a = new LogState("A", log), b = new LogState("B", log);
        machine.ChangeState(a);
        machine.Tick();
        machine.ChangeState(b);
        CollectionAssert.AreEqual(new[] { "A.Enter", "A.Tick", "A.Exit", "B.Enter" }, log);
        Assert.AreSame(b, machine.CurrentState);
        Assert.AreSame(a, machine.PreviousState);
    }

    [Test]
    public void DurumMakinesi_BosDurumuYokSayar()
    {
        var machine = new StateMachine();
        machine.Tick(); // durum yokken hata vermez
        machine.ChangeState(new LogState("A", new List<string>()));
        machine.ChangeState(null);
        Assert.AreEqual("A", machine.CurrentState.Name);
    }

    [Test]
    public void FarkEtme_YakindaVeAydinliktaDahaHizli()
    {
        float near = EnemySenses.DetectionRate(0.1f, 1f, 1f, 1f), far = EnemySenses.DetectionRate(1f, 1f, 1f, 1f);
        float dark = EnemySenses.DetectionRate(0.1f, 0f, 1f, 1f);
        Assert.Greater(near, far);
        Assert.Greater(near, dark * 3f);
        Assert.Greater(dark, 0f); // karanlık görünmezlik değildir
        Assert.AreEqual(near * 1.5f, EnemySenses.DetectionRate(0.1f, 1f, 1f, 1.5f), 0.001f); // zorluk çarpanı
    }

    [Test]
    public void Ses_DuvarArkasindanDahaAzDuyulur()
    {
        Assert.IsTrue(NoiseSystem.IsAudible(5f, 6f, 1f, false));
        Assert.IsFalse(NoiseSystem.IsAudible(5f, 6f, 1f, true));
        Assert.IsTrue(NoiseSystem.IsAudible(3f, 6f, 1f, true));
        Assert.IsFalse(NoiseSystem.IsAudible(5f, 6f, 0.5f, false)); // işitmesi zayıf düşman
    }

    [Test]
    public void Bakis_AciVeMesafeIcindeyseTutar()
    {
        Assert.IsTrue(HorusSentinel.IsInGaze(Vector2.right, new Vector2(4f, 1f), 40f, 8f));
        Assert.IsFalse(HorusSentinel.IsInGaze(Vector2.right, new Vector2(-4f, 0f), 40f, 8f)); // arkanda
        Assert.IsFalse(HorusSentinel.IsInGaze(Vector2.right, new Vector2(9f, 0f), 40f, 8f));  // çok uzakta
    }

    [Test]
    public void Isik_MerkezdenKenaraAzalir()
    {
        Assert.AreEqual(1f, LightExposure.Contribution(0f, 5f, 1f), 0.001f);
        Assert.AreEqual(0f, LightExposure.Contribution(5f, 5f, 1f), 0.001f);
        Assert.AreEqual(0f, LightExposure.Contribution(9f, 5f, 1f), 0.001f);
        Assert.Greater(LightExposure.Contribution(1f, 5f, 1f), LightExposure.Contribution(3f, 5f, 1f));
    }
    // Oyuncu flaşı hep baktığı yöne patlatır, yani heykel o an zaten "Donuk" olur.
    [Test]
    public void Horus_BakilirkenFlaslaninca_DonukKalmaSuresiSilinmez()
    {
        const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        var go = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Characters/HorusSentinel.prefab"));
        try
        {
            var horus = go.GetComponent<HorusSentinel>();
            foreach (MonoBehaviour part in new MonoBehaviour[] { go.GetComponentInChildren<CharacterVisual>(), go.GetComponent<EnemyPathFollower>(), go.GetComponent<EnemySenses>(), horus })
                part.GetType().GetMethod("Awake", hidden)?.Invoke(part, null);
            horus.Machine.ChangeState(horus.FrozenState);
            typeof(HorusSentinel).GetMethod("ReactToFlash", hidden).Invoke(horus, new object[] { Vector2.zero });

            Assert.AreSame(horus.FrozenState, horus.Machine.CurrentState);
            Assert.Greater((float)typeof(SentinelFrozenState).GetField("holdTimer", hidden).GetValue(horus.FrozenState), 1f);
        }
        finally { Object.DestroyImmediate(go); }
    }
}
