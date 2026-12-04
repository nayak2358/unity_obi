# Unity-Obi

Interactive Unity interface using the **Obi cloth simulator**, developed for virtual-reality cloth manipulation, simulator comparison, and trajectory collection.

Unity provides the **visualization and interaction layer**, while the cloth dynamics are computed directly by **Obi 6.4** inside Unity. The manipulation interface follows the same grasping principle used in the corresponding [Unity-Clothilde](https://github.com/nayak2358/unity_clothilde) implementation, allowing equivalent cloth-manipulation experiments to be performed with the two simulators.

## Repository structure

The repository contains two main branches:

- **`main`** — VR implementation using SteamVR-controlled virtual grippers
- **`WithoutVR`** — desktop implementation using a keyboard-controlled virtual gripper

Both branches use the same underlying Obi cloth model. The main difference is how the gripper pose is generated.

## VR interaction

The `main` branch contains the VR implementation.

Two SteamVR controllers provide independently tracked six-degree-of-freedom virtual grippers. Each gripper contains a finite grasping region. When grasping is activated, the cloth particles associated with vertices, material-grid edges, and quadrilateral regions intersecting this volume are selected.

The selected particles are temporarily treated as kinematically controlled particles and follow the tracked gripper motion during the Obi simulation. Their motion is interpolated over the Obi solver substeps rather than imposed as a single instantaneous displacement.

The grasp also includes a gradual squeezing operation that moves the selected particles toward the closing direction of the virtual jaws. When the gripper is released, the particles recover their original dynamic properties and continue evolving according to the Obi cloth simulation.

Because the two grippers operate independently, the interface supports bimanual manipulation such as lifting, stretching, folding, and repositioning the cloth.

## Requirements

- Unity **2022.3.19f1**
- Unity Hub
- Obi **6.4**
- SteamVR
- Git
- Git LFS recommended for large binary assets

## Installation

### 1. Clone the repository

```bash
git clone https://github.com/nayak2358/unity_obi.git
cd unity_obi
git switch main
```

Open the project with **Unity Hub** using Unity `2022.3.19f1`.

### 2. Obi

The project contains the Obi installation and the cloth blueprints used by the scenes.

The current implementation uses **Obi 6.4**. When the project is opened for the first time, allow Unity to import the assets and compile the Obi scripts before opening or running a scene.

### 3. Configure SteamVR

Install and start **SteamVR**.

The Unity project contains the SteamVR/OpenVR assets used by the VR interface. Verify that the headset and both controllers are detected correctly before entering Play mode.

The VR grippers should be associated with the left and right tracked controllers and connected to the same Obi cloth actor.

### 4. Run an experiment

The experimental scenes are located under:

```text
Assets/Scenes/
```

The current VR manipulation experiments are contained in:

```text
Assets/Scenes/Experiments/
```

Open the required scene and enter Play mode.

## Cloth manipulation

The gripper interacts directly with the Obi particles rather than applying forces to the rendered cloth surface.

For each grasp:

1. particles associated with the grasping region are identified;
2. their original dynamic properties are stored;
3. the selected particles are temporarily made kinematic;
4. their target positions are updated from the tracked gripper pose;
5. the motion is interpolated over the Obi simulation substeps;
6. the original particle properties are restored upon release.

This provides a manipulation interface comparable to the Unity-Clothilde implementation while retaining Obi's native particle-based cloth dynamics.

## Data recording

Manipulation experiments can be recorded for later analysis and comparison with Clothilde.

Depending on the experiment, recorded data can include:

- cloth particle positions,
- timestamps,
- left and right gripper poses,
- gripper opening states,
- simulation and solver parameters.

Generated experiment data should normally remain outside version control or inside a dedicated ignored output directory.

## Development notes

Keep Unity `.meta` files under version control. They contain the GUIDs used by Unity to maintain references between scenes, prefabs, cloth blueprints, scripts, materials, and other assets.

Generated Unity directories such as the following should not be committed:

```text
Library/
Temp/
Logs/
Build/
Builds/
UserSettings/
```

Large simulation recordings and generated experiment data should also be kept outside the source repository whenever possible.
