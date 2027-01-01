using System;
using System.Collections.Generic;
using BipedRL.Agents;
using BipedRL.Pushes;
using BipedRL.Robot;
using Unity.InferenceEngine;
using Unity.MLAgents.Policies;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// What every level shares: a run creates the robot, its fall detector and its opponent,
    /// and destroys them when it ends. Each level only says who its opponent is, how it is scored and when the run is won.
    /// </summary>
    public abstract class LevelController : MonoBehaviour, ILevel
    {
        [Tooltip("Name the player sees. The best score is saved under it.")]
        [SerializeField] private string levelName;

        [SerializeField] private LocomotionAgent robotPrefab;

        [Tooltip("Trained policy that controls the robot.")]
        [SerializeField] private ModelAsset policy;

        [Tooltip("The robot has fallen as soon as one of these is met.")]
        [SerializeField] private List<TerminationCondition> fallConditions = new List<TerminationCondition>();

        [SerializeField] private OpponentSettings opponentSettings;
        [SerializeField] private ScoreSettings scoreSettings;

        private LocomotionAgent robot;
        private RobotBody body;
        private FallDetector fallDetector;
        private Pusher pusher;
        private ScoreKeeper scoreKeeper;

        public event Action LevelWon;
        public event Action LevelFailed;

        /// <summary>Observer pattern: raised when a new robot is ready to play.</summary>
        public event Action RunStarted;

        /// <summary>Raised after each push of the opponent.</summary>
        public event Action<PushCommand> OpponentPushed;

        /// <summary>Raised after each push of the player.</summary>
        public event Action<PushCommand> PlayerPushed;

        public string LevelName => levelName;

        /// <summary>Points of this run.</summary>
        public int Score => scoreKeeper.Score;

        /// <summary>Seconds played in this run.</summary>
        public float RunTime { get; private set; }

        /// <summary>Pushes the opponent has given in this run.</summary>
        public int PushCount => pusher != null ? pusher.PushCount : 0;

        private void Awake()
        {
            scoreKeeper = CreateScoreKeeper(scoreSettings);
        }

        public void StartRun()
        {
            RunTime = 0f;
            robot = Instantiate(robotPrefab, transform.position, transform.rotation, transform);

            // The prefab keeps its agent disabled: ML-Agents may place the robot as soon as the
            // agent is enabled, and only now are all the robot's parts awake.
            robot.enabled = true;
            LoadPolicy();

            body = robot.GetComponentInChildren<RobotBody>();
            fallDetector = robot.gameObject.AddComponent<FallDetector>();
            fallDetector.Configure(body, fallConditions);
            fallDetector.RobotFell += OnRobotFell;

            pusher = robot.gameObject.AddComponent<Pusher>();
            pusher.Configure(CreateOpponent(opponentSettings), body);
            pusher.PushApplied += OnOpponentPushed;

            RunStarted?.Invoke();
        }

        public void Tick()
        {
            RunTime += Time.deltaTime;
            if (CheckWin())
            {
                StopOpponent();
                LevelWon?.Invoke();
            }
        }

        public void EndRun()
        {
            if (robot == null)
            {
                return;
            }

            fallDetector.RobotFell -= OnRobotFell;
            pusher.PushApplied -= OnOpponentPushed;

            // ML-Agents reads the robot one last time when its agent is disabled, so the agent
            // goes first, while the physics bodies still exist.
            robot.enabled = false;

            // Destroyed at the end of the frame, so it is hidden now: the next robot may
            // appear in the same frame and the same place.
            robot.gameObject.SetActive(false);
            Destroy(robot.gameObject);
            robot = null;
            body = null;
            fallDetector = null;
            pusher = null;
        }

        /// <summary>
        /// Pushes the robot for the player, at the given velocity in m/s and world coordinates.
        /// These pushes do not count to win or score, or the player could give easy ones.
        /// </summary>
        public void PushRobot(Vector3 velocity)
        {
            var push = new PushCommand(body, velocity);
            push.Execute();
            PlayerPushed?.Invoke(push);
        }

        /// <summary>Creates the strategy of this level's opponent for a new run.</summary>
        protected abstract IPushStrategy CreateOpponent(OpponentSettings settings);

        /// <summary>Creates the object that scores this level. Called once.</summary>
        protected abstract ScoreKeeper CreateScoreKeeper(ScoreSettings settings);

        /// <summary>Whether the run is won. Checked every frame while it is being played.</summary>
        protected abstract bool CheckWin();

        private void LoadPolicy()
        {
            if (policy == null)
            {
                Debug.LogWarning($"{name}: no policy assigned, so the robot only holds its pose and falls.", this);
                return;
            }

            robot.SetModel(robot.GetComponent<BehaviorParameters>().BehaviorName, policy);
        }

        private void OnOpponentPushed(PushCommand push)
        {
            OpponentPushed?.Invoke(push);
        }

        private void OnRobotFell()
        {
            StopOpponent();
            LevelFailed?.Invoke();
        }

        // The robot stays in the scene behind the result, but nobody pushes it any more.
        private void StopOpponent()
        {
            pusher.enabled = false;
        }
    }
}
