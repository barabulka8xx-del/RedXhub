# RedX driving slice

RedX is a Unity 2022.3 mobile driving prototype. The active test scene is generated at runtime by `RedXBootstrap`.

## Implemented prototype systems

- Procedural GT sports-car body with a tapered shell, cabin glazing, side-window framing, lighting details, splitter, diffuser and alloy-style wheels.
- Four WheelColliders, rear-wheel drive, suspension tuning, anti-roll forces, speed-sensitive steering, reverse engagement and basic rear-axle slip limiting.
- Smoothed chase camera with obstruction handling and stable orientation while reversing.
- Multi-touch Android controls with safe-area-aware placement, touch feedback, speed display and direction indicator.
- Tiled 10 km x 10 km rolling terrain, with shared world-space height sampling at tile borders.
- An 8.2 km procedurally curved highway, shared road-path geometry for terrain and roadside placement, combined centre-line marking mesh, roadside trees and buildings.
- Runtime tiled asphalt and grass textures, procedural sky, fog and directional sunlight.
- Mobile-oriented visual pass: warmer outdoor lighting, distance fog, restrained metallic response, and added fascia, lamp, skirt and mirror details on the generated vehicle.
- First urban-district pass: a denser roadside neighbourhood with varied building heights, generated glass facades, warm office windows, roof parapets, continuous sidewalks and modern street lighting. Geometry is batched per facade to limit draw calls. Four differently proportioned parked vehicle silhouettes add scale and visual variety; these are static props, not traffic AI.
- Fixed coastal terrain interpolation: the shoreline blend now correctly remaps world X through `InverseLerp` before `SmoothStep`, preventing the coast height from flattening distant terrain.
- Scenic route network: a mountain switchback road, a coastal road connected back to the highway at both ends, and a separate dirt off-road trail with wheel ruts. Terrain height shaping adds a highland massif and a flattened sandy coastline with ocean water.
- Two-way highway traffic: fourteen moving vehicles in opposing lanes, including passenger cars, an SUV, a van, a delivery truck, a semi truck with trailer and a city bus. Traffic vehicle meshes are combined by material to reduce renderer count.

## Known limitations — not a finished game

- Terrain is a static 5 x 5 tile grid, not a streamed world. The road is curved but remains a single fixed route; the environment still uses procedural low-detail assets.
- Vehicle and environment meshes are still generated primitives/procedural meshes, not high-detail imported production models. The visual pass adds secondary details but does not replace the base car with a production-grade asset.
- No traffic AI, missions, garage, vehicle selection, progression, audio system, weather, day/night cycle or minimap yet.
- No Unity Editor execution or Android build has been performed in this workflow. Compilation, runtime physics, touch behavior, visual quality and FPS on target phones remain unverified.
- Do not treat this repository state as a tested release.

## Mobile performance direction

Keep geometry, texture sizes, material count and physics costs controlled for mid-range Android hardware. Profile on a real device before increasing terrain resolution, effects or object density.
