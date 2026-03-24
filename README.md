# Blue 42

Blue 42 is a standalone Unity VR game prototype for Meta Quest built around one core interaction: catching and throwing a football in a backyard-style 4-player play space.

The immediate goal is a tight prototype loop that feels good on-device:

- grab the ball
- throw naturally
- catch cleanly
- reset fast

This repository is intentionally focused on prototype speed and clean iteration, not production-scale systems.

## Overview

`Blue 42` is being built as a small-scope VR sports prototype first. The project starts with physical interaction feel, then expands into rules, feedback, and session structure only after the core loop is solid in-headset.

Current prototype priorities:

- Quest-ready Unity project setup
- URP + OpenXR + XR Interaction Toolkit baseline
- football grab / throw / catch / reset scripts
- one main playable field scene

## Prototype Pillars

- Physical first: if throwing and catching do not feel good, nothing else matters yet.
- Quest-native scope: optimize for standalone Quest hardware from day one.
- Small loop, fast testing: keep the scene simple and iterate in-headset often.
- Clean project structure: avoid prototype spaghetti that blocks later expansion.

## Tech Stack

- Unity 6.4
- Universal Render Pipeline (URP)
- OpenXR
- XR Interaction Toolkit
- Input System
- Android build target for Meta Quest

## Project Layout

```text
Blue42/
  Assets/
    Blue42/
      Art/
      Audio/
      Materials/
      Prefabs/
      Resources/
      Scenes/
      Scripts/
        Gameplay/
        Player/
        XR/
      Settings/
  Docs/
  Packages/
  ProjectSettings/
```

## Included So Far

- Starter gameplay scripts for football interaction
- Quest setup notes
- 2-week prototype plan
- scene assembly checklist for the first playable field

Key project docs:

- [Quest setup](Docs/QuestSetup.md)
- [2-week prototype plan](Docs/PrototypePlan.md)
- [Prototype field checklist](Docs/PrototypeFieldChecklist.md)

## Getting Started

### Requirements

- Unity 6.4
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK
- Meta Quest headset for real-device testing

### Open the Project

1. Open Unity Hub
2. Add this folder as an existing project
3. Open `Blue42`
4. Let Unity finish importing packages

### First Setup Pass

1. Switch the build target to `Android`
2. Enable `OpenXR` under XR Plug-in Management for Android
3. Confirm Input System is enabled
4. Open or create `PrototypeField.unity`
5. Wire the football prefab and hand catch zones

Use the field checklist for the exact scene assembly flow:

- [Prototype field checklist](Docs/PrototypeFieldChecklist.md)

## Current Gameplay Scripts

- `Football`
- `FootballGrabInteractable`
- `FootballCatchZone`
- `BallResetVolume`
- `PlayerHand`

These scripts are intentionally simple and are meant to support the first prototype loop, not final game architecture.

## Development Approach

The right order for this project is:

1. Prove the Quest pipeline
2. Make grab / throw / catch feel good
3. Build one short playable loop
4. Add feedback, score, and reset flow
5. Explore multiplayer only after local interaction is reliable

Not in scope yet:

- final visuals
- menus
- progression
- AI players
- online multiplayer production architecture

## Roadmap

Short-term:

- finish `PrototypeField` scene
- test throwing and catching on Quest
- tune ball physics and hand catch volumes
- add minimal score / round reset loop

Next:

- four-player rules pass
- feedback polish
- prototype multiplayer spike

## Status

Early prototype. Expect rapid iteration, changing scripts, and incomplete content.

## License

No license has been added yet. Add one before making the repository public if you want to define reuse permissions clearly.
