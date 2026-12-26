using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Malzemeler, parçacık efektleri ve 2D ışıklar. Prefab kurucuları buradan alır.
public static class EffectBuilder
{
    public static Material Lit, Unlit, SpriteGlow, SpriteSolid, ConeAlpha, ConeGlow, FogMaterial, LitSmoke;
    private static Material dot, spark, star, ring, dust;
    public static ParticleSystem Hit, Flashed, Collect, DoorOpen, Impact, Unlock, Step;
    public static SpriteRenderer NoiseRing;

    private static readonly Color Gold = Kit.Hex("FFD36B"), Teal = Kit.Hex("6BFFE0"), White = Color.white;

    // ---------------------------------------------------------------- Malzemeler
    public static void CreateMaterials()
    {
        Lit = Material("M_Lit", "Universal Render Pipeline/2D/Sprite-Lit-Default");
        Unlit = Material("M_Unlit", "Universal Render Pipeline/2D/Sprite-Unlit-Default");
        LitSmoke = Material("M_LitSmoke", "Universal Render Pipeline/2D/Sprite-Lit-Default");
        LitSmoke.mainTexture = Texture("FX/Smoke");

        SpriteGlow = Material("M_SpriteGlow", "Shutter/Sprite FX");
        SpriteGlow.SetFloat("_DstBlend", 1f);
        SpriteGlow.SetFloat("_Boost", 1.35f);
        SpriteSolid = Material("M_SpriteSolid", "Shutter/Sprite FX");
        SpriteSolid.SetFloat("_DstBlend", 10f); // OneMinusSrcAlpha
        SpriteSolid.SetFloat("_Solid", 1f);

        ConeAlpha = MeshFx("M_ConeAlpha", null, 10f, 1f);
        ConeGlow = MeshFx("M_ConeGlow", null, 1f, 1.2f);
        FogMaterial = MeshFx("M_Fog", "FX/Fog", 10f, 1f);
        dot = MeshFx("M_FxDot", "FX/Dot", 1f, 1.6f);
        spark = MeshFx("M_FxSpark", "FX/Spark", 1f, 1.8f);
        star = MeshFx("M_FxStar", "FX/Star", 1f, 1.5f);
        ring = MeshFx("M_FxRing", "FX/Ring", 1f, 1.2f);
        dust = MeshFx("M_FxDust", "FX/Dust", 1f, 1f);
    }

    private static Material Material(string name, string shaderName)
    {
        Shader shader = Shader.Find(shaderName);
        if (shader == null) throw new System.InvalidOperationException("Shader bulunamadı: " + shaderName);
        string path = $"{Kit.Root}/Materials/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Kit.EnsureFolder(Kit.Root + "/Materials");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material MeshFx(string name, string texture, float dstBlend, float boost)
    {
        Material m = Material(name, "Shutter/Mesh FX");
        m.mainTexture = texture != null ? Texture(texture) : null;
        m.SetFloat("_DstBlend", dstBlend);
        m.SetFloat("_Boost", boost);
        return m;
    }

    private static Texture2D Texture(string path) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{Kit.Root}/Art/{path}.png");

    // ---------------------------------------------------------------- Işıklar
    // cone < 360 ise ışık, objenin yerel +Y yönüne bakan bir huzmedir.
    public static Light2D Point(string name, Transform parent, Vector3 position, Color color, float intensity, float radius,
        bool shadows = false, bool darkOnly = true, float flicker = 0f, float cone = 360f, float inner = 0f, float falloff = 0.55f)
    {
        var light = Kit.New(name, parent, position).AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightInnerRadius = inner;
        light.pointLightOuterRadius = radius;
        light.pointLightOuterAngle = cone;
        light.pointLightInnerAngle = cone >= 360f ? 360f : cone * 0.55f;
        light.falloffIntensity = falloff;
        light.shadowsEnabled = shadows;
        light.shadowIntensity = 0.9f;
        light.Set("m_ShadowSoftness", 0.25f).Set("m_NormalMapQuality", (int)Light2D.NormalMapQuality.Accurate).Set("m_NormalMapDistance", 1.6f);
        if (darkOnly || flicker > 0f)
            light.gameObject.AddComponent<LightFlicker>().Set("darkModeOnly", darkOnly).Set("amount", flicker);
        return light;
    }

    // ---------------------------------------------------------------- Parçacıklar
    private class Burst
    {
        public Material Material;
        public Color From = White, To = White;
        public int Count = 12;
        public Vector2 Life = new Vector2(0.3f, 0.6f), Speed = new Vector2(1f, 3f), Size = new Vector2(0.08f, 0.18f);
        public float Gravity, Radius = 0.1f, Drag = 2f, GrowTo = 0f, Stretch;
        public int Order = 25;
        public bool Upward;
        public float Fade = 1f; // başlangıç saydamlığı
    }

    public static void CreateBursts()
    {
        Hit = Effect("FX_Hit",
            new Burst { Material = spark, From = Kit.Hex("FFE0A0"), To = Kit.Hex("FF4A2A"), Count = 20, Speed = new Vector2(3f, 7f), Size = new Vector2(0.06f, 0.12f), Stretch = 3f, Life = new Vector2(0.2f, 0.42f) },
            new Burst { Material = ring, From = Kit.Hex("FF6A3A"), To = Kit.Hex("FF6A3A"), Count = 1, Speed = Vector2.zero, Size = new Vector2(0.5f, 0.5f), GrowTo = 4f, Life = new Vector2(0.28f, 0.28f), Radius = 0f, Fade = 0.7f });
        Flashed = Effect("FX_Flashed",
            new Burst { Material = star, From = White, To = Gold, Count = 1, Speed = Vector2.zero, Size = new Vector2(1.6f, 1.6f), GrowTo = 1.6f, Life = new Vector2(0.25f, 0.25f), Radius = 0f },
            new Burst { Material = spark, From = White, To = Gold, Count = 18, Speed = new Vector2(2.5f, 6f), Size = new Vector2(0.05f, 0.1f), Stretch = 3.5f, Life = new Vector2(0.25f, 0.5f) });
        Collect = Effect("FX_Collect",
            new Burst { Material = dot, From = White, To = Gold, Count = 22, Speed = new Vector2(0.6f, 2.6f), Size = new Vector2(0.06f, 0.16f), Life = new Vector2(0.5f, 1f), Radius = 0.25f, Upward = true },
            new Burst { Material = star, From = Gold, To = Gold, Count = 1, Speed = Vector2.zero, Size = new Vector2(1.8f, 1.8f), GrowTo = 1.4f, Life = new Vector2(0.35f, 0.35f), Radius = 0f },
            new Burst { Material = ring, From = Gold, To = Gold, Count = 1, Speed = Vector2.zero, Size = new Vector2(0.5f, 0.5f), GrowTo = 3.4f, Life = new Vector2(0.4f, 0.4f), Radius = 0f, Fade = 0.6f });
        DoorOpen = Effect("FX_DoorOpen",
            new Burst { Material = LitSmoke, From = Kit.Hex("C9AE86"), To = Kit.Hex("8A7758"), Count = 16, Speed = new Vector2(0.4f, 1.8f), Size = new Vector2(0.7f, 1.3f), GrowTo = 1.8f, Life = new Vector2(0.7f, 1.3f), Radius = 0.5f, Fade = 0.6f },
            new Burst { Material = dot, From = Teal, To = White, Count = 26, Speed = new Vector2(0.8f, 3.2f), Size = new Vector2(0.06f, 0.14f), Life = new Vector2(0.5f, 1.1f), Radius = 0.45f, Upward = true });
        Impact = Effect("FX_Impact",
            new Burst { Material = spark, From = White, To = Teal, Count = 12, Speed = new Vector2(2f, 5f), Size = new Vector2(0.05f, 0.09f), Stretch = 3f, Life = new Vector2(0.18f, 0.35f) },
            new Burst { Material = ring, From = Teal, To = Teal, Count = 1, Speed = Vector2.zero, Size = new Vector2(0.3f, 0.3f), GrowTo = 3.5f, Life = new Vector2(0.24f, 0.24f), Radius = 0f, Fade = 0.7f });
        Unlock = Effect("FX_Unlock",
            new Burst { Material = ring, From = Teal, To = Gold, Count = 2, Speed = Vector2.zero, Size = new Vector2(1f, 1.4f), GrowTo = 6f, Life = new Vector2(0.7f, 1f), Radius = 0f, Fade = 0.8f },
            new Burst { Material = dot, From = Teal, To = Gold, Count = 60, Speed = new Vector2(1.5f, 5f), Size = new Vector2(0.07f, 0.18f), Life = new Vector2(0.7f, 1.5f), Radius = 0.6f, Upward = true });
        Step = Effect("FX_Step",
            new Burst { Material = LitSmoke, From = Kit.Hex("CDB48C"), To = Kit.Hex("A08B68"), Count = 3, Speed = new Vector2(0.1f, 0.5f), Size = new Vector2(0.16f, 0.3f), GrowTo = 1.9f, Life = new Vector2(0.35f, 0.6f), Radius = 0.08f, Fade = 0.4f, Order = -11 });

        SpriteRenderer r = Kit.Sprite("FX_NoiseRing", null, ArtImporter.One("FX/Ring"), SpriteGlow, -8, color: Kit.Hex("9FE8FF"));
        NoiseRing = Kit.SavePrefab(r.gameObject, "FX").GetComponent<SpriteRenderer>();
    }

    private static ParticleSystem Effect(string name, params Burst[] layers)
    {
        GameObject root = Kit.New(name);
        for (int i = 0; i < layers.Length; i++)
        {
            GameObject go = i == 0 ? root : Kit.New("Layer" + i, root.transform);
            ConfigureBurst(go.AddComponent<ParticleSystem>(), layers[i], i == 0);
        }
        root.AddComponent<PooledEffect>();
        return Kit.SavePrefab(root, "FX").GetComponent<ParticleSystem>();
    }

    private static void ConfigureBurst(ParticleSystem ps, Burst b, bool isRoot)
    {
        ParticleSystem.MainModule main = ps.main;
        main.duration = 1f;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = Range(b.Life);
        main.startSpeed = Range(b.Speed);
        main.startSize = Range(b.Size);
        main.startColor = new ParticleSystem.MinMaxGradient(b.From, b.To);
        main.startRotation = b.Stretch > 0f || b.Speed == Vector2.zero ? 0f : new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = b.Gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = isRoot ? ParticleSystemStopAction.Callback : ParticleSystemStopAction.None;
        main.maxParticles = Mathf.Max(8, b.Count * 2);

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)b.Count) });

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.enabled = b.Speed != Vector2.zero || b.Radius > 0f;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = Mathf.Max(0.01f, b.Radius);

        ParticleSystem.LimitVelocityOverLifetimeModule limit = ps.limitVelocityOverLifetime;
        limit.enabled = true;
        limit.limit = 100f;
        limit.drag = b.Drag;

        if (b.Upward)
        {
            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = velocity.z = 0f;
            velocity.y = 1.1f;
        }

        ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = b.GrowTo > 0f
            ? new ParticleSystem.MinMaxCurve(b.GrowTo, new AnimationCurve(new Keyframe(0f, 1f / b.GrowTo, 0f, 2.5f), new Keyframe(1f, 1f)))
            : new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 0f));
        FadeOut(ps, b.Fade, 0f);
        Renderer(ps, b.Material, b.Order, b.Stretch);
    }

    private static void FadeOut(ParticleSystem ps, float peak, float fadeIn)
    {
        ParticleSystem.ColorOverLifetimeModule color = ps.colorOverLifetime;
        color.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(White, 0f), new GradientColorKey(White, 1f) }, fadeIn > 0f
            ? new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(peak, fadeIn), new GradientAlphaKey(peak, 0.65f), new GradientAlphaKey(0f, 1f) }
            : new[] { new GradientAlphaKey(peak, 0f), new GradientAlphaKey(peak, 0.35f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;
    }

    private static void Renderer(ParticleSystem ps, Material material, int order, float stretch = 0f)
    {
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = material;
        r.sortingOrder = order;
        if (stretch <= 0f) return;
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.lengthScale = stretch;
        r.velocityScale = 0f;
    }

    private static ParticleSystem.MinMaxCurve Range(Vector2 v) => new ParticleSystem.MinMaxCurve(v.x, v.y);

    // Sürekli efektler (kıvılcım, geçit, havadaki toz)
    public static ParticleSystem Loop(string name, Transform parent, Vector3 position, Vector3 boxSize, Color color, float rate, Vector2 life,
        Vector2 size, Vector2 rise, float sway, int order, float alpha = 1f, bool useDust = false)
    {
        var ps = Kit.New(name, parent, position).AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = Range(life);
        main.startSpeed = 0f;
        main.startSize = Range(size);
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = Mathf.CeilToInt(rate * life.y * 1.5f) + 10;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = rate;
        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = boxSize;

        ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(-sway, sway);
        velocity.y = Range(rise);
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        ParticleSystem.NoiseModule noise = ps.noise;
        noise.enabled = sway > 0f;
        noise.strength = sway * 1.4f;
        noise.frequency = 0.6f;

        FadeOut(ps, alpha, 0.25f);
        Renderer(ps, useDust ? dust : dot, order);
        return ps;
    }
}
