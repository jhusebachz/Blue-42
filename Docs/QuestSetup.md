# Blue 42 Quest Setup

Use Unity 6.4 with URP for this prototype. That matches the editor currently installed on this machine and the project template assets already staged in this workspace.

This project should be built around one interaction first: grab, throw, catch, reset. Do not expand into menus, progression, or full multiplayer until that loop feels good on real hardware.

## 1. Create the project

This workspace has already been prepared as `C:\Users\johnw\Blue42` and opened in Unity 6.4.

If you need to recreate it from scratch later:

- Open Unity Hub
- New project
- Template: `3D URP`
- Name: `Blue42`
- Location: `C:\Users\johnw\Blue42`

## 2. Install packages

In Package Manager, install:

- `XR Interaction Toolkit`
- `OpenXR Plugin`
- `XR Plugin Management`
- `Meta OpenXR`
- `Input System`

When prompted, allow Unity to enable the new input backend and restart.

## 3. Switch platform to Android

- `File > Build Settings`
- Platform: `Android`
- Click `Switch Platform`

## 4. Configure XR for Meta Quest

- `Edit > Project Settings > XR Plug-in Management`
- Install if Unity asks
- Enable `OpenXR` for Android

Then in `OpenXR > Features` enable the Meta/Quest Android feature set available in your installed packages.
- Hand tracking only if you explicitly want it in prototype scope

For this prototype, stay on controllers first.

## 5. Player settings

Under `Project Settings > Player`:

- Company Name: your studio or personal name
- Product Name: `Blue 42`
- Default Orientation: `Landscape Left`
- Color Space: `Linear`
- Active Input Handling: `Input System Package (New)` or `Both`
- Scripting Backend: `IL2CPP`
- API Compatibility Level: `.NET Standard 2.1`
- Target Architectures: `ARM64`
- Minimum API Level: Quest-compatible Android level supported by your Unity version

Graphics:

- Disable `Auto Graphics API` if you need tighter control
- Prefer `Vulkan` first, then test `OpenGLES3` only if needed

## 6. Rendering and performance defaults

Start conservative:

- Single-pass instanced rendering if available
- MSAA: `2x` or `4x`
- Fixed Foveated Rendering: enabled later during device optimization
- Keep shadows low or off in the first prototype
- Use baked lighting or simple unlit materials where possible

## 7. XR rig setup

Import XR Interaction Toolkit starter assets if needed, then add:

- `XR Origin (VR)`
- Left and right controller interactors
- Direct interactors on both hands for grabbing/catching

For the catch prototype:

- Add trigger colliders around both hand catch zones
- Add `PlayerHand` to each hand object
- Add `FootballCatchZone` to each trigger collider

## 8. Ball prefab setup

Football prefab should include:

- `Rigidbody`
- Collider
- `Football`
- `FootballGrabInteractable`

Recommended rigidbody starting values:

- Mass: `0.4` to `0.6`
- Drag: `0`
- Angular Drag: `0.05` to `0.2`
- Interpolate: `Interpolate`
- Collision Detection: `Continuous Dynamic`

## 9. Prototype scene objects

- `BallSpawnPoint`
- `BallResetVolume`
- `Ground`
- Simple backyard boundaries
- Four player spawn points

## 10. Workflow tools

Recommended support tools outside the Unity editor:

- `Git` from the first day
- `Meta Quest Developer Hub` for device management and builds
- `Meta XR Simulator` for faster iteration between real-device tests
- `VS Code` or `Cursor` for script editing

Simulator helps with iteration speed. Real headset testing still decides whether the interaction actually feels good.

## 11. First build target

End of setup target:

- Launch on Quest
- Grab ball with either hand
- Throw ball naturally
- Catch incoming ball with hand trigger
- Reset ball when it hits the recovery volume

If any of those fail, treat it as a pipeline or interaction problem first, not a game design problem.
