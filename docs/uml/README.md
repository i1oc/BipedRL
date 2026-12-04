# UML diagrams

`BipedRL.drawio` holds every diagram, one page each. Open it in
[draw.io](https://app.diagrams.net/) and export each page to PDF or PNG into this folder.
Why each relation is a composition, an aggregation or a dependency is explained in
[Justification.md](Justification.md).

| Page | Content |
|---|---|
| 1 Robot import (Editor) | URDF parser and robot builder (Factory) |
| 2 Robot | `RobotBody` facade, robot state and sensors (Facade, Decorator) |
| 3 Learning and training | Locomotion agent, reward terms, end conditions, velocity targets and training tools (Strategy, Observer, Command) |
| 4 Game (planned) | Game state machine, levels, AI opponent, score, input and UI (State, Strategy, Observer, Command) |
| 5 Game loop | State diagram of the game loop |

## Notation

The class diagrams follow the course conventions:

- Three compartments: name (with a stereotype such as `<<interface>>`, `<<static>>`,
  `<<struct>>`, `<<enumeration>>`, `<<MonoBehaviour>>` or `<<ScriptableObject>>`),
  attributes and operations. Abstract classes and operations are in italics.
- Members use C# types and visibility: `+` public, `-` private, `#` protected.
  Properties show their accessors (`{get; private set}`); `{readOnly}`, `{virtual}`,
  `{override}` and `{abstract}` mark the rest. Static members are underlined.
- A field drawn as a relation is not repeated inside the box. Each relation shows the
  multiplicity and the role (field name) at the end of the part.
- Inheritance: solid line with a hollow triangle. Interface realization: dashed line
  with a hollow triangle. Composition: filled diamond on the whole. Aggregation: hollow
  diamond on the whole. Dependency: dashed arrow with `<<use>>` or `<<create>>`.
- Notes name the design pattern each group of classes applies.
- Classes from Unity and ML-Agents (`ArticulationBody`, `Agent`) appear only where our
  classes use them. Classes on page 4 are designed but not implemented yet.
