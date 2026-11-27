# Unity 6.3 LTS — Deprecated APIs

**Last verified:** 2026-02-13

Quick lookup table for deprecated APIs and their replacements.
Format: **Don't use X** → **Use Y instead**

---

## Input

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| `Input.GetKey()` | `Keyboard.current[Key.X].isPressed` | New Input System |
| `Input.GetKeyDown()` | `Keyboard.current[Key.X].wasPressedThisFrame` | New Input System |
| `Input.GetMouseButton()` | `Mouse.current.leftButton.isPressed` | New Input System |
| `Input.GetAxis()` | `InputAction` callbacks | New Input System |
| `Input.mousePosition` | `Mouse.current.position.ReadValue()` | New Input System |

**Migration:** Install `com.unity.inputsystem` package.

---

## UI

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| `Text` component (legacy uGUI Text) | `TextMeshProUGUI` (or UI Toolkit `Label`) | Better rendering, fewer draw calls |

**uGUI (`Canvas`, `Image`, `Button`) is NOT deprecated.** Unity's own "Comparison of UI systems" page for
6000.6 lists uGUI as the *recommended* runtime UI system and UI Toolkit as the alternative (UI Toolkit gets
most new features and suits large, multi-resolution screen UI; uGUI suits world-space UI, VR and custom
shaders). Source: https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/ui-system-compare.md
crewout's runtime UI is uGUI built in code (`UIFactory`, `UiBuild`, Synty HUD prefabs) — keep it uGUI.

---

## DOTS/Entities

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| `ComponentSystem` | `ISystem` (unmanaged) | Entities 1.0+ complete rewrite |
| `JobComponentSystem` | `ISystem` with `IJobEntity` | Burst-compatible |
| `GameObjectEntity` | Pure ECS workflow | No GameObject conversion |
| `EntityManager.CreateEntity()` (old signature) | `EntityManager.CreateEntity(EntityArchetype)` | Explicit archetype |
| `ComponentDataFromEntity<T>` | `ComponentLookup<T>` | Entities 1.0+ rename |

**Migration:** See Entities package migration guide. Major refactor required.

---

## Rendering

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| `CommandBuffer.DrawMesh()` | RenderGraph API | URP/HDRP render passes |
| `OnPreRender()` / `OnPostRender()` | `RenderPipelineManager` callbacks | SRP compatibility |
| `Camera.SetReplacementShader()` | Custom render pass | Not supported in SRP |

---

## Physics

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| `Rigidbody.velocity` | `Rigidbody.linearVelocity` | Renamed in Unity 6 (the API updater rewrites it) |
| `Rigidbody.drag` | `Rigidbody.linearDamping` | Renamed in Unity 6 |
| `Rigidbody.angularDrag` | `Rigidbody.angularDamping` | Renamed in Unity 6 |
| `PhysicMaterial` | `PhysicsMaterial` | Renamed in Unity 6 |
| `Object.FindObjectOfType<T>()` / `FindObjectsOfType<T>()` | `FindFirstObjectByType<T>()`, `FindAnyObjectByType<T>()` (faster, any instance), `FindObjectsByType<T>(FindObjectsSortMode.None)` | Obsolete warning in Unity 6 |

`Physics.RaycastAll()` is **not** deprecated; prefer `Physics.RaycastNonAlloc()` in hot paths only to avoid
GC allocations. Writing `linearVelocity` directly is legal; prefer forces for physical behaviour.
Sources: Mirror PR #3820 (Unity 6 auto-applies velocity→linearVelocity, drag→linearDamping,
angularDrag→angularDamping) https://github.com/MirrorNetworking/Mirror/pull/3820 ; and this repo, which
compiles on 6000.6 using `linearVelocity`, `linearDamping`, `angularDamping`, `PhysicsMaterial`,
`FindFirstObjectByType`/`FindAnyObjectByType`.

---

## Asset Loading

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| `Resources.Load()` | Addressables | Better memory control, async loading |
| Synchronous asset loading | `Addressables.LoadAssetAsync()` | Non-blocking |

---

## Animation

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| Legacy Animation component | Animator Controller | Mecanim system |
| `Animation.Play()` | `Animator.Play()` | State machine control |

---

## Particles

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| *(none)* | | The Built-in **Particle System (Shuriken) is not deprecated**. VFX Graph is an alternative for very high, GPU-simulated counts; it needs compute support and is not a drop-in replacement. crewout's effects and the `unity-vfx-game-feel` skill use the Particle System. |

---

## Scripting

| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| `WWW` class | `UnityWebRequest` | Modern async networking |
| `Application.LoadLevel()` | `SceneManager.LoadScene()` | Scene management |

---

## Platform-Specific

### WebGL
| Deprecated | Replacement | Notes |
|------------|-------------|-------|
| WebGL 1.0 | WebGL 2.0 or WebGPU | Unity 6+ defaults to WebGPU |

---

## Quick Migration Patterns

### Input Example
```csharp
// ❌ Deprecated
if (Input.GetKeyDown(KeyCode.Space)) {
    Jump();
}

// ✅ New Input System
using UnityEngine.InputSystem;
if (Keyboard.current.spaceKey.wasPressedThisFrame) {
    Jump();
}
```

### Asset Loading Example
```csharp
// ❌ Deprecated
var prefab = Resources.Load<GameObject>("Enemies/Goblin");

// ✅ Addressables
var handle = Addressables.LoadAssetAsync<GameObject>("Enemies/Goblin");
await handle.Task;
var prefab = handle.Result;
```

### UI Example
```csharp
// ❌ Deprecated (UGUI)
GetComponent<Text>().text = "Score: 100";

// ✅ TextMeshPro
GetComponent<TextMeshProUGUI>().text = "Score: 100";

// ✅ UI Toolkit
rootVisualElement.Q<Label>("score-label").text = "Score: 100";
```

---

**Sources:**
- https://docs.unity3d.com/6000.0/Documentation/Manual/deprecated-features.html
- https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/Migration.html
