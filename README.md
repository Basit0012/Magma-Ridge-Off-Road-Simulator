# Magma Ridge

A 3D off-road driving game made in Unity 6. You drive a 4x4 around a checkpoint circuit in a volcanic valley and try not to end up in the lava.

[![Driving through a gate, across the lava and over a ramp](docs/magma-ridge.gif)](docs/magma-ridge-gameplay.mp4)

**[Watch the gameplay video](docs/magma-ridge-gameplay.mp4)** (1 minute, with sound). It shows one full lap, driven by a script that presses the normal game keys.

**Unity 6 (6000.3.10f1) · C# · Universal Render Pipeline · Input System**

## How it plays

- You start in front of the start arch and head straight into the canyon.
- Seven checkpoint gates mark the route. The HUD shows your progress, speed and vehicle health.
- The canyon section has a lava lake. Touching it drains the vehicle's health and triggers a warning.
- If you roll over or get stuck, press R to go back to your last checkpoint.

| Lava canyon | HUD and checkpoints |
| :---: | :---: |
| ![Lava lake in the canyon](Assets/Screenshots/02_Volcanic_Hazard_Basin.png) | ![Speed, health and checkpoint HUD](Assets/Screenshots/05_Gameplay_HUD_View.png) |

| Vehicle | Watchtower |
| :---: | :---: |
| ![Military 4x4](Assets/Screenshots/03_Military_Jeep_CloseUp.png) | ![Watchtower among trees](Assets/Screenshots/08_Watchtower_Legs_Ladder.png) |

## Controls

| Key | Action |
| --- | --- |
| W / Up | Accelerate |
| S / Down | Reverse |
| A, D / Left, Right | Steer |
| Space | Handbrake |
| R | Return to the last checkpoint |
| Esc | Pause |

## How it works

All gameplay scripts are in [`Assets/GameEnvironment/Scripts`](Assets/GameEnvironment/Scripts).

| Script | What it does |
| --- | --- |
| [`OffRoadVehicleController`](Assets/GameEnvironment/Scripts/OffRoadVehicleController.cs) | Four-wheel drive using a Rigidbody and four WheelColliders, with a lowered center of mass so the vehicle is harder to roll |
| [`VehicleIntroController`](Assets/GameEnvironment/Scripts/VehicleIntroController.cs), [`SplineRoute`](Assets/GameEnvironment/Scripts/SplineRoute.cs) | An optional intro drive along a spline, using raycasts to keep the vehicle on the ground. It is switched off in the current scene |
| [`CheckpointSystem`](Assets/GameEnvironment/Scripts/CheckpointSystem.cs) | Tracks progress around the circuit and handles recovery |
| [`LavaHazard`](Assets/GameEnvironment/Scripts/LavaHazard.cs) | Raises damage and warning events that the UI listens to |
| [`UIManager`](Assets/GameEnvironment/Scripts/UIManager.cs) | Speed, health, checkpoint banner, lava warning and pause menu |
| [`OffRoadCameraFollow`](Assets/GameEnvironment/Scripts/OffRoadCameraFollow.cs) | Chase camera |
| [`EngineAudioController`](Assets/GameEnvironment/Scripts/EngineAudioController.cs) | Raises engine pitch with speed |

## Run it

1. Install [Git LFS](https://git-lfs.com), then clone the project:
   ```bash
   git lfs install
   git clone https://github.com/Basit0012/Magma-Ridge-Off-Road-Simulator.git
   ```
2. Open the folder in Unity Hub with Unity **6000.3.10f1**.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Known limits

- There is no lap timer or finish screen yet, and nothing happens when health reaches zero.
- A gate can be skipped, because any later gate counts as progress.
- There is no downloadable build yet.

## Credits

Designed and built by [Md Abdul Basit](https://github.com/Basit0012) as a university project, with AI coding assistance.

The vehicle, trees, particle effects and some props come from the Unity Asset Store packages Military Combat Vehicle, Tree9, Vefects and Sector Warzone. They belong to their creators.

## More games by me

- [The Endless Hallway](https://github.com/Basit0012/Game/tree/feat/production-vertical-slice): first-person horror with a stalking enemy
- [Relic Dash](https://github.com/Basit0012/Game-Navmesh): collect relics while avoiding a NavMesh enemy

## Contact

I am open to Unity internships and junior roles, remote or on-site: [LinkedIn](https://www.linkedin.com/in/md-abdul-basit18/) · [Email](mailto:basitworks144@gmail.com)
