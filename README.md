# Escape the Ball — Reinforcement Learning in Unity

A reinforcement learning project in which an autonomous
agent learns to avoid incoming projectiles using Proximal
Policy Optimization (PPO) in a 3D Unity environment.

**Developer:** Sunderiya Uuganbayar

## Simulation Preview

![Unity reinforcement learning environment](docs/demo.png)

## Project Objective

Train an autonomous agent to maximize survival by
learning movement strategies in an environment with
randomly generated projectiles.

## Technologies

- Unity 2022.3.62f2
- C#
- Unity ML-Agents 2.0.2
- Python ML-Agents 0.28.0
- PyTorch 1.7.1
- Proximal Policy Optimization (PPO)
- ONNX model format

## Reinforcement Learning Environment

The agent moves horizontally while projectiles are
generated at random positions from opposite sides
of the environment.

### Observation Space

- Agent's horizontal position.
- Ray perception sensors.
- Seven rays per direction.
- Ray length of 30 Unity units.

### Action Space

A discrete action space with three possible actions:

| Action | Description |
|---|---|
| 0 | Move left |
| 1 | Remain stationary |
| 2 | Move right |

### Reward Function

| Event | Reward |
|---|---:|
| Surviving an action callback | +0.05 |
| Collision with a projectile | -1.0 |

A projectile collision terminates the episode.
The agent position and remaining projectiles are
reset for the next episode.

## Training Configuration

The supplied PPO configuration defines:

| Hyperparameter | Value |
|---|---:|
| Learning rate | 0.0001 |
| Batch size | 256 |
| Buffer size | 32,768 |
| Hidden layers | 3 |
| Hidden units per layer | 256 |
| Time horizon | 128 |
| Number of epochs | 3 |
| Discount factor | 0.9 |
| Configured maximum steps | 1,000,000 |
| Training device | CPU |

Individual experiment configurations are also included.

## Training Results

| Experiment | Recorded steps | Checkpoint reward |
|---|---:|---:|
| Test 1 | 248,648 | 18.5423 |
| Test 2 | 200,554 | 17.0214 |

The results are taken from the saved ML-Agents
training status logs.

Test 1 recorded a higher checkpoint reward than Test 2.
These results do not constitute an independent
evaluation or demonstrate convergence.

Both trained ONNX models are included in the repository.

## Project Structure

    Assets/
      MyAgent.cs
      WallSpawner.cs
      Materials/
      Prefab/
      Scenes/
        SampleScene.unity
      Training/
        EscapeTheBall.yaml
        results/
          test1/
          test2/
    Packages/
    ProjectSettings/

## Running the Project

1. Install Unity Hub.
2. Install Unity Editor 2022.3.62f2.
3. Clone or download this repository.
4. Open the project using Unity Hub.
5. Allow Unity to restore the required packages.
6. Open Assets/Scenes/SampleScene.unity.
7. Enter Play Mode to explore the environment.

The project includes exported ONNX models and
supports manual control through the horizontal
input axis when the agent uses heuristic mode.

## Main Components

- MyAgent.cs: observations, action selection, movement,
  reward allocation and episode management.
- WallSpawner.cs: randomized projectile generation,
  projectile movement and lifetime management.
- EscapeTheBall.yaml: PPO training configuration.

## Limitations and Future Improvements

- Evaluate trained agents using independent test episodes.
- Compare survival duration against a random-action baseline.
- Train using additional random seeds.
- Compare alternative network architectures and reward settings.
- Evaluate generalization to different projectile speeds.

## Author

Sunderiya Uuganbayar

Computer Science — University of Debrecen
