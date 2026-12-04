# Unity-Obi — WithoutVR

Interactive Unity interface using the **Obi cloth simulator**, developed for desktop cloth manipulation, simulator comparison, and reproducible experiments without requiring VR hardware.

Unity provides the **visualization and interaction layer**, while the cloth dynamics are computed directly by **Obi 6.4** inside Unity. The manipulation interface follows the same grasping principle used in the corresponding [Unity-Clothilde](https://github.com/nayak2358/unity_clothilde) implementation, allowing equivalent cloth-manipulation experiments to be performed with the two simulators.

## Desktop interaction

The `WithoutVR` branch provides a desktop interface for manipulating the Obi cloth without requiring a VR system.

A virtual gripper can be translated and rotated using keyboard commands. The gripper contains a finite grasping region. When grasping is activated, the cloth particles associated with vertices, material-grid edges, and quadrilateral regions intersecting this volume are selected.

The selected particles are temporarily treated as kinematically controlled particles and follow the virtual gripper motion during the Obi simulation. Their displacement is interpolated over the Obi solver substeps rather than imposed instantaneously.

The grasp also includes a gradual squeezing operation that moves the selected particles toward the closing direction of the virtual jaws. When the cloth is released, the particles recover their original dynamic properties and continue evolving according to the Obi simulation.

This branch is particularly useful for controlled experiments, parameter studies, debugging, and direct comparisons with the corresponding Clothilde simulations.

## Requirements

- Unity **2022.3.19f1**
- Unity Hub
- Obi **6.4**
- Git
- Git LFS recommended for large binary assets

VR hardware is **not required** for this branch.

## Installation

### 1. Clone the repository

```bash
git clone https://github.com/nayak2358/unity_obi.git
cd unity_obi
git switch WithoutVR
```

Open the project with **Unity Hub** using Unity `2022.3.19f1`.

### 2. Obi

The project contains the Obi installation and the cloth blueprints used by the scenes.

The current implementation uses **Obi 6.4**. When the project is opened for the first time, allow Unity to import the assets and compile the Obi scripts before opening or running a scene.

### 3. Run an experiment

The desktop experimental scenes are located under:

```text
Assets/Scenes/Experiments/
```

They include experiments for cloth stretching, shearing, table interaction, and gripper testing.

Additional calibration scenes are available under:

```text
Assets/Scenes/Calibration/
```

Open the required scene and enter Play mode.

## Cloth manipulation

The virtual gripper interacts directly with the Obi particles rather than applying forces to the rendered cloth surface.

For each grasp:

1. particles associated with the grasping region are identified;
2. their original dynamic properties are stored;
3. the selected particles are temporarily made kinematic;
4. their target positions are determined from the virtual gripper pose;
5. the motion is interpolated over the Obi simulation substeps;
6. the original particle properties are restored upon release.

The particle selection also considers material-grid edge midpoints and quadrilateral centers in addition to the cloth particles themselves. This makes the grasp less dependent on the precise location of individual particles and provides a manipulation mechanism comparable to that used by Unity-Clothilde.

## Experiments

The `WithoutVR` branch currently contains desktop scenes for, among others:

- static stretching,
- edge shearing,
- cloth sliding on a table,
- virtual-gripper manipulation,
- parameter calibration,
- self-collision evaluation.

These scenes are intended for controlled evaluation of Obi and comparison with the corresponding Clothilde experiments.

## Data recording

Simulation results can be recorded for later analysis and comparison with Clothilde.

Depending on the experiment, recorded data can include:

- cloth particle positions,
- timestamps,
- virtual gripper pose,
- grasp state,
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
