# Blue 42 Prototype Field Checklist

Use this to assemble the first playable scene without improvising.

## Goal

At the end of this checklist, you should be able to:

- grab the football with either hand
- throw it
- catch it with a hand catch trigger
- reset it by dropping it below the field

## Part 1: Project settings in Unity

### Switch to Android

1. Open `File > Build Profiles` or `File > Build Settings`
2. Select `Android`
3. Click `Switch Platform`

Wait for Unity to finish reimporting.

### Enable XR

1. Open `Edit > Project Settings > XR Plug-in Management`
2. If Unity asks to install it, allow it
3. Under the `Android` tab, enable `OpenXR`

### OpenXR features

1. Open `Edit > Project Settings > XR Plug-in Management > OpenXR`
2. Under Android features, enable the Meta Quest / Android controller features Unity exposes
3. Do not add hand tracking yet

### Player settings

Open `Edit > Project Settings > Player` and confirm:

- Product Name: `Blue 42`
- Active Input Handling: `Input System Package (New)` or `Both`
- Scripting Backend: `IL2CPP`
- Target Architectures: `ARM64`

## Part 2: Create the scene

### Save the scene

1. Create a new scene
2. Save it as `Assets/Blue42/Scenes/PrototypeField.unity`

### Create the field

Create these objects:

1. `Ground`
2. `BallSpawnPoint`
3. `BallResetVolume`

Recommended transforms:

- `Ground`
  - Position: `0, 0, 0`
  - Scale: `8, 1, 8`
- `BallSpawnPoint`
  - Position: `0, 1.2, 0`
- `BallResetVolume`
  - Position: `0, -3, 0`
  - Scale: `20, 2, 20`

Component setup:

- `Ground`
  - `Plane` or `Cube`
  - collider enabled
- `BallResetVolume`
  - `Box Collider`
  - `Is Trigger` enabled
  - [BallResetVolume.cs](C:\Users\johnw\Blue42\Assets\Blue42\Scripts\Gameplay\BallResetVolume.cs)

## Part 3: Add XR rig

### XR Origin

1. Add `XR Origin (VR)` from XR Interaction Toolkit
2. Leave the rig at world origin

You should end up with:

- camera offset object
- main camera
- left hand/controller
- right hand/controller
- interactor components on the hands

If the hand/controller objects do not already have direct interactors, add:

- `XR Direct Interactor`

## Part 4: Set up the player hands

### Left hand

On the left hand object:

1. Add [PlayerHand.cs](C:\Users\johnw\Blue42\Assets\Blue42\Scripts\Player\PlayerHand.cs)
2. Set `Handedness` to `Left`
3. Assign the hand's `XR Direct Interactor`
4. Set `Catch Attach Point` to the hand transform for now

Create a child object named `LeftCatchZone`:

- position it slightly forward from the palm
- add a `Sphere Collider`
- set `Is Trigger` on
- radius around `0.12` to `0.18`
- add [FootballCatchZone.cs](C:\Users\johnw\Blue42\Assets\Blue42\Scripts\Gameplay\FootballCatchZone.cs)
- assign the parent `PlayerHand`

### Right hand

Repeat the same process on the right hand:

- `Handedness` = `Right`
- child object name = `RightCatchZone`

## Part 5: Create the football

### Football object

Create a sphere or capsule as a placeholder and rename it `Football`.

Recommended transform:

- Position: same as `BallSpawnPoint`
- Scale: roughly `0.18, 0.12, 0.12`

Add these components:

- `Rigidbody`
- collider
- [Football.cs](C:\Users\johnw\Blue42\Assets\Blue42\Scripts\Gameplay\Football.cs)
- [FootballGrabInteractable.cs](C:\Users\johnw\Blue42\Assets\Blue42\Scripts\XR\FootballGrabInteractable.cs)

Recommended rigidbody values:

- Mass: `0.5`
- Drag: `0`
- Angular Drag: `0.05`
- Interpolate: `Interpolate`
- Collision Detection: `Continuous Dynamic`

### Football script wiring

On `Football.cs`, assign:

- `Football Rigidbody` = the football rigidbody
- `Grab Interactable` = the `FootballGrabInteractable` on the same object
- `Reset Point` = `BallSpawnPoint`

On `FootballGrabInteractable`, leave defaults for now.

Recommended `XR Grab Interactable` settings:

- Movement Type: `Velocity Tracking`
- Throw On Detach: enabled

## Part 6: Sanity checks

Before testing, confirm:

- both hands have `PlayerHand`
- both hand catch zones have trigger colliders
- the football has `Football`, `FootballGrabInteractable`, rigidbody, and collider
- the football reset point is assigned
- the reset volume trigger is below the field

## Part 7: First tests

Run the scene and test in this order:

1. Can you see the field and the football?
2. Can you grab the football with left hand?
3. Can you grab the football with right hand?
4. Does release produce a believable throw?
5. Can you self-toss and catch?
6. If the ball falls through the field, does it snap back to `BallSpawnPoint`?

## Part 8: First tuning pass

If throwing feels weak:

- raise `releaseVelocityScale` on `FootballGrabInteractable`

If catching feels too sticky:

- raise `minimumCatchSpeed` on `FootballCatchZone`
- raise `catchLockoutSeconds` on `Football`

If catching feels too hard:

- enlarge the catch zone sphere collider slightly

## Part 9: Stop here

Do not build these yet:

- menus
- scoreboards
- AI defenders
- multiplayer
- cosmetics
- progression

The next milestone is only this:

`Throwing and catching the football feels good on Quest.`
