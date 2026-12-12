# RedX

A new mobile open-world driving game built from scratch in Unity. This repository is independent: no code, assets, scenes, or settings are copied from any previous project.

## Target
- Android first; Samsung Galaxy A34-class hardware.
- Lightweight URP-compatible rendering path (initial setup uses Unity built-in runtime APIs).
- Driving-focused vertical slice before expanding the world.

## Development status
This is the clean project foundation, not a finished game or playable APK yet.

## Planned milestones
1. Establish a reproducible Unity project and Android build pipeline.
2. Build a grounded test environment with terrain, roads, collision, and lighting.
3. Implement a vehicle controller with wheel physics, steering, braking, and mobile controls.
4. Add a stable chase camera and performance profiling on a real Android device.
5. Expand the environment into a streamed open world.

## Unity version
Unity 2022.3 LTS baseline. See `ProjectSettings/ProjectVersion.txt`.

## Important
A successful GitHub Actions run only verifies the checks that actually ran. It does not prove visual quality or frame rate on a phone.