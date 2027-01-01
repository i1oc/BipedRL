using System;
using BipedRL.Pushes;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// What the game loop, the UI and the player's input need from a level. They depend on
    /// this interface and not on a concrete level, so all of them serve every level.
    /// </summary>
    public interface ILevel
    {
        event Action LevelWon;
        event Action LevelFailed;

        /// <summary>Raised when a new robot is ready to play.</summary>
        event Action RunStarted;

        /// <summary>Raised after each push of the opponent.</summary>
        event Action<PushCommand> OpponentPushed;

        /// <summary>Raised after each push of the player.</summary>
        event Action<PushCommand> PlayerPushed;

        /// <summary>Name the player sees. The best score is saved under it.</summary>
        string LevelName { get; }

        /// <summary>What the player must achieve, in one sentence.</summary>
        string Goal { get; }

        /// <summary>How much of the goal is done, such as "Pushes 2 / 5".</summary>
        string Progress { get; }

        /// <summary>Seconds left on the level's clock.</summary>
        float TimeLeft { get; }

        /// <summary>Seconds played in this run.</summary>
        float RunTime { get; }

        /// <summary>Where the robot is, in world coordinates, or where it will appear.</summary>
        Vector3 RobotPosition { get; }

        /// <summary>Points of this run.</summary>
        int Score { get; }

        /// <summary>
        /// Creates the robot, controlled by the policy of the given stage, and everything else a
        /// run needs.
        /// </summary>
        void StartRun(TrainingStage stage);

        /// <summary>Advances the run clock. Called only while the game is running.</summary>
        void Tick();

        /// <summary>Pushes the robot for the player, in m/s and world coordinates.</summary>
        void PushRobot(Vector3 velocity);

        /// <summary>Destroys what the run created. Does nothing when there is no run.</summary>
        void EndRun();
    }
}
