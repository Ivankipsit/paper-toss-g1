# Paper Toss

Arcade paper toss: flick a crumpled ball into a trash bin. This repo is a **Unity** game aimed at Android.

**Status (v0):** project scaffold + first playable loop in code (swipe throw → gravity → bin score / miss → reset → score UI). No APK yet — Unity Editor was not available in the agent environment that created this scaffold, so nothing here is a fake build artifact.

You do **not** need to install Unity on your machine to follow along. Agents will own Editor setup and (later) Android APK builds. Opening the project locally is optional.

---

## How to play (once open in Unity)

1. Open the [`Assets/Scenes/Main.unity`](Assets/Scenes/Main.unity) scene.
2. Press the Play button at the top of the Unity Editor.
3. **Swipe / drag** with the mouse (or finger on a device) and **release** to throw.
4. Land in the bin to score. If the ball stops outside, it counts as a miss and resets.

The desk, ball, bin, and on-screen score are created when the scene starts by [`GameBootstrap.cs`](Assets/Scripts/GameBootstrap.cs).

---

## How to open this project (optional, local)

Plain steps if you (or an agent) want to open it in the Unity Editor:

1. Install **Unity Hub**, then install Editor **Unity 6** matching (or close to) the version in [`ProjectSettings/ProjectVersion.txt`](ProjectSettings/ProjectVersion.txt) — currently pinned to **6000.0.32f1**.
2. In Hub: **Open** → choose this repository folder (the folder that contains `Assets/`, `Packages/`, and `ProjectSettings/`).
3. Let Unity import. First open can take a few minutes while it builds the local `Library/` folder (that folder is git-ignored on purpose).
4. Open [`Assets/Scenes/Main.unity`](Assets/Scenes/Main.unity) and press **Play**.

**Render pipeline:** Built-in (not URP). Keeps the first version simple.

**If Unity asks to upgrade** because your Editor version differs slightly: accept the upgrade on a branch, then commit the small `ProjectSettings` / `Packages` diffs Unity writes.

---

## How Android builds will work (later — not in v0)

Ashwin does not need a local Unity install for this. The intended path:

1. Agents (or CI) use Unity Editor **with Android Build Support** (SDK / NDK / JDK as required by the pinned Editor).
2. Player settings already sketch portrait + package id `com.ashwin.papertoss` + min API 24 in [`ProjectSettings/ProjectSettings.asset`](ProjectSettings/ProjectSettings.asset).
3. **Debug APK:** Mono scripting backend → faster iteration → attach the `.apk` as a CI / PR artifact (APKs are git-ignored).
4. **Optional later release:** IL2CPP + ARM64 **AAB**, signing via secrets (never commit a keystore).

There is **no APK in this PR**. When a real debug APK exists, this README will link to how to download / sideload it.

---

## File map (v0)

| What | Link |
|------|------|
| Unity version pin | [`ProjectSettings/ProjectVersion.txt`](ProjectSettings/ProjectVersion.txt) |
| Package list (Built-in RP modules + uGUI) | [`Packages/manifest.json`](Packages/manifest.json) |
| Main scene | [`Assets/Scenes/Main.unity`](Assets/Scenes/Main.unity) |
| Builds the desk / ball / bin / HUD at Play | [`Assets/Scripts/GameBootstrap.cs`](Assets/Scripts/GameBootstrap.cs) |
| Swipe → throw impulse | [`Assets/Scripts/ThrowController.cs`](Assets/Scripts/ThrowController.cs) |
| Ball Rigidbody helpers | [`Assets/Scripts/PaperBall.cs`](Assets/Scripts/PaperBall.cs) |
| Bin trigger scoring | [`Assets/Scripts/BinScore.cs`](Assets/Scripts/BinScore.cs) |
| Score UI + miss / reset | [`Assets/Scripts/GameManager.cs`](Assets/Scripts/GameManager.cs) |
| Unity ignore rules (`Library/`, `Temp/`, APKs, keystores) | [`.gitignore`](.gitignore) |

Folders ready for later authored assets: [`Assets/Prefabs/`](Assets/Prefabs/), [`Assets/Materials/`](Assets/Materials/).

---

## Known gaps (honest)

- **No Unity Editor / batchmode** on the machine that authored v0 → scripts and scene were not Play-Mode verified here.
- **No debug APK / AAB** yet (by design for this phase).
- Prefabs are not authored as Unity `.prefab` assets yet; gameplay objects are spawned by `GameBootstrap` so the project still opens and plays without Editor-saved prefab YAML.
- Throw feel is a first pass — expect tuning once an agent can Play-test in Editor or on device.

---

## Repo workflow

Work lands on GitHub via branch → commit → push → pull request. Game sources under `Assets/`, `Packages/`, and `ProjectSettings/` are committed. Generated folders (`Library/`, `Temp/`, `Logs/`, `obj/`) and secrets (keystores) are not.
