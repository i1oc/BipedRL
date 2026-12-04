# UML diagrams

`BipedRL.drawio` holds every diagram, one page each. Open it in
[draw.io](https://app.diagrams.net/) and export each page to PDF or PNG into this folder.

| Page | Content |
|---|---|
| 1 Overview | Layers of the project and their dependencies |
| 2 Robot import (Editor) | URDF parser and robot builder (Factory) |
| 3 Robot | `RobotBody` facade, robot state and sensors (Facade, Decorator) |
| 4 Learning and training | Locomotion agent, reward terms, end conditions, velocity targets and training tools (Strategy, Observer, Command) |
| 5 Game | Game state machine, levels, AI opponent, score, input and UI (State, Strategy, Observer, Command) |
| 6 Game loop | State diagram of the game loop |

Classes marked «planned» are designed but not implemented yet.
