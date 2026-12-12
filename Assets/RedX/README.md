# RedX driving slice

The scene is generated at runtime by `RedXBootstrap`. This is an early playable-scene foundation, not a finished open-world game.

## Current systems

- Tapered procedural GT body and a separate visual-detail pass for the cabin, glazing, front fascia, exhaust and rear diffuser.
- Four WheelColliders, rear-wheel drive, speed-sensitive steering, front/rear anti-roll force, aerodynamic downforce and a smoothed chase camera.
- Mobile brake control also selects reverse after the car slows; reverse is limited separately from forward speed.
- Chase-camera obstruction casts exclude the player's own vehicle layer.
- Multi-touch Android HUD reads each finger independently, so steering and accelerator/brake can be held at the same time.
- Continuous rolling terrain mesh with a flat corridor around the road.
- Runtime tiled asphalt and grass textures, procedural daytime sky, roadside rocks, shrubs and route-sign landmarks.
- Road, lane markings, roadside trees and a few simple buildings.

## Known limitations

- Vehicle and environment art are still procedural meshes and generated textures. They are not imported high-detail production assets.
- No traffic, missions, garage, progression, audio design or finished open-world streaming system yet.
- The Unity Editor has not been run in this workflow. Compilation, Android APK creation, touch behavior, vehicle physics and FPS on a physical Samsung A34 remain unverified.
- Treat this as an actively developed prototype, not a tested release.

The target remains mid-range Android hardware. Prefer restrained geometry, shared materials and low-cost effects.
