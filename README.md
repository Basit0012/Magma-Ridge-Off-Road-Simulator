# 🌋 Magma Ridge: Off-Road Simulator
### *3D Off-Road Driving Simulation & Volcanic Hazard Circuit*

[![Unity Version](https://img.shields.io/badge/Unity-6000.3.10f1%20(Unity%206)-black?logo=unity&logoColor=white)](https://unity.com/)
[![Render Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP%2017+-blue?logo=unity)](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest)
[![Language](https://img.shields.io/badge/Language-C%23%2012%20%2F%20.NET%20Standard%202.1-purple?logo=csharp)](https://learn.microsoft.com/dotnet/csharp/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20PC%20(DirectX%2012%20%2F%20Vulkan)-lightgrey?logo=windows)](https://www.microsoft.com/windows)
[![Performance](https://img.shields.io/badge/Target%20FPS-60%2B%20FPS%20(Lab%20PC%20Optimized)-brightgreen)](#-performance--optimization)
[![Status](https://img.shields.io/badge/Status-Completed%20%26%20Verified-success)](#-full-scene-verification-audit)

---

## 📸 Gameplay Preview

![Start Line & Gantry](Assets/Screenshots/15_Final_Gantry_And_Paddock.png)
*Player driving cockpit view looking out from the team paddock toward the Start/Finish Gantry and canyon pass.*

---

## 📖 Table of Contents
- [Overview](#-overview)
- [Core Gameplay Mechanics](#-core-gameplay-mechanics)
- [Key Modules & Technical Architecture](#-key-modules--technical-architecture)
  - [1. Vehicle Dynamics & 4WD Physics](#1-vehicle-dynamics--4wd-physics)
  - [2. Cinematic Spline Intro Sequence](#2-cinematic-spline-intro-sequence)
  - [3. Volcanic Hazard Area & Geothermal Systems](#3-volcanic-hazard-area--geothermal-systems)
  - [4. 3D Terrain & Realistic Tree 9 Environment](#4-3d-terrain--realistic-tree-9-environment)
  - [5. Grounded Environmental Props & Infrastructure](#5-grounded-environmental-props--infrastructure)
  - [6. Screen-Space HUD & Interactive Systems](#6-screen-space-hud--interactive-systems)
- [Controls Reference](#-controls-reference)
- [Performance & Optimization](#-performance--optimization)
- [Full-Scene Verification Audit](#-full-scene-verification-audit)
- [Visual Showcase Gallery](#-visual-showcase-gallery)
- [Project Directory Structure](#-project-directory-structure)
- [Getting Started](#-getting-started)

---

## 🌟 Overview

**Magma Ridge: Off-Road Simulator** is a high-performance 3D off-road time-trial driving simulation built in **Unity 6** using the **Universal Render Pipeline (URP)**. Set inside a rugged 350m × 350m alpine-volcanic landscape, players pilot a 4WD military combat vehicle through challenging dirt tracks, mountain switchbacks, suspension moguls, and high-speed wooden stunt jump crests. 

The highlight of the circuit is a sunken geothermal canyon featuring an active molten lava lake that inflicts continuous thermal hull damage, surrounded by atmospheric lighting, flipbook particle VFX, and weathered biohazard obstacles.

---

## 🎮 Core Gameplay Mechanics

1. **Automated Intro Fly-Through**: Seamless Catmull-Rom cubic spline camera sequence rolling out from the paddock bay, past the team service tent, and crossing under the checkered gantry with interactive skip functionality (`[SPACE]` / `[ENTER]`).
2. **Physics-Driven 4WD Handling**: True independent spring-damper suspension using 4 `WheelCollider` instances with torque distribution, Ackermann steering attenuation, and an anti-roll bar stabilization system.
3. **Sequential Checkpoint Circuit**: 7 arch gates requiring strict sequential clearance to complete laps and prevent shortcut exploits.
4. **Thermal Hazard Avoidance**: Deep canyon basin where driving into the lava lake inflicts 30 HP/s damage, triggering red HUD alarms and particle bursts.
5. **Instant Recovery System**: Pressing `[R]` instantly teleports the vehicle upright to the last passed checkpoint with zeroed inertia.

---

## 🛠️ Key Modules & Technical Architecture

### 1. Vehicle Dynamics & 4WD Physics
*Script: [`Assets/GameEnvironment/Scripts/OffRoadVehicleController.cs`](Assets/GameEnvironment/Scripts/OffRoadVehicleController.cs)*
- **Drive System**: Full-time 4-Wheel Drive (4WD) distributing 1800 N·m motor torque across front and rear axles.
- **Suspension Tuning**:
  - Spring Stiffness: `35,000 N/m`
  - Damper: `3,500 N·s/m`
  - Suspension Travel: `0.22m`
  - Wheel Radius: `0.30m`
  - Curb Weight: `1450 kg`
- **Center of Mass (COM)**: Script-lowered by `-0.45m` along the Y-axis to prevent unrealistic vehicle rollovers.
- **Dynamic Anti-Roll Bars**: Calculates suspension compression differences across each axle ($F = (travel_L - travel_R) \times stiffness$) and applies inverse downward forces to eliminate body roll on sharp turns.
- **Braking**: 3000 N·m footbrake torque; 5000 N·m rear-wheel handbrake torque for controlled powerslides and dirt drifts.

### 2. Cinematic Spline Intro Sequence
*Scripts: [`Assets/GameEnvironment/Scripts/VehicleIntroController.cs`](Assets/GameEnvironment/Scripts/VehicleIntroController.cs) & [`SplineRoute.cs`](Assets/GameEnvironment/Scripts/SplineRoute.cs)*
- **Mathematical Spline**: Catmull-Rom cubic Hermite spline evaluating 6 strategic waypoints through the paddock and start grid.
- **Terrain Raycast Alignment**: Downward raycasts dynamically conform vehicle pitch and roll to the exact terrain slope throughout the fly-through.
- **Kinematic Handover**: Rigidbody kinematics are disabled upon completion ($t = 1.0$) and forward momentum (`~28 km/h` / $8\text{ m/s}$) is seamlessly transferred to direct player control.
- **Skip Support**: Instant bypass via `[SPACE]` or `[ENTER]`.

### 3. Volcanic Hazard Area & Geothermal Systems
*Scripts: [`Assets/GameEnvironment/Scripts/LavaHazard.cs`](Assets/GameEnvironment/Scripts/LavaHazard.cs), [`LavaSurfaceAnimator.cs`](Assets/GameEnvironment/Scripts/LavaSurfaceAnimator.cs), [`GlowObject.cs`](Assets/GameEnvironment/Scripts/GlowObject.cs)*
- **Magma Basin & Lake**: Sunken elliptical depression at `(180, 4.4, 52)` with normal-scrolling PBR magma textures and glowing HDR fissures.
- **17 Vefects Flipbook Particle Systems**: Fire plumes, impact sparks, and thermal vapor clouds, all migrated to `Universal Render Pipeline/Particles/Unlit` (zero magenta/pink shader errors).
- **Damage Trigger Volume**: Applies 30 HP/sec contact damage and triggers audio-visual alarms.
- **Atmospheric Lighting**: 3 shadowless point lights (`Color(1.0, 0.42, 0.08)`) casting orange illumination across the canyon cliffs.
- **Volcanic Glow Spires**: Flanking spires pulsating with synchronized amber point lights via sinusoidal emissive shaders.

### 4. 3D Terrain & Realistic Tree 9 Environment
- **Sculpted 3D Terrain**: 350m × 350m × 65m featuring outer mountain perimeter barriers, central observation knoll, sunken canyon, highland plateau, and suspension mogul dunes.
- **4 Procedural PBR Layers**: Dirt Track (10–12m wide), Lush Grass (< 22° slopes), Cliff Rock (> 22° slopes), and Sand/Gravel runoff shoulders.
- **104 Realistic Tree 9 [Rainbow Tree] Instances**:
  - Replaced all 32 placeholder basic trees with high-detail Tree 9 assets.
  - Native URP Lit materials (`bark14.mat` and two-sided alpha-clipped `Tree9_leafs.mat`).
  - Anchored at `y = terrainH - 0.15m` with organic slope normal tilt (max 8°), 360° yaw randomization, and 0.60x–0.85x scale variation.
  - Enforced minimum **>= 14.50m clearance** from the track centerline and **> 46m** from the intro spline.
  - Single capsule trunk colliders (`radius=0.5, height=8.0`) for optimal performance.

### 5. Grounded Environmental Props & Infrastructure
- **Observation Watchtower**: Extended 4 timber cylinder legs into the hillside soil (`ground_y - 0.40m`), anchored with 4 heavy concrete foundation footers (`0.95m × 0.70m × 0.95m`) and a 16-rung wooden access ladder.
- **Start / Finish Gantry**: Corrected cube-scaling factors, grounded both pillars 35cm, aligned top truss crossbeam and checkered banner, and embedded starting grid line flush on the track.
- **Pit Area / Paddock**: Relocated to South Apron at `(50, 80)` (**10.17m clear of Intro Spline**), featuring 4 grounded canopy poles, 6 red fuel drums (2cm embed), and 5 stacked supply crates.
- **Natural Props**: 11 boulders grounded with 20cm soil embedment (**>= 12.05m road clearance**); 3 fallen logs calculated along 3D surface gradient endpoints with 10cm soil embedment.
- **Course Safety Infrastructure**: 7 Checkpoint arch gates, 2 stunt jump ramps with flush entry lips, 92 alternating red/white safety tire barriers, and 6 direction chevron signs.

### 6. Screen-Space HUD & Interactive Systems
*Scripts: [`Assets/GameEnvironment/Scripts/UIManager.cs`](Assets/GameEnvironment/Scripts/UIManager.cs) & [`EngineAudioController.cs`](Assets/GameEnvironment/Scripts/EngineAudioController.cs)*
- **Live Digital Speedometer**: Real-time KM/H readout computed from Rigidbody velocity.
- **Vehicle Integrity Gauge**: Dynamic health slider with smooth color gradient (Green $\to$ Amber $\to$ Critical Red).
- **Dynamic Alerts**: Animated central banner on gate passage (`CHECKPOINT X CLEARED!`) and flashing red thermal warning banner.
- **Audio Architecture**: Pitch-modulated engine audio (0.8x to 2.2x pitch scaling based on speed/RPM) and 3D spatial boiling lava fire ambience.

---

## ⌨️ Controls Reference

| Key / Input | Action | In-Game Effect |
| :---: | :---: | :--- |
| <kbd>W</kbd> / <kbd>▲</kbd> | **Throttle** | Accelerates 4WD vehicle via motor torque |
| <kbd>S</kbd> / <kbd>▼</kbd> | **Brake / Reverse** | Applies 3000 N·m brake torque; engages reverse gear when stopped |
| <kbd>A</kbd> / <kbd>◄</kbd> | **Steer Left** | Smooth Ackermann front wheel steering |
| <kbd>D</kbd> / <kbd>►</kbd> | **Steer Right** | Smooth Ackermann front wheel steering |
| <kbd>SPACE</kbd> | **Handbrake** | Locks rear wheels for powerslides and dirt drifting |
| <kbd>R</kbd> | **Instant Recovery** | Teleports vehicle upright to last cleared checkpoint with zero inertia |
| <kbd>SPACE</kbd> / <kbd>ENTER</kbd> | **Skip Intro** | Bypasses cinematic fly-through and starts driving immediately |
| <kbd>ESC</kbd> | **Pause Menu** | Toggles pause overlay and volume sliders |

---

## ⚡ Performance & Optimization

Engineered to deliver a stable **60+ FPS** on standard university lab PCs (e.g., Intel Core i5 / GTX 1650 / 8GB RAM):

- **GPU Instancing**: Enabled `enableInstancing = true` across **all 22 environment materials** (bark, foliage, rocks, timber, tires, metals, barrels, particles).
- **Static Batching & Occlusion Culling**: **385 static GameObjects** marked with `BatchingStatic`, `OccludeeStatic`, `OccluderStatic`, and `ReflectionProbeStatic`.
- **Collider Optimization**:
  - Replaced expensive `MeshCollider`s on hazard barrels with lightweight `CapsuleCollider(radius=0.45, height=1.3)`.
  - Replaced complex tree mesh colliders with single capsule trunk colliders (`radius=0.5, height=8.0`).
  - Flagged all boulder mesh colliders as `convex = true` for $O(1)$ physics resolution.
- **URP Shadow Distance Capping**: Configured `UniversalRenderPipelineAsset.shadowDistance = 65f` with 4 cascades, eliminating shadow pass draw calls on distant vegetation. Point lights use `shadows = None`.
- **Particle Memory Limits**: Capped `maxParticles = 200` per system on all 17 volcanic particle systems.
- **Shader Integrity**: 100% native URP Lit and URP Particles Unlit. **Zero missing or error shaders** (`Hidden/InternalErrorShader`).

---

## 📊 Full-Scene Verification Audit

```
================================================================================
                    FULL-SCENE AUDIT & VERIFICATION METRICS
================================================================================
Active Scene:                     Assets/Scenes/SampleScene.unity (Saved & Clean)
Render Pipeline:                  Universal Render Pipeline (URP 17+ on Unity 6)
Target Performance:               60+ FPS Stable

[VEGETATION AUDIT]
Total Realistic Tree 9 Instances: 104
  - Floating Trees (> 0.05m):     0
  - Buried Trees (< -0.35m):      0
  - Minimum Road Clearance:       14.50m (RealisticTree9_100)
  - Minimum Spline Clearance:     46.57m
  - Materials:                    Universal Render Pipeline/Lit (Instancing: ON)

[PROPS & INFRASTRUCTURE AUDIT]
Total Boulders & Logs:            14
  - Floating Props:               0
  - Buried Props:                 0
  - Minimum Road Clearance:       12.05m (Fallen_Log_0)
Watchtower Floating Legs:         0 (4 extended legs + 4 stone footers + 16-rung ladder)
Start / Finish Gantry:            Pillars grounded 35cm; crossbeam & banner aligned
Pit Area / Paddock:               Relocated to South Apron (10.17m clear of Intro Spline)
Volcanic Hazard Props:            Relocated from 70° cliffs to 1.4°–9.2° canyon floor
Course Infrastructure:            7 Checkpoint arches + 2 flush stunt ramps grounded

[RENDERING & MATERIALS AUDIT]
Total Environment Renderers:      337
Missing / Error Shaders:          0
Materials with GPU Instancing:    22 / 22 (100%)
Static Batched GameObjects:       385
Real-time Shadow Distance:        65.0 meters (4 cascades)
Active Real-Time Lights:          10 (1 Directional with soft shadows, 9 point lights shadowless)
================================================================================
```

---

## 🖼️ Visual Showcase Gallery

| Observation Watchtower (Hill Knoll) | Eastern Forest Grove (Rolling Hills) |
| :---: | :---: |
| ![Watchtower](Assets/Screenshots/08_Watchtower_Legs_Ladder.png) | ![Eastern Grove](Assets/Screenshots/10_Eastern_Tree_Grove.png) |
| *Anchored legs, stone footers & 16-rung ladder* | *Realistic Tree 9 foliage aligned to hill slopes* |

| Cleaned Canyon Road (100% Clear Corridor) | Volcanic Hazard Basin (Grounded Barrels) |
| :---: | :---: |
| ![Canyon Road](Assets/Screenshots/17_Canyon_Road_Cleaned.png) | ![Lava Hazard](Assets/Screenshots/18_Lava_Hazard_Grounded_View.png) |
| *Unobstructed driving line with warning signs* | *Weathered PBR biohazard barrels on canyon floor* |

| Slope-Aligned Fallen Forest Log | Team Paddock & Service Bay (South Apron) |
| :---: | :---: |
| ![Fallen Log](Assets/Screenshots/19_Fallen_Log_Grounded_Detail.png) | ![Pit Area](Assets/Screenshots/20_Pit_Area_Paddock_Detail.png) |
| *Embedded 10cm following surface gradient* | *Canopy tent, red fuel drums & stacked supply crates* |

| 4WD Military Combat Vehicle | Full Circuit Panoramic Overview |
| :---: | :---: |
| ![Military Jeep](Assets/Screenshots/03_Military_Jeep_CloseUp.png) | ![Circuit Overview](Assets/Screenshots/11_Panoramic_Circuit_Overview.png) |
| *PBR combat textures, wheels & suspension* | *High-altitude overview of 350m circuit* |

---

## 📁 Project Directory Structure

```
CA-1/
├── Assets/
│   ├── GameEnvironment/
│   │   ├── Materials/          # PBR terrain, tire, wood, rock, and lava materials
│   │   ├── Prefabs/            # Checkpoint arches, ramps, gantry, and prop prefabs
│   │   ├── Scripts/            # All 11 game logic and controller C# scripts
│   │   └── TerrainData/        # 350m x 350m sculpted terrain heightmap & layers
│   ├── Military Combat Vehicle/# 4WD vehicle model, textures, and wheel colliders
│   ├── Scenes/
│   │   └── SampleScene.unity   # Primary simulation scene
│   ├── Screenshots/            # High-resolution verification captures
│   ├── Sector Warzone/         # Industrial props, crates, and barriers
│   ├── Settings/               # URP asset, pipeline settings, and quality presets
│   ├── Tree9/                  # Realistic Tree 9 [Rainbow Tree] prefabs & shaders
│   └── Vefects/                # URP flipbook particle systems (fire, sparks, vapor)
├── Packages/                   # Package manifests and dependencies
├── ProjectSettings/            # Physics, Tag/Layer, Input, and Graphics settings
├── .gitignore                  # Git ignore rules for Unity
└── README.md                   # Project documentation (this file)
```

---

## 🚀 Getting Started

### Prerequisites
- **Unity Hub**: Version 3.8.0 or newer.
- **Unity Editor**: `Unity 6 (6000.3.10f1)` with Universal Render Pipeline (URP).
- **Git LFS**: Installed and initialized (`git lfs install`).

### Installation & Launch
1. **Clone the Repository**:
   ```bash
   git clone https://github.com/Basit0012/Magma-Ridge-Off-Road-Simulator.git
   cd Magma-Ridge-Off-Road-Simulator
   git lfs pull
   ```
2. **Open in Unity Hub**:
   - Launch **Unity Hub**, click **Add**, and select the cloned project folder.
   - Ensure the editor version is set to **Unity 6000.3.10f1**.
3. **Open the Simulation Scene**:
   - In the Project window, navigate to `Assets/Scenes/SampleScene.unity` and double-click to open.
4. **Play the Game**:
   - Click the **Play** button (<kbd>▶</kbd>) at the top of the Unity Editor.
   - Enjoy the automated cinematic fly-through (or press <kbd>SPACE</kbd> / <kbd>ENTER</kbd> to skip), and drive the 4WD combat vehicle through the volcanic circuit!

---

### 📄 License & Credits
Developed as part of the **Continuous Assessment 1 (CA-1)** off-road simulation coursework. All custom scripts and level designs are provided for educational and portfolio demonstration. Assets from Unity Asset Store packages (`Tree9`, `Military Combat Vehicle`, `Vefects`, `Sector Warzone`) are property of their respective creators.
