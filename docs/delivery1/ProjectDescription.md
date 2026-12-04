# BipedRL: project description

**Team:** Pablo Hernández and Hugo Lara
**Course:** Paradigmas y Técnicas de Programación, Comillas ICAI, 2026/27
**Repository:** https://github.com/i1oc/BipedRL
**Engine:** Unity 6000.6.8f1, Unity ML-Agents 4.2

## 1. Objective

BipedRL is a simulation game about a two-legged robot that learns to keep its balance and
to walk. The robot is a faithful model of the legs of the real **Unitree H1** humanoid: the
same masses, joint limits, motor torques and control gains. It starts knowing nothing and
learns by trial and error with reinforcement learning (PPO, Unity ML-Agents), following
Unitree's own training of the H1.

The player's goal is to get the robot through each level without falling, while an
opponent pushes it and the player can push it too. The game shows what learning achieves:
each level can be played with the robot untrained, partially trained or fully trained.

## 2. How it works

### Main mechanics

- **A learned controller.** Fifty times per second the robot's policy (a neural network)
  reads what a real robot can measure, such as its inclination, its turning speed and its
  joint angles, and sets a target angle for each of its 10 leg joints. Motors with the
  real H1 gains move the joints towards those targets in a physics simulation.
- **Stepping to recover.** The robot is trained to step in place to a fixed rhythm, so it
  recovers from pushes by stepping instead of only leaning.
- **An opponent that pushes.** A programmed AI opponent watches the robot and pushes it
  when and where it is most likely to fall: in the direction it is already leaning, or
  while one foot is in the air. Each push is stronger than the last one.
- **The player can push too.** A key pushes the robot in the direction the player
  chooses, to test its balance.
- **Training stages.** Before a level the player chooses the policy: untrained, partially
  trained or fully trained. They are snapshots of the same training run.

### Levels

| Level | Milestone | Goal | Win | Fail |
|---|---|---|---|---|
| 1 | Stand and resist pushes | Stay up while the opponent pushes | Survive 20 s and 5 pushes of growing strength | The robot falls: its pelvis touches the ground or it leans too far |
| 2 | Walk to targets | Walk on flat ground to a sequence of target points | Reach every target before the time runs out | The robot falls or the time runs out |
| 3 to 5 | Ramps, low steps, stairs | Stretch goals, only if time allows | | |

Every milestone is released on its own and is playable without the next ones.

### Game loop and score

Main menu → choose level and training stage → **Ready** → **Running** → **Won** or
**Failed** → play again or back to the menu. A new robot is created for each run and
destroyed when it ends, so every run starts from the same clean state.

The score rewards staying up under pressure:

- level 1: points for every second the robot stays up, a bonus for every push it resists
  that grows with the push strength, and a bonus for winning;
- level 2: points for every target reached and for the time left.

The best score of each level is saved between sessions and shown in the menu.

### Requirements of the assignment

| Requirement | How it is met |
|---|---|
| Main menu | Level and training stage selection, best scores, quit |
| Closed game loop with restart | State machine: Ready, Running, Won, Failed, play again; each run creates a new robot |
| Score system | Time standing, pushes resisted and targets reached; best score per level saved |
| Opponents with programmed AI | The adversarial pusher chooses when and where to push to make the robot fall |
| Components created and destroyed in each run | The robot, the opponent and the targets of each run |
| Characters with animations | The robot moves through physics driven by its learned policy, not keyframes |
| Local multiplayer | Not planned: the course advises against multiplayer |
| Trained ML-Agents AI (bonus) | The robot's controller is trained by us with ML-Agents |

## 3. General scheme

The code is split into layers. Each layer only depends on the ones below it.

```
 Game        menu, game state machine, levels, score, HUD, player input, opponent
   │
 Learning    locomotion agent, reward terms, end conditions, velocity targets
   │
 Robot       RobotBody facade, sensors, joint settings          Training tools
   │                                                            (randomization, pushes,
 Unity       ArticulationBody physics, ML-Agents                 training scene)

 Editor      URDF parser and robot builder: creates the robot prefab from Unitree's file
```

- **Robot.** An editor tool reads Unitree's URDF file and builds the robot as a tree of
  Unity `ArticulationBody` joints. At run time the rest of the code reaches the robot only
  through the `RobotBody` facade, which hides the physics details.
- **Learning.** `LocomotionAgent` is the ML-Agents agent. Its reward and end conditions
  are lists of small interchangeable objects, so each level or training stage combines
  them differently.
- **Training tools.** Random starts, friction and mass changes, sensor noise and pushes
  make the policy robust. They listen to the agent's events, so the game leaves them out.
- **Game.** A state machine drives the game loop. The levels, the score and the HUD
  react to events from the robot and the opponent, and player actions are commands.

The UML diagrams in `docs/uml/` show every system and the design patterns used, and
[docs/design.md](../design.md) explains the robot, physics and learning design in detail.

### Architecture and design patterns

| Pattern | Where | Why |
|---|---|---|
| **Facade** | `RobotBody` over `ArticulationBody` | The physics API mixes degrees and radians, needs special calls to reset and indexes joints in an internal order. One class hides all of it, so the rest of the code cannot misuse it |
| **Factory** | URDF importer: one joint builder per URDF joint type | A new joint type is a new class, not a new `if` branch in the importer |
| **Strategy** | Reward terms, end conditions, velocity targets, push choice | Each level and training stage combines its own; adding one does not change the agent (open/closed principle) |
| **Observer** | C# events: episode started, push applied, robot fell, state changed, level won or failed | The simulation never references the UI, and the agent never references the training tools |
| **Decorator** | `NoisySensorReadings` around the robot's sensor readings | Adds sensor noise to what the policy sees during training without touching the robot or the rewards |
| **Command** | Pushes and player actions (push, restart, pause) | The same push object is used by the opponent, the training pushes and the player, and input is decoupled from its effect |
| **State** | Game loop | Explicit states and transitions instead of boolean flags |

Singleton is avoided: a bootstrap object creates the game objects and passes each one
what it needs, which keeps the dependencies visible.

## 4. User stories

Each story is split into tasks, which are the GitHub issues of the repository. Done tasks
are marked "(done)".

### Milestone 1: stand and resist pushes

**US1. A credible robot.** As a player, I want a robot that is built and moves like the
real Unitree H1, so that what I watch is a believable simulation.
- Acceptance: the masses, joint limits, torques and gains come from Unitree's files; the
  robot holds its standing pose without a policy.
- Tasks: #9 parse URDF files (done) · #10 build the H1 in the editor (done) · #11 robot
  facade (done) · #17 robot sensors (done).

**US2. A robot that learns to balance.** As a player, I want to see the robot stand and
recover from pushes by stepping, so that I can see what it learned on its own.
- Acceptance: the trained policy steps in place and survives the level 1 pushes; it only
  uses what a real robot can measure.
- Tasks: #34 locomotion agent (done) · #35 reward terms (done) · #36 randomization, sensor
  noise and training pushes (done) · #40 match Unitree's training setup · #14 training
  scene (done) · #15 train the policy and export three checkpoints.

**US3. Compare training stages.** As a player, I want to choose the untrained, partially
trained or fully trained robot, so that I can see how learning changes it.
- Acceptance: the stage is chosen before the level and the policy changes accordingly.
- Tasks: #16 training stage selection.

**US4. A main menu.** As a player, I want a main menu where I choose the level, so that I
can play any milestone that is ready.
- Acceptance: the menu lists the playable levels and the best score of each.
- Tasks: #21 main menu with level selection.

**US5. A complete game loop.** As a player, I want each run to go from Ready to Running
and end in Won or Failed, so that I know when I win or lose and can play again.
- Acceptance: falling ends the run; surviving wins it; play again starts a clean run with
  a new robot.
- Tasks: #18 fall event · #20 game state machine · #22 level 1 with win and fail flow.

**US6. An opponent.** As a player, I want an opponent that pushes the robot where it hurts
most, harder each time, so that staying up is a challenge.
- Acceptance: the opponent picks the moment and direction of each push from the robot's
  state; the strength grows with each push.
- Tasks: #19 pushes of growing strength (done) · adversarial push strategy (new issue).

**US7. Push the robot myself.** As a player, I want to push the robot with a key, so that
I can test its balance myself.
- Tasks: #23 player push.

**US8. A score.** As a player, I want a score and a best score per level, so that I can
compare my runs.
- Acceptance: the score counts time standing and pushes resisted; the best score is
  saved between sessions.
- Tasks: score and best scores (new issue).

**US9. Play without Unity.** As a player, I want a Windows build, so that I can play
without installing Unity.
- Tasks: #24 Windows build and release of milestone 1.

### Milestone 2: walk to targets

**US10. Walk to targets.** As a player, I want the robot to walk to the targets I see, so
that it does more than stand.
- Acceptance: the same policy follows a velocity target towards each target point.
- Tasks: to be detailed when milestone 1 is released.

### Team stories

**US11. A shared way of working.** As team members, we want rules for branches, reviews
and code style, so that we can work in parallel without breaking each other's work.
- Tasks: #1 repository structure and rules (done) · #3 Unity project (done) · #5
  contribution guidelines and design notes (done).

**US12. Delivery 1.** As team members, we want the description and the architecture
diagrams delivered, so that the design is agreed before the game is built.
- Tasks: #6 project description · #7 architecture diagrams · #8 release of delivery 1.

## 5. Requirements and constraints

### Functional requirements

1. The robot is built from Unitree's H1 URDF file, legs only, with a fixed torso of real
   mass.
2. The policy observes only what a real robot can measure, plus its velocity target and
   gait clock, and sets joint targets 50 times per second.
3. The game has a main menu, a closed game loop and restarts cleanly after every run.
4. Level 1 is won by surviving 20 s and 5 pushes; any level is lost when the robot falls.
5. An opponent with programmed AI chooses when and where to push.
6. The player can push the robot, restart and pause.
7. Each level can be played with three training stages of the policy.
8. The score and the best score of each level are shown and saved.

### Non-functional requirements

1. The robot stays faithful to the real H1: its physics is never changed to make
   training easier.
2. The game runs in real time on a Windows PC without crashes.
3. Tunable values live in ScriptableObject assets, not in code.
4. Object-oriented design with SOLID principles and design patterns only where they solve
   a real problem.
5. Code, comments, commits and documents in English.

### Constraints

- Unity 6000.6.8f1 and ML-Agents 4.2 (Python package `mlagents` 1.1.0, PyTorch).
- Two developers; delivery 1 by December 2026 and the final delivery by January 10, 2027.
- Training runs on one personal computer, so policies are trained for hours, not days.
- ML-Agents' PPO differs slightly from the one Unitree uses; the differences are listed in
  [docs/design.md](../design.md).
- Git workflow: feature branches, pull requests with one review, protected `main` and
  `develop` branches.
- Windows build only.
