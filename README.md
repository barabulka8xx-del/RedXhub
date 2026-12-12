# RedX

A new Android-first open-world driving game being built from scratch in Unity. This repository is independent: no code, assets, scenes, or settings are copied from any previous project.

## Current foundation
- Unity 2022.3 LTS project structure.
- First runtime driving environment with a large ground plane, long asphalt road, lane markings, rolling ridges, trees and roadside buildings.
- Original procedural GT car body mesh, glass, lighting details, alloy wheels and four WheelColliders with suspension.
- Rear-wheel-drive torque, steering, braking, speed limit and a smoothed chase camera.
- Android touch controls and a speed readout.

## Honest status
This is an early driving-slice foundation, **not a finished game and not a verified APK**. The environment and car are procedural in-engine geometry, not final high-detail imported models. The Unity project has not yet been compiled in Unity Editor or tested on a Samsung Galaxy A34. A successful source upload is not proof of runtime quality or phone performance.

## Target
- Android first; mid-range hardware such as Samsung Galaxy A34.
- Performance-conscious rendering and manageable scene complexity.
- Improve the car and world art before expanding into a large streamed open world.

## Next milestones
1. Compile and fix the project in Unity Editor.
2. Test wheel physics, camera and touch controls on Android.
3. Replace procedural art with polished, optimized original 3D assets.
4. Build a richer world with varied roads, terrain, vegetation and landmarks.
5. Profile frame rate and memory on the target phone.

See [Assets/RedX/README.md](Assets/RedX/README.md) for the first-slice details.