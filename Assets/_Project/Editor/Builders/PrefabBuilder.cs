using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Oyuncu, düşmanlar, toplanabilirler, tuzaklar ve dekorların prefab'larını kurar.
// Derinlik kuralı: ayakta duran her şey 10. sıradadır ve ayak hizasına (Y) göre sıralanır.
public static class PrefabBuilder
{
    private const int GroundOrder = -16, ShadowOrder = -12, ObjectOrder = 10;
    private const float FootY = -0.25f; // karakterin ayakları, çarpışma merkezinin bu kadar altında
    public const float PlayerScale = 0.85f; // 1 birimlik koridorda baş duvara taşmasın

    private static readonly Color Fire = Kit.Hex("FF9A3D"), Gold = Kit.Hex("FFD36B"), Teal = Kit.Hex("5BFFE0"), Moon = Kit.Hex("9CC4FF");
    private static PhysicsMaterial2D slippery;

    public static GameObject Player;
    public static LevelTheme.Marker[] Markers;
    public static GameObject Banner, ShadowBlock;

    public static void BuildAll()
    {
        slippery = PhysicsMaterial();
        Player = BuildPlayer();

        Projectile bolt = BuildProjectile();
        var markers = new List<LevelTheme.Marker>();
        void Mark(char symbol, GameObject prefab) => markers.Add(new LevelTheme.Marker { symbol = symbol.ToString(), prefab = prefab });

        Mark('G', BuildGuard("ShadowGuard", "Guard", false));
        Mark('g', BuildGuard("ShadowGuard_Elite", "GuardElite", true));
        Mark('W', BuildWisp("PhantomWisp", "Wisp", false, bolt));
        Mark('w', BuildWisp("PhantomWisp_Elite", "WispElite", true, bolt));
        Mark('S', BuildSentinel());
        Mark('R', BuildRelic());
        Mark('B', BuildPickup<OilPickup>("OilLamp", "Props/OilLamp", 0.62f, Fire, EffectBuilder.Collect));
        Mark('H', BuildPickup<HealthPickup>("Elixir", "Props/Elixir", 0.62f, Kit.Hex("FF5A6E"), EffectBuilder.Collect));
        Mark('C', BuildPickup<CoinPickup>("CoinPouch", "Props/CoinPouch", 0.72f, Gold, EffectBuilder.Collect));
        Mark('D', BuildDoor());
        Mark('T', BuildTrap());
        Mark('E', BuildExit());
        Mark('I', Decor("Column", "Props/Column", new Vector2(0.95f, 1.9f), true, scale: 0.85f));
        Mark('K', Decor("Sarcophagus", "Props/Sarcophagus", new Vector2(0.95f, 1.9f), true));
        Mark('A', Decor("AnubisShrine", "Props/AnubisShrine", new Vector2(1.8f, 1.6f), true, offsetX: 0.5f));
        Mark('V', BuildDisplayCase());
        Mark('F', BuildBrazier());
        Mark('J', Decor("CanopicJars", "Props/CanopicJars", new Vector2(0.95f, 0.5f), false, scale: 0.8f));
        Mark('v', Decor("Vase", "Props/Vase", new Vector2(0.7f, 0.5f), false, scale: 0.85f));
        Mark('o', Decor("RopeStand", "Props/RopeStand", new Vector2(1.7f, 0.35f), false, offsetX: 0.5f));
        Mark('X', Decor("Rubble", "Props/Rubble", new Vector2(0.95f, 0.55f), false, scale: 0.85f));
        Mark('1', Floor("MedallionSun", "Props/MedallionSun"));
        Mark('2', Floor("MedallionScarab", "Props/MedallionScarab"));
        Mark('M', BuildMoonlight());
        Markers = markers.ToArray();

        Banner = BuildBanner();
        ShadowBlock = BuildShadowBlock();
    }

    private static PhysicsMaterial2D PhysicsMaterial()
    {
        string path = Kit.Root + "/Materials/Slippery.physicsMaterial2D";
        var m = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (m == null) AssetDatabase.CreateAsset(m = new PhysicsMaterial2D(), path);
        m.friction = 0f; // duvara sürtünürken takılma olmasın
        m.bounciness = 0f;
        return m;
    }

    // ================================================================ Karakterler
    private static GameObject CharacterRoot(string name, int layer, float mass, float radius)
    {
        GameObject go = Kit.New(name, null, default, layer);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.mass = mass;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep; // uyuyan gövde OnTriggerStay almaz: dikende kıpırdamadan duran hasar görmezdi
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sharedMaterial = slippery;
        go.AddComponent<CircleCollider2D>().radius = radius;
        Shadow(go.transform, new Vector3(0f, FootY + 0.02f, 0f), 0.62f);
        return go;
    }

    private static void Shadow(Transform parent, Vector3 position, float scale) =>
        Kit.Sprite("Shadow", parent, ArtImporter.One("FX/Shadow"), EffectBuilder.Unlit, ShadowOrder, position, scale);

    // Gövde + ona bağlı parçalar tek bir derinlik değeriyle çizilsin diye SortingGroup altında toplanır.
    private static Transform Group(Transform root, float footY)
    {
        GameObject go = Kit.New("Visual", root, new Vector3(0f, footY, 0f), root.gameObject.layer);
        go.AddComponent<SortingGroup>().sortingOrder = ObjectOrder;
        return go.transform;
    }

    // Baş ve gövde duvarın üstüne çizilmesin (yalnızca görüntü)
    public static void KeepOffWalls(GameObject go, float headHeight, params Transform[] parts) =>
        go.AddComponent<KeepOffWall>().Set("parts", parts).Set("headHeight", headHeight).Set("wallMask", Kit.Mask(Kit.LayerWall));

    // Oyuncunun duvarlara çarpan gövdesi: ayaktan omuza kadar sarar. Tek karelik koridora (1 birim) sığacak boydadır.
    // Yalnızca Wall katmanıyla çarpışır; hasar ve toplama hâlâ ayaktaki küçük daireyi kullanır.
    public static void WallBody(Transform player)
    {
        var body = Kit.New("WallBody", player).AddComponent<CapsuleCollider2D>();
        body.size = new Vector2(0.8f, 0.94f);
        body.offset = new Vector2(0f, 0.2f);
        body.includeLayers = Kit.Mask(Kit.LayerWall);
        body.excludeLayers = ~Kit.Mask(Kit.LayerWall);
    }

    private static CharacterVisual Body(Transform group, string sheet, AnimatorController controller, float referenceSpeed, float clipWindup)
    {
        SpriteRenderer r = Kit.Sprite("Body", group, ArtImporter.All("Characters/" + sheet)[0], EffectBuilder.Lit, 0);
        r.sprite = ArtImporter.Frames("Characters/" + sheet, "Idle_down")[0];
        r.gameObject.AddComponent<Animator>().runtimeAnimatorController = controller;
        return r.gameObject.AddComponent<CharacterVisual>().Set("referenceSpeed", referenceSpeed).Set("attackClipWindup", clipWindup);
    }

    private static DamageFlash Flash(GameObject root, params SpriteRenderer[] renderers) =>
        root.AddComponent<DamageFlash>().Set("renderers", renderers).Set("solidMaterial", EffectBuilder.SpriteSolid);

    private static GameObject BuildPlayer()
    {
        GameObject go = CharacterRoot("Player", Kit.LayerPlayer, 1f, 0.28f);
        go.tag = "Player";
        Transform group = Group(go.transform, FootY);
        group.localScale = Vector3.one * PlayerScale;
        WallBody(go.transform);
        CharacterVisual visual = Body(group, "Player", AnimationBuilder.Player(), 4.8f, 0.3f);
        var body = visual.GetComponent<SpriteRenderer>();
        SpriteRenderer camera = Kit.Sprite("Camera", group, ArtImporter.One("Props/Camera"), EffectBuilder.Lit, 1, new Vector3(0.3f, 0.74f, 0f), 0.52f);
        visual.Set("hideOnDeath", new[] { camera.gameObject });

        var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(Kit.Root + "/Input/ShutterControls.inputactions");
        PlayerInputReader input = go.AddComponent<PlayerInputReader>().Set("actions", actions);
        PlayerMovement movement = go.AddComponent<PlayerMovement>().Set("input", input);

        // Nişan pivotu: ışıklar ve flaş huzmesi bunun +X yönüne bakar
        Transform pivot = Kit.New("AimPivot", go.transform, new Vector3(0f, 0.15f, 0f)).transform;
        PlayerAim aim = go.AddComponent<PlayerAim>().Set("input", input).Set("aimPivot", pivot).Set("cameraSprite", camera);

        var lens = Kit.New("FlashCone", pivot, new Vector3(0.5f, 0f, 0f));
        lens.AddComponent<MeshFilter>();
        lens.AddComponent<MeshRenderer>().sharedMaterial = EffectBuilder.ConeGlow;
        SpriteRenderer star = Kit.Sprite("Star", lens.transform, ArtImporter.One("FX/Star"), EffectBuilder.SpriteGlow, 21);
        FlashVisual flashVisual = lens.AddComponent<FlashVisual>().Set("star", star).Set("wallMask", Kit.Mask(Kit.LayerWall));

        FlashCamera flash = go.AddComponent<FlashCamera>().Set("input", input).Set("aim", aim).Set("flashVisual", flashVisual)
            .Set("targetMask", Kit.Mask(Kit.LayerEnemy, Kit.LayerWall, Kit.LayerProjectile)).Set("obstacleMask", Kit.Mask(Kit.LayerWall));

        // Işıklar (Light2D huzmesi yerel +Y'ye baktığı için -90 derece döndürülür)
        Quaternion forward = Quaternion.Euler(0f, 0f, -90f);
        Light2D lanternLight = EffectBuilder.Point("LanternLight", go.transform, new Vector3(0f, 0.2f, 0f), Kit.Hex("FFC98A"), 1.35f, 5.4f, true, false, 0.07f);
        Light2D beam = EffectBuilder.Point("LanternBeam", pivot, Vector3.zero, Kit.Hex("FFDCA8"), 1.05f, 8f, true, false, 0f, 62f);
        beam.transform.localRotation = forward;
        Light2D eyes = EffectBuilder.Point("NightEyes", go.transform, Vector3.zero, Moon, 0.42f, 3.4f, true, false);
        go.AddComponent<Lantern>().Set("input", input).Set("lanternLight", lanternLight).Set("beamLight", beam).Set("eyeLight", eyes);
        lanternLight.gameObject.AddComponent<ExposureSource>().Set("radius", 2.5f).Set("strength", 0.42f).Set("linkedLight", lanternLight);

        Light2D flashLight = EffectBuilder.Point("FlashLight", pivot, new Vector3(0.3f, 0f, 0f), Kit.Hex("FFF6E2"), 0f, 9f, true, false, 0f, 78f);
        flashLight.transform.localRotation = forward;
        flashLight.gameObject.AddComponent<FlashLight>().Set("flashCamera", flash).Set("peakIntensity", 3.4f);
        Light2D flashFill = EffectBuilder.Point("FlashFill", go.transform, Vector3.zero, Kit.Hex("DDE8FF"), 0f, 6f, true, false);
        flashFill.gameObject.AddComponent<FlashLight>().Set("flashCamera", flash).Set("peakIntensity", 0.9f).Set("fadeTime", 0.6f);
        KeepOffWalls(go, 1f, group, go.transform.Find("Shadow"), pivot);

        go.AddComponent<PlayerHealth>().Set("damageFlash", Flash(go, body, camera)).Set("hitParticlesPrefab", EffectBuilder.Hit);
        PlayerInventory inventory = go.AddComponent<PlayerInventory>();
        go.AddComponent<PlayerVisibility>().Set("movement", movement).Set("flashCamera", flash).Set("wallMask", Kit.Mask(Kit.LayerWall));
        go.AddComponent<CoinThrower>().Set("input", input).Set("aim", aim).Set("inventory", inventory).Set("coinPrefab", BuildCoin())
            .Set("wallMask", Kit.Mask(Kit.LayerWall));
        go.AddComponent<FootstepDust>().Set("movement", movement).Set("dustPrefab", EffectBuilder.Step);

        var photo = Kit.New("PhotoCamera", go.transform).AddComponent<Camera>();
        photo.orthographic = true;
        photo.orthographicSize = 1.75f;
        photo.clearFlags = CameraClearFlags.SolidColor;
        photo.backgroundColor = Color.black;
        photo.depth = -5f;
        photo.enabled = false;
        go.AddComponent<PhotoCapture>().Set("photoCamera", photo);
        return Kit.SavePrefab(go, "Characters");
    }

    private static ThrownCoin BuildCoin()
    {
        GameObject go = Kit.New("ThrownCoin");
        Shadow(go.transform, Vector3.zero, 0.16f);
        Transform visual = Kit.New("Visual", go.transform).transform;
        SpriteRenderer coin = Kit.Sprite("Coin", visual, ArtImporter.One("Props/Coin"), EffectBuilder.Unlit, 11, default, 0.5f);
        go.AddComponent<ThrownCoin>().Set("visual", visual).Set("coinRenderer", coin);
        return Kit.SavePrefab(go, "Items").GetComponent<ThrownCoin>();
    }

    private static Projectile BuildProjectile()
    {
        GameObject go = Kit.New("EnergyBolt", null, default, Kit.LayerProjectile);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var trigger = go.AddComponent<CircleCollider2D>();
        trigger.radius = 0.14f;
        trigger.isTrigger = true;
        SpriteRenderer r = Kit.Sprite("Bolt", go.transform, ArtImporter.One("FX/Bolt"), EffectBuilder.SpriteGlow, 26, default, 0.85f);
        r.gameObject.AddComponent<SpriteLoop>().Set("frames", ArtImporter.All("FX/Bolt")).Set("framesPerSecond", 16f);
        EffectBuilder.Point("Light", go.transform, Vector3.zero, Teal, 1.1f, 2.2f);

        var trail = Kit.New("Trail", go.transform).AddComponent<TrailRenderer>();
        trail.sharedMaterial = EffectBuilder.ConeGlow;
        trail.time = 0.22f;
        trail.startWidth = 0.18f;
        trail.endWidth = 0f;
        trail.startColor = new Color(Teal.r, Teal.g, Teal.b, 0.5f);
        trail.endColor = new Color(Teal.r, Teal.g, Teal.b, 0f);
        trail.sortingOrder = 24;
        go.AddComponent<Projectile>().Set("wallMask", Kit.Mask(Kit.LayerWall)).Set("impactEffectPrefab", EffectBuilder.Impact).Set("trail", trail);
        return Kit.SavePrefab(go, "Items").GetComponent<Projectile>();
    }

    private static GameObject BuildGuard(string name, string sheet, bool elite)
    {
        GameObject go = CharacterRoot(name, Kit.LayerEnemy, 5f, 0.3f);
        EnemyParts(go, sheet, AnimationBuilder.Guard(sheet), 2.4f, elite ? Kit.Hex("FF5A3A") : Kit.Hex("FFB04A"), out CharacterVisual visual, out DamageFlash flash);
        Common(go.AddComponent<ShadowGuard>().Set("data", DataBuilder.Guard(elite)), visual, flash);
        return Kit.SavePrefab(go, "Characters");
    }

    private static GameObject BuildWisp(string name, string sheet, bool elite, Projectile bolt)
    {
        GameObject go = CharacterRoot(name, Kit.LayerEnemy, 3f, 0.28f);
        EnemyParts(go, sheet, AnimationBuilder.Wisp(sheet), 2.2f, elite ? Kit.Hex("C86BFF") : Teal, out CharacterVisual visual, out DamageFlash flash);
        Common(go.AddComponent<PhantomWisp>().Set("data", DataBuilder.Wisp(elite)).Set("projectilePrefab", bolt), visual, flash);
        return Kit.SavePrefab(go, "Characters");
    }

    private static GameObject BuildSentinel()
    {
        GameObject go = CharacterRoot("HorusSentinel", Kit.LayerEnemy, 60f, 0.34f);
        EnemyParts(go, "Sentinel", AnimationBuilder.Sentinel(), 4.4f, Kit.Hex("FF7A2A"), out CharacterVisual visual, out DamageFlash flash, cone: false);
        Common(go.AddComponent<HorusSentinel>().Set("data", DataBuilder.Sentinel()), visual, flash);
        return Kit.SavePrefab(go, "Characters");
    }

    private static void EnemyParts(GameObject go, string sheet, AnimatorController controller, float referenceSpeed, Color glow,
        out CharacterVisual visual, out DamageFlash flash, bool cone = true)
    {
        Transform group = Group(go.transform, FootY);
        visual = Body(group, sheet, controller, referenceSpeed, 0.29f);
        flash = Flash(go, visual.GetComponent<SpriteRenderer>());
        KeepOffWalls(go, 1.4f, group, go.transform.Find("Shadow"));
        go.AddComponent<EnemyPathFollower>().Set("obstacleMask", Kit.Mask(Kit.LayerWall, Kit.LayerLowProp));
        go.AddComponent<EnemySenses>().Set("obstacleMask", Kit.Mask(Kit.LayerWall));
        EffectBuilder.Point("EyeGlow", go.transform, new Vector3(0f, 0.75f, 0f), glow, 0.75f, 1.5f);
        if (!cone) return;
        GameObject c = Kit.New("VisionCone", go.transform);
        c.AddComponent<MeshFilter>();
        c.AddComponent<MeshRenderer>().sharedMaterial = EffectBuilder.ConeAlpha;
        c.AddComponent<VisionConeRenderer>();
    }

    private static void Common(EnemyBase enemy, CharacterVisual visual, DamageFlash flash)
    {
        enemy.Set("visual", visual).Set("damageFlash", flash).Set("flashedParticlesPrefab", EffectBuilder.Flashed);
        VisionConeRenderer cone = enemy.GetComponentInChildren<VisionConeRenderer>();
        if (cone != null) cone.Set("enemy", enemy);

        GameObject go = Kit.New("AlertIndicator", enemy.transform, new Vector3(0f, 1.62f, 0f));
        var icon = go.AddComponent<SpriteRenderer>();
        icon.sprite = ArtImporter.One("UI/AlertSuspect");
        icon.sharedMaterial = EffectBuilder.Unlit;
        icon.sortingOrder = 40;
        go.AddComponent<AlertIndicator>().Set("enemy", enemy).Set("icon", icon).Set("suspectSprite", ArtImporter.One("UI/AlertSuspect"))
            .Set("spottedSprite", ArtImporter.One("UI/AlertSpotted")).Set("stunnedSprite", ArtImporter.One("UI/AlertStun"));
    }

    // ================================================================ Toplanabilirler
    private static GameObject BuildRelic()
    {
        GameObject go = PickupRoot("Relic", 0.45f, out Transform visual, Gold, 1f, 3f, true);
        SpriteRenderer r = Kit.Sprite("Sprite", visual, ArtImporter.One("Props/RelicMask"), EffectBuilder.Lit, 0, default, 0.68f);
        r.gameObject.AddComponent<SpriteVariant>().Set("spriteRenderer", r).Set("variants", new[]
        {
            ArtImporter.One("Props/RelicMask"), ArtImporter.One("Props/RelicAnkh"), ArtImporter.One("Props/RelicScarab"), ArtImporter.One("Props/RelicEye")
        });
        EffectBuilder.Loop("Sparkles", go.transform, new Vector3(0f, 0.2f, 0f), new Vector3(0.8f, 0.5f, 0f), Gold, 7f, new Vector2(0.9f, 1.6f),
            new Vector2(0.04f, 0.1f), new Vector2(0.25f, 0.7f), 0.1f, 25);
        go.AddComponent<Relic>().Set("spriteRenderer", r).Set("visual", visual).Set("collectEffectPrefab", EffectBuilder.Collect);
        return Kit.SavePrefab(go, "Items");
    }

    private static GameObject BuildPickup<T>(string name, string sprite, float scale, Color glow, ParticleSystem effect) where T : Pickup
    {
        GameObject go = PickupRoot(name, 0.42f, out Transform visual, glow, 0.6f, 1.9f, false);
        Kit.Sprite("Sprite", visual, ArtImporter.One(sprite), EffectBuilder.Lit, 0, default, scale);
        go.AddComponent<T>().Set("visual", visual).Set("collectEffectPrefab", effect);
        return Kit.SavePrefab(go, "Items");
    }

    private static GameObject PickupRoot(string name, float radius, out Transform visual, Color glow, float light, float lightRadius, bool beam)
    {
        GameObject go = Kit.New(name, null, default, Kit.LayerInteractable);
        var trigger = go.AddComponent<CircleCollider2D>();
        trigger.radius = radius;
        trigger.isTrigger = true;
        Shadow(go.transform, new Vector3(0f, -0.28f, 0f), 0.42f);
        Transform group = Group(go.transform, -0.25f);
        visual = Kit.New("Bob", group, new Vector3(0f, 0.42f, 0f)).transform;
        Kit.Sprite("Glow", group, ArtImporter.One("FX/Glow"), EffectBuilder.SpriteGlow, -1, new Vector3(0f, 0.42f, 0f), beam ? 1f : 0.75f, new Color(glow.r, glow.g, glow.b, beam ? 0.42f : 0.28f));
        if (beam) // emanetler uzaktan seçilsin: üstünden inen ince ışık sütunu
        {
            SpriteRenderer b = Kit.Sprite("Beam", go.transform, ArtImporter.One("FX/Beam"), EffectBuilder.SpriteGlow, 24, new Vector3(0f, -0.3f, 0f), 1f, new Color(glow.r, glow.g, glow.b, 0.2f));
            b.transform.localScale = new Vector3(0.42f, 0.75f, 1f);
        }
        EffectBuilder.Point("Light", go.transform, new Vector3(0f, 0.2f, 0f), glow, light, lightRadius, false, true, 0.1f);
        return go;
    }

    // ================================================================ Etkileşimli objeler
    private static GameObject BuildDoor()
    {
        GameObject go = Kit.New("FlashDoor", null, default, Kit.LayerWall);
        var solid = go.AddComponent<BoxCollider2D>();
        solid.size = Vector2.one;
        ShadowCaster2D caster = Caster(go, Vector2.one);

        // Kapı kanadı aşağı gömülürken yerin altında kalan kısmı bu maske gizler.
        var mask = Kit.New("GroundMask", go.transform, new Vector3(0f, -0.5f, 0f)).AddComponent<SpriteMask>();
        mask.sprite = ArtImporter.One("Props/DoorFront");
        SpriteRenderer door = Kit.Sprite("Door", go.transform, ArtImporter.One("Props/DoorFront"), EffectBuilder.Lit, ObjectOrder, new Vector3(0f, -0.5f, 0f));
        door.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        SpriteRenderer eye = Kit.Sprite("Eye", door.transform, ArtImporter.One("Props/DoorEye"), EffectBuilder.SpriteGlow, ObjectOrder + 1, new Vector3(0f, 0.61f, 0f), 0.52f);
        eye.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
        Light2D light = EffectBuilder.Point("EyeLight", go.transform, new Vector3(0f, 0.1f, 0f), Kit.Hex("FF5030"), 0.8f, 2.2f);
        go.AddComponent<FlashDoor>().Set("solidCollider", solid).Set("doorRenderer", door).Set("frontSprite", ArtImporter.One("Props/DoorFront"))
            .Set("sideSprite", ArtImporter.One("Props/DoorSide")).Set("eye", eye).Set("eyeLight", light).Set("shadowCaster", caster)
            .Set("openEffectPrefab", EffectBuilder.DoorOpen);
        return Kit.SavePrefab(go, "Interactables");
    }

    private static GameObject BuildTrap()
    {
        GameObject go = Kit.New("SpikeTrap", null, default, Kit.LayerInteractable);
        var trigger = go.AddComponent<BoxCollider2D>();
        trigger.size = new Vector2(0.72f, 0.72f);
        trigger.isTrigger = true;
        Kit.Sprite("Plate", go.transform, ArtImporter.One("Props/TrapPlate"), EffectBuilder.Lit, GroundOrder);
        SpriteRenderer spikes = Kit.Sprite("Spikes", go.transform, ArtImporter.One("Props/Spikes"), EffectBuilder.Lit, ObjectOrder);
        go.AddComponent<SpikeTrap>().Set("spikes", spikes).Set("frames", ArtImporter.All("Props/Spikes"));
        return Kit.SavePrefab(go, "Interactables");
    }

    private static GameObject BuildExit()
    {
        GameObject go = Kit.New("Exit", null, default, Kit.LayerInteractable);
        var trigger = go.AddComponent<BoxCollider2D>();
        trigger.size = new Vector2(1f, 0.6f);
        trigger.isTrigger = true;
        foreach (int side in new[] { -1, 1 })
        {
            GameObject pillar = Kit.New("Pillar", go.transform, new Vector3(side * 0.96f, -0.1f, 0f), Kit.LayerLowProp);
            pillar.AddComponent<BoxCollider2D>().size = new Vector2(0.62f, 0.7f);
        }
        Transform group = Group(go.transform, -0.45f);
        Kit.Sprite("Gate", group, ArtImporter.One("Props/Gate"), EffectBuilder.Lit, 1);
        SpriteRenderer portal = Kit.Sprite("Portal", group, ArtImporter.One("FX/Portal"), EffectBuilder.SpriteGlow, 0, new Vector3(0f, 0.04f, 0f));
        portal.transform.localScale = new Vector3(0.95f, 0.78f, 1f);
        Light2D light = EffectBuilder.Point("ExitLight", go.transform, new Vector3(0f, 0.1f, 0f), Teal, 1f, 4.2f, false, false);
        ParticleSystem motes = EffectBuilder.Loop("PortalMotes", go.transform, new Vector3(0f, 0.2f, 0f), new Vector3(1.1f, 1.2f, 0f), Teal, 18f,
            new Vector2(0.8f, 1.6f), new Vector2(0.04f, 0.12f), new Vector2(0.4f, 1.1f), 0.15f, 25);
        go.AddComponent<LevelExit>().Set("portal", portal).Set("exitLight", light).Set("portalParticles", motes).Set("unlockEffectPrefab", EffectBuilder.Unlock);
        return Kit.SavePrefab(go, "Interactables");
    }

    // ================================================================ Dekor
    // tall: görüşü ve ışığı keser (Wall katmanı). Alçak dekorlar yalnızca yürümeyi engeller.
    private static GameObject Decor(string name, string sprite, Vector2 colliderSize, bool tall, float offsetX = 0f, float scale = 1f)
    {
        GameObject go = Kit.New(name, null, default, tall ? Kit.LayerWall : Kit.LayerLowProp);
        var box = go.AddComponent<BoxCollider2D>();
        box.size = colliderSize;
        // Kutu tabandan başlar: yüksek dekorların gövdesi de katıdır, içinden geçilemez.
        box.offset = new Vector2(offsetX, tall ? -0.4f + colliderSize.y * 0.5f : -0.1f);
        Kit.Sprite("Sprite", go.transform, ArtImporter.One(sprite), EffectBuilder.Lit, ObjectOrder, new Vector3(offsetX, -0.42f, 0f), scale);
        return Kit.SavePrefab(go, "Decor");
    }

    private static GameObject BuildDisplayCase()
    {
        GameObject go = Kit.New("DisplayCase", null, default, Kit.LayerLowProp);
        var box = go.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.95f, 0.6f);
        box.offset = new Vector2(0f, -0.1f);
        SpriteRenderer r = Kit.Sprite("Sprite", go.transform, ArtImporter.One("Props/DisplayCase0"), EffectBuilder.Lit, ObjectOrder, new Vector3(0f, -0.42f, 0f), 0.85f);
        go.AddComponent<SpriteVariant>().Set("spriteRenderer", r)
            .Set("variants", new[] { ArtImporter.One("Props/DisplayCase0"), ArtImporter.One("Props/DisplayCase1"), ArtImporter.One("Props/DisplayCase2") });
        EffectBuilder.Point("CaseLight", go.transform, new Vector3(0f, 0.45f, 0f), Kit.Hex("BFE8FF"), 0.55f, 1.7f); // vitrin spotu
        return Kit.SavePrefab(go, "Decor");
    }

    private static GameObject BuildBrazier()
    {
        GameObject go = Kit.New("Brazier", null, default, Kit.LayerLowProp);
        var circle = go.AddComponent<CircleCollider2D>();
        circle.radius = 0.36f;
        circle.offset = new Vector2(0f, -0.1f);
        Transform group = Group(go.transform, -0.4f);
        Kit.Sprite("Bowl", group, ArtImporter.One("Props/Brazier"), EffectBuilder.Lit, 0, default, 0.85f);
        SpriteRenderer flame = Kit.Sprite("Flame", group, ArtImporter.One("FX/Flame"), EffectBuilder.SpriteGlow, 1, new Vector3(0f, 0.74f, 0f), 0.85f);
        flame.gameObject.AddComponent<SpriteLoop>().Set("frames", ArtImporter.All("FX/Flame"));
        Kit.Sprite("Glow", group, ArtImporter.One("FX/Glow"), EffectBuilder.SpriteGlow, 2, new Vector3(0f, 1f, 0f), 1.5f, new Color(1f, 0.55f, 0.2f, 0.22f));
        EffectBuilder.Loop("Embers", go.transform, new Vector3(0f, 0.6f, 0f), new Vector3(0.4f, 0.1f, 0f), Kit.Hex("FFB45A"), 6f, new Vector2(0.8f, 1.7f),
            new Vector2(0.03f, 0.07f), new Vector2(0.7f, 1.6f), 0.25f, 27);
        Light2D light = EffectBuilder.Point("FireLight", go.transform, new Vector3(0f, 0.1f, 0f), Fire, 1.25f, 5.6f, true, true, 0.16f);
        light.gameObject.AddComponent<ExposureSource>().Set("radius", 4f).Set("strength", 0.85f).Set("linkedLight", light);
        return Kit.SavePrefab(go, "Decor");
    }

    private static GameObject Floor(string name, string sprite)
    {
        GameObject go = Kit.New(name);
        Kit.Sprite("Sprite", go.transform, ArtImporter.One(sprite), EffectBuilder.Lit, -19);
        return Kit.SavePrefab(go, "Decor");
    }

    private static GameObject BuildMoonlight()
    {
        GameObject go = Kit.New("Moonlight");
        SpriteRenderer patch = Kit.Sprite("Patch", go.transform, ArtImporter.One("FX/MoonPatch"), EffectBuilder.SpriteGlow, -9, default, 0.7f, new Color(Moon.r, Moon.g, Moon.b, 0.2f));
        SpriteRenderer beam = Kit.Sprite("Beam", go.transform, ArtImporter.One("FX/Beam"), EffectBuilder.SpriteGlow, 28, new Vector3(0.55f, -0.9f, 0f), 1f, new Color(Moon.r, Moon.g, Moon.b, 0.1f));
        beam.transform.localRotation = Quaternion.Euler(0f, 0f, -14f);
        beam.transform.localScale = new Vector3(1.25f, 1.1f, 1f);
        EffectBuilder.Loop("Motes", go.transform, new Vector3(0.3f, 0.8f, 0f), new Vector3(2f, 2.6f, 0f), Moon, 5f, new Vector2(3f, 5f),
            new Vector2(0.03f, 0.07f), new Vector2(-0.12f, 0.06f), 0.08f, 29, 0.7f, true);
        Light2D light = EffectBuilder.Point("MoonLight", go.transform, Vector3.zero, Moon, 0.85f, 3.2f);
        light.gameObject.AddComponent<ExposureSource>().Set("radius", 2.4f).Set("strength", 0.7f).Set("linkedLight", light);
        go.AddComponent<DarkOnlyVisual>().Set("renderers", new[] { patch, beam });
        return Kit.SavePrefab(go, "Decor");
    }

    private static GameObject BuildBanner()
    {
        GameObject go = Kit.New("Banner");
        Kit.Sprite("Sprite", Group(go.transform, -0.02f), ArtImporter.One("Props/Banner"), EffectBuilder.Lit, 0, new Vector3(0f, 1.2f, 0f), 0.84f);
        return Kit.SavePrefab(go, "Decor");
    }

    private static GameObject BuildShadowBlock()
    {
        GameObject go = Kit.New("ShadowBlock");
        Caster(go, Vector2.one);
        return Kit.SavePrefab(go, "Decor");
    }

    private static ShadowCaster2D Caster(GameObject go, Vector2 size)
    {
        var caster = go.AddComponent<ShadowCaster2D>();
        Vector2 h = size * 0.5f;
        caster.Set("m_ShadowCastingSource", 1) // ShapeEditor: gölge şekli aşağıdaki dört köşe
            .Set("m_ShapePath", new[] { new Vector3(-h.x, -h.y), new Vector3(h.x, -h.y), new Vector3(h.x, h.y), new Vector3(-h.x, h.y) })
            .Set("m_ShapePathHash", (size.GetHashCode() & 0xffffff) + 1);
        caster.selfShadows = false;
        return caster;
    }
}
