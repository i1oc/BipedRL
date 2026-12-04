# Relations in the UML diagrams

## Composition (the part's lifetime is tied to the whole)

- **`UrdfRobot` – `UrdfLink`, `UrdfJoint`; `UrdfLink` – `UrdfInertial`; `UrdfJoint` –
  `UrdfLimit`:** the parser creates them while reading one URDF file and they only exist
  as part of that robot description.
- **`ArticulationRobotBuilder` – `JointBuilderFactory` – `RevoluteJointBuilder`, `FixedJointBuilder`:** each
  object creates the next one in its constructor and nobody else holds it.
- **`RobotJointSettings` – `JointSettings`:** the joint settings are serialized inside
  the asset and are destroyed with it.
- **`RobotBody` – `RobotState`:** created in `Awake`, refilled on every read and never
  replaced.
- **`LocomotionAgent` – `StepContext`, `GaitClock`, `RewardTermStats`:** created when the
  agent initializes and used only by it.
- **`GameBootstrap` – `GameStateMachine`:** the bootstrap creates the state machine
  explicitly instead of using a Singleton.
- **`LevelController` – robot, `FallDetector`, `Pusher` (0..1):** the level creates them
  when a run enters Ready and destroys them when the run ends.

## Aggregation (the parts exist on their own)

- **`RobotBody` – `ArticulationBody`, `ContactSensor`, `RobotJointSettings`:** they are
  components and assets of the robot prefab, created by the importer. `RobotBody` only
  references them.
- **`EpisodeConfig` – `RewardTerm`, `TerminationCondition`:** the terms are assets, and
  the same asset can be listed by several episode configurations.
- **`LocomotionAgent` – `EpisodeConfig`, `IVelocityTargetSource`:** a shared asset and a
  sibling component, both assigned from outside.
- **`StepContext` – `GaitClock`:** it reads the agent's clock, which it does not own.
- **`NoisySensorReadings` – `ISensorReadings`, `SensorNoise`:** the decorator wraps
  readings and settings created elsewhere.
- **`LinkPlacement` – `BuiltBody`; `DomainRandomizer`, `PushCommand` – `RobotBody`;
  `Pusher` – `IPushStrategy`; `ScoreKeeper` – `ScoreSettings`; `MainMenu`, `LevelController`
  – `LevelSettings`; `GameStateMachine` – `IGameState`:** they reference objects that are
  created, and outlive them, somewhere else.

## Dependencies

- **`<<use>>`:** the class only receives or returns the other one in a method and does
  not keep it. Examples: `RewardTerm` uses `StepContext`, `IVelocityTargetSource` returns
  `VelocityTarget`, and `ArticulationRobotBuilder` uses the static helpers `LinkShapeBuilder`
  and `BodyPhysics`.
- **`<<create>>`:** the class creates the object and hands it on without keeping it.
  Examples: `UrdfParser` creates the `UrdfRobot`, and the pushers and `PlayerInputHandler`
  create commands and execute them.

## What is left out

- Unity's `MonoBehaviour` and `ScriptableObject` base classes are shown as stereotypes,
  not as inheritance, to keep the diagrams readable.
- Unity and ML-Agents classes appear only where our classes use them.
- Thirteen of the fifteen reward terms are listed in a note, because they all extend
  `RewardTerm` in the same way.
