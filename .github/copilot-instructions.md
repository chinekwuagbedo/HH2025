<!-- .github/copilot-instructions.md - Guidance for AI coding agents working on this Unity project -->

# Quick context

- This repository is a Unity 2023.4/2024-compatible project (see `ProjectSettings/ProjectVersion.txt` - Unity Editor 6000.2.2f1). Work targets the Unity Editor and runtime.
- Key packages (from `Packages/manifest.json`): `com.unity.inputsystem`, `com.unity.render-pipelines.universal`, `com.unity.test-framework`, `com.unity.ai.*` packages. Expect Input System and URP patterns.

# What an AI agent should know before editing

- Project layout: game code lives under `Assets/Scripts/`. Scenes are under `Assets/Scenes/`. Project settings under `ProjectSettings/`.
- C# scripts are compiled into Unity assemblies (Assembly-CSharp). Keep class names and MonoBehaviour filenames aligned with Unity conventions to avoid missing references.
- Minimal example: `Assets/Scripts/Player_Movements.cs` defines a MonoBehaviour — edits to public fields or method signatures may require Unity scene prefabs/objects update in the Editor.

# Coding style & patterns (discoverable)

- Script naming: files use PascalCase with underscores in some names (e.g., `Player_Movements.cs`). Follow existing naming when adding similar components.
- Unity lifecycle methods (Awake, Start, Update) are used; prefer using these over custom constructors for initialization.
- Avoid changing serialized field names/visibility without also updating scene assets and prefabs. Renaming a serialized field will break existing serialized data in scenes.

# Build, test and debug notes

- To open and build the project, run it from the Unity Editor matching the version in `ProjectSettings/ProjectVersion.txt`.
- For headless/CI builds, use Unity CLI with the project root as workspace; typical command (Windows PowerShell):

```powershell
"C:\Program Files\Unity\Hub\Editor\<version>\Editor\Unity.exe" -projectPath "C:\Users\simon\HH2025\HH2025" -quit -batchmode -buildWindowsPlayer "Builds\Windows\HH2025.exe"
```

- Tests: repository includes `com.unity.test-framework`. Playmode/Edit mode tests will run inside Unity Test Runner. Use Unity Test Runner or CI integration to run tests.

# Integration points & external dependencies

- Input: Project uses Unity Input System (`Assets/InputSystem_Actions.inputactions` exists). When adding input code, prefer using generated Action classes or `InputAction` references. Do not assume legacy Input.GetAxis is present.
- Rendering: Uses Universal Render Pipeline (URP) — shaders/materials must target URP when modified.
- Unity AI packages present (ai.assistant, ai.generators, ai.inference). They may be used for editor tooling or runtime inference; inspect any `Assets/` scripts that reference `Unity.AI.*` namespaces before editing.

# Safe change rules (must follow)

- Do not rename serialized fields or MonoBehaviour class names without updating scene/prefab assets. If renaming is necessary, leave the old field as Obsolete or use [FormerlySerializedAs("oldName")] attribute.
- If you introduce new package-level APIs, add entries to `Packages/manifest.json` and avoid changing package versions without testing in the Editor matching `ProjectVersion.txt`.
- Avoid large refactors that change assembly definitions; this project uses default Assembly-CSharp assemblies.

# Examples to reference when making changes

- To add an Input System callback, inspect `Assets/InputSystem_Actions.inputactions` (action map present). Prefer generated C# wrapper when available.
- For runtime MonoBehaviour additions, place scripts in `Assets/Scripts/` and keep file name == class name to match Unity import expectations (e.g., `Player_Movements.cs`).

# What to include in PRs from an AI agent

- Short summary of intent (one sentence). Mention any Editor actions required after merging (e.g., "open scene to re-link component").
- List of serialized fields renamed or added and explicit migration notes (e.g., use [FormerlySerializedAs]).
- Any package changes in `Packages/manifest.json` and Unity version compatibility notes.

# When to ask for help / what I can't infer

- Scene/prefab linkage and Editor-only workflows: an AI agent cannot update serialized scene or prefab assets reliably. Request a human to re-link or run the Editor to validate.
- If changes require a different Unity Editor version than `ProjectVersion.txt`, ask before updating.

---

If anything here is unclear or you'd like me to include more examples (e.g., a sample [FormerlySerializedAs] migration or a small Input System code snippet), tell me what to add and I will iterate.
