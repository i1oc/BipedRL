# BipedRL design

Design decisions for the robot, the physics, the learning setup and the code
architecture. How we work on the repository is described in
[CONTRIBUTING.md](../CONTRIBUTING.md).

## Robot

- **Base model:** Unitree H1, from
  [`unitree_rl_gym/resources/robots/h1/urdf/h1.urdf`](https://github.com/unitreerobotics/unitree_rl_gym)
  (BSD 3-Clause, see [THIRD_PARTY_NOTICES.md](../THIRD_PARTY_NOTICES.md)).
- **Legs only:** 10 actuated joints, 5 per leg: hip yaw → hip roll → hip pitch →
  knee → ankle (pitch). It is the simplest leg of Unitree's bipeds: a 1-DoF ankle
  and straight 0.4 m thigh and shank.
- **Torso:** the torso and arms are not simulated as moving parts. They are one fixed
  block on top of the pelvis with their **real mass** (about 24.5 kg out of a total of
  about 51.7 kg), so the dynamics stay close to the real robot.
- **Geometry:** primitive colliders and visuals (capsules and boxes). The real meshes
  may be added later as visuals only. The foot box is as wide as the real sole (3 cm),
  not as the wider ankle above it, so it gives no extra sideways support.

## Import

Our own C# editor tool reads the URDF and builds the robot:

1. A parser turns the URDF into plain data classes (links, joints, inertials, limits).
2. A builder creates the `ArticulationBody` hierarchy from that data. A factory
   returns a joint builder for each URDF joint type (revolute, fixed, floating).

URDF uses ROS conventions (Z-up, right-handed) and Unity is Y-up and left-handed; the
conversion is done in a single place.

We do not use Unity's URDF-Importer package: it has been unmaintained since 2022,
has known issues in Unity 6, does not set drive gains and adds a demo controller
that must be removed.

## Physics

- `ArticulationBody` (PhysX reduced coordinates): exact joints that do not stretch,
  and direct mapping from the URDF.
- Floating root, PD drives with `forceLimit` equal to the URDF effort limit.
- No joint friction and no body damping: Unity adds some to every new ArticulationBody,
  but the URDF and Unitree's training have none.
- Physics as in Unitree's training: 5 ms steps (200 Hz) with the TGS solver, 4 solver
  iterations, a bounce threshold of 0.5 m/s and a maximum depenetration speed of 1 m/s.
- Reference gains from Unitree's H1 configuration: stiffness hip 150, knee 200,
  ankle 40; damping hip 2, knee 4, ankle 2.
- Default standing pose (rad): hip pitch -0.1, knee 0.3, ankle -0.2, others 0.

Pitfalls to keep in mind:

- `ArticulationDrive.target` is in **degrees**; `SetDriveTargets`,
  `SetJointPositions` and `jointPosition` are in **radians**.
- Resetting needs `TeleportRoot`, zero root velocities, `SetJointPositions`,
  `SetJointVelocities` and drive targets back to the default pose. Writing
  `transform.position` has no effect.
- Each joint's slot is found with `GetDofStartIndices`, never hard-coded.
- Robots in the same training scene must not collide with each other. For standing they
  are placed 4 m apart, more than a robot travels before its episode ends; walking
  milestones will need to revisit this.

## Learning (milestones 1 and 2: locomotion)

We follow Unitree's own H1 training
([`unitree_rl_gym`](https://github.com/unitreerobotics/unitree_rl_gym), `h1_config.py` and
`h1_env.py`): a single policy learns to walk at a requested velocity while stepping to a
fixed rhythm. Level 1 asks for zero velocity, so the robot steps in place and recovers
from pushes by stepping; level 2 asks for the velocity towards the target.

A first stand-only policy learned to stand but resisted pushes only by bending its knees:
it never stepped and fell after forward pushes. Stepping has to be trained, not hoped for.

- **Algorithm:** PPO with Unity ML-Agents.
- **Velocity target:** forward, sideways and turning speed in the pelvis frame. While
  training it is random and changes every 10 s, as in Unitree's training: walking speeds
  up to 1 m/s (below 0.2 m/s they become zero) and a random heading the robot must turn
  to. Unitree calls it a command; we call it a target so it is not mistaken for the
  Command pattern.
- **Gait clock:** a phase that repeats every 0.8 s, with the right leg half a cycle
  behind the left one. The rewards ask each foot to touch the ground in the first 55 % of
  its leg's cycle and to lift during the rest.
- **Observations (41), in Unitree's order and scales.** What a real H1 can measure with
  its IMU and joint encoders, plus the target and the clock:

  | Observation | Size |
  |---|---|
  | Base angular velocity | 3 |
  | Gravity projected into the base frame | 3 |
  | Velocity target | 3 |
  | Joint positions minus default pose | 10 |
  | Joint velocities | 10 |
  | Previous actions | 10 |
  | Sine and cosine of the gait phase | 2 |

  No world positions or other information a real robot would not have.
- **Actions (10, continuous in [-1, 1]):** joint target = default angle + 0.75 · action
  (rad), tracked by the PD drives. ML-Agents clips the network output to [-3, 3] and
  divides it by 3, so this is Unitree's 0.25 rad per unit of network output. The policy
  decides every fourth physics step, at 50 Hz.
- **Reward:** weighted sum of Unitree's H1 terms, with their weights: following the
  velocity target, stepping to the clock, a set swing height, no foot slip, an upright
  pelvis at the right height, smooth motion, staying away from joint limits, hips and
  knees off the ground, and an alive bonus. As in Unitree's training, the weights are
  rates per second (the sum is multiplied by the 0.02 s decision period) and a negative
  total becomes zero, so ending the episode early never pays off. The action rate weight
  is 9 times Unitree's, because our actions are the network output divided by 3.
  Each action is scored, and the episode end checked, on the state it leads to: after
  the physics steps until the next decision, not when it is chosen.
- **Contacts:** as in Unitree's training, a body touches the ground when its contact force
  is above 1 N.
- **Episode end (fail):** the pelvis touches the ground, or it leans more than 0.8 rad
  sideways or 1.0 rad forwards or backwards. Episodes last 20 s.
- The fall detector of the game (`FallDetector`) uses the same end conditions, so a fall
  means the same in the game as in training.
- Each reward term and termination condition is a ScriptableObject asset holding its
  weight or threshold, and an episode configuration asset lists the ones in use, so each
  level or training stage can combine them differently.
- **Robustness, as in Unitree's training.** Without disturbances, standing still with the
  feet planted is the safest way to collect the reward, and a first 67M-step run learned
  exactly that: it never stepped, not even when asked to walk. So the robot is disturbed
  from the first step:
  - every episode starts with a random pelvis velocity (up to 0.5 m/s and 0.5 rad/s per
    axis) and each joint at its default angle times a factor in [0.5, 1.5];
  - every episode draws a robot friction in [0.1, 1.25] and an added pelvis mass in
    [-1, 3] kg. A contact averages the robot's and the ground's friction, which is 1, as
    Isaac Gym does in Unitree's training, so the contact friction is in [0.55, 1.125];
  - a push when the episode starts and every 5 s after it sets the pelvis horizontal
    velocity to a random value of up to 1.5 m/s per axis;
  - the policy observes the IMU and joint readings with uniform noise of up to 0.2 rad/s
    (angular velocity), 0.05 (gravity), 0.01 rad (joint angles) and 1.5 rad/s (joint
    velocities). The rewards use the exact state.

  The ranges live in ScriptableObjects (`DomainRandomization`, `PushSettings`,
  `SensorNoise`); the game uses its own push settings.
- **Known differences with Unitree's PPO (rsl_rl).** ML-Agents cannot reproduce these
  without changing its trainer, so we keep them:
  - Unitree's critic also sees the exact pelvis velocity; ours sees the same noisy
    observations as the policy;
  - no gradient clipping (Unitree clips the gradient norm to 1) and a constant learning
    rate (Unitree adapts it to the KL divergence);
  - the network applies a 32-unit layer before the LSTM, with Swish, while Unitree's
    applies the LSTM first and then a 32-unit layer with ELU; the initial action noise is
    1.0 instead of 0.8;
  - the network output is clipped to [-3, 3], so a joint target is at most 0.75 rad from
    the default pose (Unitree's clip is far wider);
  - 64 robots instead of 4096, all starting their episodes together;
  - the joints use PhysX's implicit PD drive instead of an explicit torque recomputed every
    step.

## Game loop

- Main menu → level → Ready → Running → Won or Failed → Restart or back to the menu.
  Running can be paused. The state diagram is in [docs/uml/](uml/).
- The game is a single scene (`Scenes/Game`) with one object per level. The menu lists those
  levels, and the loop, the UI and the input reach the chosen one through `ILevel`, so a new
  level does not change them.
- Every run creates a new robot when it enters Ready and destroys it when it ends, so
  each run starts from the same clean state.
- Physics is stopped during the countdown in Ready: an untrained robot falls in about 2 s,
  before the player could see it.
- The levels use `H1LevelAgent`, a prefab variant of the training agent without the training
  tools (noise, random starts, random pushes, rewards). Both always share the observations,
  the actions and the decision rate, which a trained policy depends on.
- **Level 1 win:** survive 20 s and 5 pushes of growing strength. **Fail:** the robot
  falls. The player can also push the robot with the arrow keys or WASD, as seen from the
  camera. Those pushes do not count to win or score. An arrow shows each push: red for the
  opponent, blue for the player.
- **Level 2 win:** walk to 3 targets, in order, in 60 s. **Fail:** the robot falls or the time
  runs out. The velocity target turns the robot towards the next point and slows it down the
  more it still has to turn, within the ranges used in training. Its opponent pushes at random
  and gently. It needs a policy trained to walk (training difficulty `target_speed` above 0).
- **AI opponent:** in level 1 the pushes come from a programmed opponent instead of at
  random. Every 3 s it waits for a moment when a single foot holds the robot and pushes the
  way the robot is already falling, harder with each push. The direction comes from treating
  the robot as an inverted pendulum: its lean plus its speed give the point where it would
  have to step to stop (the capture point). Training keeps the random pushes.
- **Score:** points for every second the robot stays up, a bonus for each push it resists
  that grows with the push strength, and a bonus for winning; in level 2, points for each
  target and for the time left. A push counts as resisted when the next one comes, or when
  the level is won. The best score of each level is saved between sessions.
- Each level can show the robot at three training stages (untrained, partially
  trained, final), which are checkpoints of the same training run stored as `.onnx`
  in `Assets/BipedRL/Policies/`. The player chooses one in the menu or during a level, which
  starts a new run. The `H1Policies` asset holds the three models for every level.

## Design patterns

Only patterns that solve a real problem here. Every pattern used appears in the UML.

| Pattern | Where | Why |
|---|---|---|
| **State** | Game loop: MainMenu → Ready → Running (⇄ Paused) → Won / Failed → Restart or Menu | The closed loop needs explicit states and transitions instead of boolean flags |
| **Observer** (C# events) | `RobotFell`, `PushApplied`, `LevelWon`, `LevelFailed`, `RunStarted`, `StateChanged` → HUD, score and UI; `EpisodeStarted` → training randomizer and pusher | The simulation never references the UI, and the agent never references the training tools (SRP, DIP) |
| **Strategy** | `IRewardTerm` (velocity tracking, gait contact, height, action rate…), `ITerminationCondition` (pelvis contact, lean limit), `IVelocityTargetSource` (random for training, fixed for level 1, towards the goal for level 2), `IPushStrategy` (random for training, adversarial AI opponent in the game); later `IPathfinder` | Each level composes its own list, target source and opponent; new ones do not modify the agent or the pusher (OCP) |
| **Facade** | `RobotBody` over `ArticulationBody` | Hides root teleporting, DOF indices and degree/radian conversions behind `SetJointTargets`, `ResetPose` and `ReadState` (Law of Demeter) |
| **Factory** | URDF importer: one joint builder per URDF joint type | New joint types are new classes, not new `if` branches |
| **Command** | Input System actions (Push, Restart, Pause); a push is a command object used by the player, the AI opponent and the training pushes | Decouples input from the actions it triggers |
| **Decorator** | `NoisySensorReadings` wraps the robot's `ISensorReadings` | Adds sensor noise to what the policy observes without changing the robot or the rewards |

- **Singleton is avoided** on purpose: a bootstrap object creates and wires the
  dependencies explicitly.
- **Bridge and Flyweight are not used:** no problem in this project calls for them.
