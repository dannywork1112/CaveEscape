using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace CaveEscape.EditorTools
{
    /// <summary>
    /// 손에 든 무기·주먹·청소기의 프리팹, 애니메이션 클립, 컨트롤러를 지금 데이터 값으로 만든다.
    /// 프리팹이 없으면 한 번 자동으로 실행한다. 만든 뒤에는 프리팹과 클립을 직접 고치면 되고, 확인이 끝나면 이 도구는 지운다.
    /// </summary>
    public static class ViewPrefabBuilder
    {
        const string PrefabFolder = "Assets/_Project/Prefabs/Views";
        const string AnimationFolder = "Assets/_Project/Animations";
        const string MaterialFolder = "Assets/_Project/Art/Materials";
        const string HitFunction = "OnAttackEvent";
        const int Samples = 30;

        [InitializeOnLoadMethod]
        static void BuildWhenMissing() => EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            foreach (WeaponProfile weapon in Weapons())
                if (weapon.ViewPrefab == null)
                {
                    Build();
                    return;
                }
        };

        [MenuItem("Tools/Cave Escape/무기·청소기 프리팹 만들기")]
        static void BuildFromMenu()
        {
            if (EditorUtility.DisplayDialog("프리팹 만들기", "프리팹과 클립을 다시 만듭니다. 직접 고친 내용은 사라집니다.", "만들기", "취소")) Build();
        }

        static IEnumerable<WeaponProfile> Weapons()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:WeaponProfile", new[] { "Assets/_Project/Data/Weapons" }))
                yield return AssetDatabase.LoadAssetAtPath<WeaponProfile>(AssetDatabase.GUIDToAssetPath(guid));
        }

        static void Build()
        {
            foreach (string folder in new[] { PrefabFolder, AnimationFolder, MaterialFolder }) Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();

            ToolLook look = GameData.ToolLook;
            foreach (WeaponProfile weapon in Weapons())
            {
                weapon.ViewPrefab = weapon.Motion == SwingMotion.Tool ? BuildWeapon(weapon, look) : BuildFists(weapon, look);
                EditorUtility.SetDirty(weapon);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:VacuumProfile", new[] { "Assets/_Project/Data/Vacuums" }))
            {
                var vacuum = AssetDatabase.LoadAssetAtPath<VacuumProfile>(AssetDatabase.GUIDToAssetPath(guid));
                vacuum.ViewPrefab = BuildVacuum();
                EditorUtility.SetDirty(vacuum);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("무기·청소기 프리팹과 애니메이션을 만들었습니다: " + PrefabFolder);
        }

        // 무기

        static WeaponView BuildWeapon(WeaponProfile weapon, ToolLook look)
        {
            var root = new GameObject(weapon.name + "View");
            root.transform.localPosition = look.ToolPosition;
            Transform shake = Child(root.transform, "Shake");
            Transform pivot = Child(shake, "Pivot");
            pivot.localRotation = Quaternion.Euler(look.RestPitch, 0f, look.ToolRoll);

            var glowing = new List<Renderer>();
            Vector3? glowCenter = null;
            foreach (ModelPart part in weapon.HeldModel)
            {
                Renderer renderer = Box(pivot, part);
                if (!part.Glows) continue;
                glowing.Add(renderer);
                glowCenter ??= part.Position;
            }

            WeaponModelSetting model = weapon.Model;
            if (model.Prefab != null)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(model.Prefab, pivot);
                instance.name = "Model";
                instance.transform.localPosition = model.Position;
                instance.transform.localRotation = Quaternion.Euler(model.Rotation);
                instance.transform.localScale = Vector3.one * model.Scale;
                foreach (Collider collider in instance.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(collider);
                foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>())
                {
                    if (model.Material != null) renderer.sharedMaterial = model.Material;
                    NoShadow(renderer);
                    if (model.Glows) glowing.Add(renderer);
                }
                if (model.Glows) glowCenter = model.GlowCenter;
            }

            Transform center = null;
            if (glowCenter.HasValue)
            {
                center = Child(pivot, "GlowCenter");
                center.localPosition = glowCenter.Value;
            }

            bool charges = weapon.Special is ChargeData;
            var view = root.AddComponent<WeaponView>();
            view.AttackStates = new[] { "Swing" };
            view.SwingRatio = look.ToolSwingRatio;
            view.SwingTime = look.ToolSwingTime;
            view.ShakeStart = look.ChargeShakeStart;
            view.GlowRenderers = glowing.ToArray();
            view.GlowCenter = center;

            string prefix = AnimationFolder + "/" + weapon.name;
            AnimatorController controller = NewController(prefix);
            AnimatorStateMachine machine = controller.layers[0].stateMachine;

            AnimationClip idle = NewClip(prefix + "Idle");
            Pitch(idle, look, t => look.RestPitch);
            machine.defaultState = AddState(machine, "Idle", idle);

            AnimationClip swing = NewClip(prefix + "Swing");
            Pitch(swing, look, t => SwingPitch(look, t));
            Events(swing, look.DownPhase, "Basic");
            AddState(machine, "Swing", swing);

            if (charges)
            {
                AnimationClip charge = NewClip(prefix + "Charge");
                Pitch(charge, look, t => Mathf.Lerp(look.RestPitch, look.RestPitch - look.ChargeRaise, Mathf.Clamp01(t * look.ChargeRaiseSpeed)));
                AnimatorState state = AddState(machine, "Charge", charge);
                state.speedParameterActive = false;
                state.timeParameterActive = true; // 시간 대신 충전 비율로 자세를 정한다
                state.timeParameter = "Charge";

                AnimationClip release = NewClip(prefix + "Release");
                Pitch(release, look, t => SwingPitch(look, t));
                Events(release, look.DownPhase, "Special");
                AddState(machine, "Release", release);

                AddShakeLayer(controller, prefix, look.ChargeShake);
            }

            return Save(root, controller);
        }

        // 빠르게 내려치고 천천히 드는 곡선
        static float SwingPitch(ToolLook look, float t)
        {
            float swing = t >= 1f ? 0f : (t < look.DownPhase ? t / look.DownPhase : 1f - (t - look.DownPhase) / (1f - look.DownPhase));
            return Mathf.Lerp(look.RestPitch, look.StrikePitch, swing * swing * (3f - 2f * swing));
        }

        static void Pitch(AnimationClip clip, ToolLook look, Func<float, float> pitch)
        {
            // 떨림 레이어의 세기가 0일 때 제자리로 돌아오도록 기본 위치도 넣는다
            foreach (string axis in new[] { "x", "y", "z" }) Curve(clip, "Shake", "m_LocalPosition." + axis, t => 0f);
            Curve(clip, "Shake/Pivot", "localEulerAnglesRaw.x", pitch);
            Curve(clip, "Shake/Pivot", "localEulerAnglesRaw.y", t => 0f);
            Curve(clip, "Shake/Pivot", "localEulerAnglesRaw.z", t => look.ToolRoll);
        }

        // 충전 끝의 떨림. 레이어 세기를 충전 비율에 맞춰 올린다.
        static void AddShakeLayer(AnimatorController controller, string prefix, float width)
        {
            AnimationClip clip = NewClip(prefix + "Shake");
            var random = new System.Random(1);
            foreach (string axis in new[] { "x", "y", "z" })
            {
                var offsets = new float[Samples + 1];
                for (int i = 0; i < Samples; i++) offsets[i] = ((float)random.NextDouble() * 2f - 1f) * width * 0.6f;
                offsets[Samples] = offsets[0];
                Curve(clip, "Shake", "m_LocalPosition." + axis, t => offsets[Mathf.RoundToInt(t * Samples)]);
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            controller.AddLayer("Shake");
            AnimatorControllerLayer[] layers = controller.layers;
            layers[1].defaultWeight = 0f;
            controller.layers = layers;
            AnimatorStateMachine machine = controller.layers[1].stateMachine;
            AnimatorState state = machine.AddState("Shake");
            state.motion = clip;
            machine.defaultState = state;
        }

        // 주먹

        static WeaponView BuildFists(WeaponProfile weapon, ToolLook look)
        {
            var root = new GameObject(weapon.name + "View");
            string[] names = { "RightHand", "LeftHand" };
            var forward = new Vector3[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                Transform hand = Child(root.transform, names[i]);
                forward[i] = (new Vector3(0f, 0f, look.FistAimDistance) - look.FistRest[i]).normalized;
                hand.localPosition = look.FistRest[i];
                hand.localRotation = Quaternion.LookRotation(forward[i]);
                foreach (ModelPart part in look.Fist) Box(hand, part);
            }

            var view = root.AddComponent<WeaponView>();
            view.AttackStates = new[] { "PunchRight", "PunchLeft" };
            view.SwingRatio = look.FistSwingRatio;
            view.SwingTime = look.FistSwingTime;

            string prefix = AnimationFolder + "/" + weapon.name;
            AnimatorController controller = NewController(prefix);
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            string[] states = { "Idle", "PunchRight", "PunchLeft" };
            for (int s = 0; s < states.Length; s++)
            {
                AnimationClip clip = NewClip(prefix + states[s]);
                for (int h = 0; h < names.Length; h++)
                {
                    bool punching = s == h + 1;
                    Vector3 rest = look.FistRest[h], direction = forward[h];
                    float Reach(float t) => punching ? Mathf.Sin(t * Mathf.PI) * look.FistReach : 0f;
                    Curve(clip, names[h], "m_LocalPosition.x", t => rest.x + direction.x * Reach(t));
                    Curve(clip, names[h], "m_LocalPosition.y", t => rest.y + direction.y * Reach(t));
                    Curve(clip, names[h], "m_LocalPosition.z", t => rest.z + direction.z * Reach(t));
                }
                if (s > 0) Events(clip, 0.5f, "Basic");
                AnimatorState state = AddState(machine, states[s], clip);
                if (s == 0) machine.defaultState = state;
            }

            return Save(root, controller);
        }

        // 청소기: 원점이 입구 끝이고 뒤(-z)로 이어진다

        static GameObject BuildVacuum()
        {
            WorldVisualRules look = GameData.Visuals;
            var root = new GameObject("VacuumView");
            Vector2 mouth = look.VacuumMouth, neck = look.VacuumNeck, body = look.VacuumBody;
            Cylinder(root.transform, "Mouth", 0f, mouth, PartMaterial("VacuumMouth", look.VacuumMouthColor));
            Cylinder(root.transform, "Neck", mouth.x, neck, PartMaterial("VacuumNeck", look.VacuumNeckColor));
            Cylinder(root.transform, "Body", mouth.x + neck.x, body, PartMaterial("VacuumBody", look.VacuumBodyColor));
            Renderer tank = Part(root.transform, "Tank", PrimitiveType.Cube, PartMaterial("VacuumTank", look.VacuumTankColor));
            tank.transform.localPosition = look.VacuumTankOffset;
            tank.transform.localScale = look.VacuumTankSize;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/VacuumView.prefab");
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        // size: (길이, 지름)
        static void Cylinder(Transform root, string name, float back, Vector2 size, Material material)
        {
            Transform part = Part(root, name, PrimitiveType.Cylinder, material).transform;
            part.localPosition = new Vector3(0f, 0f, -(back + size.x * 0.5f));
            part.localRotation = Quaternion.Euler(90f, 0f, 0f);
            part.localScale = new Vector3(size.y, size.x * 0.5f, size.y); // 원통 기본 길이가 2
        }

        // 공통

        static Transform Child(Transform parent, string name)
        {
            Transform child = new GameObject(name).transform;
            child.SetParent(parent, false);
            return child;
        }

        static Renderer Part(Transform parent, string name, PrimitiveType type, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            NoShadow(renderer);
            return renderer;
        }

        static Renderer Box(Transform parent, ModelPart part)
        {
            Renderer renderer = Part(parent, part.Name, PrimitiveType.Cube, PartMaterial("Part_" + ColorUtility.ToHtmlStringRGB(part.Color), part.Color));
            renderer.transform.localPosition = part.Position;
            renderer.transform.localScale = part.Scale;
            return renderer;
        }

        static void NoShadow(Renderer renderer)
        {
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        static Material PartMaterial(string name, Color color)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static AnimationClip NewClip(string path)
        {
            var clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path + ".anim");
            return clip;
        }

        // 클립 길이는 1초. 재생 속도로 실제 시간을 맞춘다.
        static void Curve(AnimationClip clip, string path, string property, Func<float, float> value)
        {
            var keys = new Keyframe[Samples + 1];
            for (int i = 0; i <= Samples; i++) keys[i] = new Keyframe(i / (float)Samples, value(i / (float)Samples));
            for (int i = 0; i < Samples; i++)
            {
                float slope = (keys[i + 1].value - keys[i].value) * Samples;
                keys[i].outTangent = slope;
                keys[i + 1].inTangent = slope;
            }
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), property), new AnimationCurve(keys));
        }

        static void Events(AnimationClip clip, float time, string kind) =>
            AnimationUtility.SetAnimationEvents(clip, new[]
            {
                new AnimationEvent { time = time, functionName = HitFunction, stringParameter = kind, intParameter = 0 },
            });

        static AnimatorController NewController(string prefix)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(prefix + ".controller");
            controller.AddParameter(new AnimatorControllerParameter { name = "Speed", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });
            controller.AddParameter(new AnimatorControllerParameter { name = "Charge", type = AnimatorControllerParameterType.Float });
            return controller;
        }

        static AnimatorState AddState(AnimatorStateMachine machine, string name, AnimationClip clip)
        {
            AnimatorState state = machine.AddState(name);
            state.motion = clip;
            state.speedParameterActive = true;
            state.speedParameter = "Speed";
            return state;
        }

        static WeaponView Save(GameObject root, AnimatorController controller)
        {
            Animator animator = root.GetComponent<Animator>(); // WeaponView가 요구해서 이미 붙어 있다
            animator.runtimeAnimatorController = controller;
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/" + root.name + ".prefab");
            UnityEngine.Object.DestroyImmediate(root);
            return prefab.GetComponent<WeaponView>();
        }
    }
}
