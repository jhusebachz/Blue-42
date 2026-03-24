# Blue 42 2-Week Prototype Plan

This plan is aimed at one playable Quest prototype in 10 working days. The goal is not full multiplayer production quality. The goal is a strong physical catch loop with enough structure to judge whether the game is fun.

Guiding rule:

- Build one satisfying VR interaction first and expand outward from that

## Week 1

### Day 1: Project setup

- Create or open the Unity 6.4 URP project
- Switch to Android and enable OpenXR
- Add XR Origin
- Install Meta Quest Developer Hub
- Verify Quest build launches in headset

Exit criteria:

- Empty VR scene runs on Quest at stable framerate

### Day 2: Ball interaction baseline

- Create football prefab
- Add grab interaction
- Tune rigidbody and throw settings
- Add visible reset spawn point
- Commit once the throw loop works

Exit criteria:

- Ball can be picked up and thrown with believable arc

### Day 3: Catch prototype

- Add left and right hand catch trigger volumes
- Auto-catch loose ball on valid hand contact
- Add catch cooldown so re-grabs do not feel sticky
- Test both in headset and in simulator

Exit criteria:

- One player can self-toss and catch reliably

### Day 4: Field and game loop shell

- Build simple backyard scene
- Add four spawn positions
- Add reset volume under map
- Add out-of-bounds and quick reset flow

Exit criteria:

- The scene supports repeated throw/catch/reset loops without editor fixes

### Day 5: Pass readability

- Tune throw velocity scale
- Add catch feedback: sound, haptic pulse, brief highlight
- Add obvious ball ownership state

Exit criteria:

- Testers can tell when a catch succeeded and when the ball is loose

## Week 2

### Day 6: Four-player design pass

- Define player spacing for backyard scale
- Block basic routes and passing lanes
- Decide whether players rotate on catch or on score

Exit criteria:

- Core rules fit a 4-player social session

### Day 7: Prototype scoring

- Add simple completion or touchdown rule
- Add reset to scrimmage
- Add minimal wrist or world-space scoreboard

Exit criteria:

- A short round can start, score, and reset

### Day 8: Multiplayer spike

- Choose transport stack only after the local throw/catch loop feels good
- Prototype synchronized ball ownership and throw release
- Focus on one host/client path first

Exit criteria:

- Two devices can share ball state at basic level

### Day 9: Device performance

- Profile Quest build
- Reduce draw calls and shadows
- Lower physics overhead if needed

Exit criteria:

- Prototype remains comfortable on headset during repeated play

### Day 10: Playtest and cut list

- Run short headset playtests
- Note missed catches, comfort issues, rule confusion
- Cut everything that does not strengthen catch football

Exit criteria:

- Decide whether to continue into a production prototype

## Prototype scope guardrails

- Controllers first, no hand tracking yet
- Local interaction first, multiplayer second
- One backyard map only
- One football only
- One main gameplay scene only
- No cosmetics, progression, or menus beyond what is needed to test the loop
- Keep shaders, lighting, and scene complexity simple for Quest
- Avoid full-body physics, large worlds, and feature-heavy architecture early
