using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Her karakter için AnimationClip'leri ve AnimatorController'ı üretir.
// Tüm karakterler aynı durum şemasını kullanır: Idle/Walk/Attack/Stunned/Hit/Flash/Death.
// Her durum, "Dir" (0 ön, 1 yan, 2 arka) parametresiyle görünüm seçen bir blend tree'dir.
public static class AnimationBuilder
{
    private static readonly string[] Views = { "down", "side", "up" };

    private class State
    {
        public string Name;       // Animator'daki durum
        public string Animation;  // sprite sayfasındaki ad
        public float Fps;
        public bool Loop;
        public string SpeedParameter;
    }

    public static AnimatorController Player() => Build("Player", new[]
    {
        new State { Name = "Idle", Animation = "Idle", Fps = 6f, Loop = true },
        new State { Name = "Walk", Animation = "Walk", Fps = 14f, Loop = true, SpeedParameter = "WalkSpeed" },
        new State { Name = "Hit", Animation = "Hit", Fps = 12f },
        new State { Name = "Flash", Animation = "Flash", Fps = 14f },
        new State { Name = "Death", Animation = "Death", Fps = 8f }
    });

    public static AnimatorController Guard(string sheet) => Build(sheet, new[]
    {
        new State { Name = "Idle", Animation = "Idle", Fps = 6f, Loop = true },
        new State { Name = "Walk", Animation = "Walk", Fps = 11f, Loop = true, SpeedParameter = "WalkSpeed" },
        new State { Name = "Attack", Animation = "Attack", Fps = 14f, SpeedParameter = "AttackSpeed" },
        new State { Name = "Stunned", Animation = "Stun", Fps = 8f, Loop = true }
    });

    public static AnimatorController Sentinel() => Build("Sentinel", new[]
    {
        new State { Name = "Idle", Animation = "Idle", Fps = 4f, Loop = true },
        new State { Name = "Walk", Animation = "Walk", Fps = 12f, Loop = true, SpeedParameter = "WalkSpeed" },
        new State { Name = "Attack", Animation = "Attack", Fps = 14f, SpeedParameter = "AttackSpeed" },
        new State { Name = "Stunned", Animation = "Frozen", Fps = 4f, Loop = true }
    });

    public static AnimatorController Wisp(string sheet) => Build(sheet, new[]
    {
        new State { Name = "Idle", Animation = "Idle", Fps = 9f, Loop = true },
        new State { Name = "Walk", Animation = "Idle", Fps = 12f, Loop = true, SpeedParameter = "WalkSpeed" },
        new State { Name = "Attack", Animation = "Attack", Fps = 13f, SpeedParameter = "AttackSpeed" },
        new State { Name = "Stunned", Animation = "Flee", Fps = 10f, Loop = true }
    });

    private static AnimatorController Build(string sheet, State[] states)
    {
        string folder = Kit.Root + "/Animations/" + sheet;
        Kit.EnsureFolder(folder);
        string path = $"{folder}/{sheet}.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        else Clear(controller, path);

        // CharacterVisual bütün karakterlere aynı parametreleri gönderir; kullanılmayan parametre zararsızdır.
        controller.AddParameter("Dir", AnimatorControllerParameterType.Float);
        AddFloat(controller, "WalkSpeed", 1f);
        AddFloat(controller, "AttackSpeed", 1f);
        controller.AddParameter("Moving", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Stunned", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Flash", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        var made = new Dictionary<string, AnimatorState>();
        for (int i = 0; i < states.Length; i++)
        {
            State s = states[i];
            AnimatorState state = machine.AddState(s.Name, new Vector3(280f + 260f * (i % 2), 60f + 90f * i, 0f));
            state.motion = Motion(controller, sheet, folder, s);
            state.writeDefaultValues = true;
            if (s.SpeedParameter != null)
            {
                state.speedParameterActive = true;
                state.speedParameter = s.SpeedParameter;
            }
            made[s.Name] = state;
        }
        machine.defaultState = made["Idle"];

        Link(made["Idle"], made["Walk"], "Moving", true);
        Link(made["Walk"], made["Idle"], "Moving", false);
        OneShot(machine, made, "Attack");
        OneShot(machine, made, "Hit");
        OneShot(machine, made, "Flash");
        if (made.TryGetValue("Stunned", out AnimatorState stunned))
        {
            FromAny(machine, stunned).AddCondition(AnimatorConditionMode.If, 0f, "Stunned");
            Link(stunned, made["Idle"], "Stunned", false);
        }
        if (made.TryGetValue("Death", out AnimatorState death))
            FromAny(machine, death).AddCondition(AnimatorConditionMode.If, 0f, "Dead");
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void Clear(AnimatorController controller, string path)
    {
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is BlendTree) Object.DestroyImmediate(o, true);
        while (controller.parameters.Length > 0) controller.RemoveParameter(0);
        AnimatorStateMachine m = controller.layers[0].stateMachine;
        foreach (AnimatorStateTransition t in m.anyStateTransitions) m.RemoveAnyStateTransition(t);
        foreach (ChildAnimatorState s in m.states) m.RemoveState(s.state);
    }

    private static void AddFloat(AnimatorController c, string name, float value) =>
        c.AddParameter(new AnimatorControllerParameter { name = name, type = AnimatorControllerParameterType.Float, defaultFloat = value });

    // Geçişler anında olur: kare kare animasyonda harmanlama süresi gecikme yaratır.
    private static void Link(AnimatorState from, AnimatorState to, string parameter, bool value)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0f;
        t.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, parameter);
    }

    private static AnimatorStateTransition FromAny(AnimatorStateMachine machine, AnimatorState to)
    {
        AnimatorStateTransition t = machine.AddAnyStateTransition(to);
        t.hasExitTime = false;
        t.duration = 0f;
        t.canTransitionToSelf = false;
        return t;
    }

    // Tetikleyiciyle girilen, bitince Idle'a dönen durum
    private static void OneShot(AnimatorStateMachine machine, Dictionary<string, AnimatorState> made, string name)
    {
        if (!made.TryGetValue(name, out AnimatorState state)) return;
        AnimatorStateTransition enter = FromAny(machine, state);
        enter.canTransitionToSelf = true;
        enter.AddCondition(AnimatorConditionMode.If, 0f, name);
        if (made.ContainsKey("Stunned")) enter.AddCondition(AnimatorConditionMode.IfNot, 0f, "Stunned");
        if (made.ContainsKey("Death")) enter.AddCondition(AnimatorConditionMode.IfNot, 0f, "Dead");
        AnimatorStateTransition exit = state.AddTransition(made["Idle"]);
        exit.hasExitTime = true;
        exit.exitTime = 1f;
        exit.duration = 0f;
    }

    private static Motion Motion(AnimatorController controller, string sheet, string folder, State s)
    {
        var clips = new AnimationClip[Views.Length];
        for (int i = 0; i < Views.Length; i++) clips[i] = Clip(sheet, folder, s, Views[i]);
        // Bazı sayfalarda her yön çizilmemiştir (hayaletin yanı, ölümün önü): eldeki görünümü kullan.
        AnimationClip any = clips[0] ?? clips[1] ?? clips[2];
        if (any == null) throw new System.InvalidOperationException($"{sheet}: '{s.Animation}' karesi yok");

        var tree = new BlendTree { name = s.Name, blendType = BlendTreeType.Simple1D, blendParameter = "Dir", useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
        AssetDatabase.AddObjectToAsset(tree, controller);
        for (int i = 0; i < clips.Length; i++) tree.AddChild(clips[i] ?? any, i);
        return tree;
    }

    private static AnimationClip Clip(string sheet, string folder, State s, string view)
    {
        Sprite[] frames = ArtImporter.Frames("Characters/" + sheet, $"{s.Animation}_{view}");
        if (frames.Length == 0) return null;
        string path = $"{folder}/{sheet}_{s.Name}_{view}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.ClearCurves();
        clip.frameRate = s.Fps;
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i < keys.Length; i++) // son kare bir kare süresi daha ekranda kalsın
            keys[i] = new ObjectReferenceKeyframe { time = i / s.Fps, value = frames[Mathf.Min(i, frames.Length - 1)] };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = s.Loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }
}
