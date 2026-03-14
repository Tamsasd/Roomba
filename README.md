# AI-Powered Roomba Simulation

> A 3D simulation of an autonomous robot vacuum cleaner built in Unity.
> _This project was originally developed for the "Introduction to Reinforcement Learning" course at the University of Debrecen (2025/26), thus it may include Hungarian comments._

![GIF of the working agent](roomba.gif)

## Features

- **Autonomous Navigation:** The agent uses a trained neural network to navigate around obstacles and walls without getting stuck.
- **Raycast Perception:** The Roomba utilizes 3D Ray-Perception sensors to gather real-time spatial data about its surroundings (detecting walls, obstacles and dirt).
- **Custom Reward Logic:** Implemented a reward/penalty system that encourages efficient cleaning while penalizing unnecessary collisions or repeating the same paths.
- **Pre-trained Models Included:** The repository includes the fully trained `.onnx` model weights, so the simulation can be run immediately without retraining.

## Tech Stack

- **Language:** C#
- **Engine:** Unity 2022+
- **AI & Machine Learning:** Unity ML-Agents Toolkit, Neural Networks

## 📦 Dependencies

> To respect licensing agreements, third-party 3D models and textures are excluded from this repository.
> To run the simulation visually as intended, please download the **[Ultimate Interior Pack by Fries and Seagull](https://assetstore.unity.com/packages/3d/props/interior/ultimate-interior-furniture-pack-low-poly-household-kitchen-prop-316897)** and place it inside the `Assets/` directory before opening the scene.

## How to Run

1. Clone this repository.
2. Download and import the required environment asset pack.
3. Open the project in Unity.
4. Navigate to `Assets/Scenes/` and open the `Result` scene.
5. Press **Play** in the Unity Editor to watch the pre-trained Roomba agent autonomously clean the room!
   _(Note: To train a new model from scratch, you will need to set up the ML-Agents Python environment)._

## Future Improvements (TODO)

- Fine-tune the reward function for even better cleaning efficiency and faster room coverage.
- Implement an energy/battery mechanic where the agent must return to a charging dock.

## Acknowledgments

- Ultimate Interior Furniture Pack by Fries and Seagull: [link](https://assetstore.unity.com/packages/3d/props/interior/ultimate-interior-furniture-pack-low-poly-household-kitchen-prop-316897)
