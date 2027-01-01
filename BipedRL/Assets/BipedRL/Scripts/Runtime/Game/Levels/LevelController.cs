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
    /// and destroys them when it ends. Each level only says who its opponent is and when the run is won.
    /// </summary>
    public abstract class LevelController : MonoBehaviour, ILevel
    {
        [SerializeField] private LocomotionAgent robotPrefab;

        [Tooltip("Trained policy that controls the robot.")]
        [SerializeField] private ModelAsset policy;

        [Tooltip("The robot has fallen as soon as one of these is met.")]
        [SerializeField] private List<TerminationCondition> fallConditions = new List<TerminationCondition>();

        [SerializeField] private OpponentSettings opponentSettings;

        private LocomotionAgent robot;
        private FallDetector fallDetector;
        private Pusher pusher;

        public event Action LevelWon;
        public event Action LevelFailed;

        /// <summary>Seconds played in this run.</summary>
        public float RunTime { get; private set; }

        /// <summary>Pushes the robot has received in this run.</summary>
        public int PushCount => pusher != null ? pusher.PushCount : 0;

        /// <summary>Used by editor tools that create level scenes.</summary>
        public void Configure(LocomotionAgent prefab, IEnumerable<TerminationCondition> conditions, OpponentSettings opponent)
        {
            robotPrefab = prefab;
            fallConditions = new List<TerminationCondition>(conditions);
            opponentSettings = opponent;
        }

        public void StartRun()
        {
            RunTime = 0f;
            robot = Instantiate(robotPrefab, transform.position, transform.rotation, transform);

            // The prefab keeps its agent disabled: ML-Agents may place the robot as soon as the
            // agent is enabled, and only now are all the robot's parts awake.
            robot.enabled = true;
            LoadPolicy();

            RobotBody body = robot.GetComponentInChildren<RobotBody>();
            fallDetector = robot.gameObject.AddComponent<FallDetector>();
            fallDetector.Configure(body, fallConditions);
            fallDetector.RobotFell += OnRobotFell;

            pusher = robot.gameObject.AddComponent<Pusher>();
            pusher.Configure(CreateOpponent(opponentSettings), body);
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

            // ML-Agents reads the robot one last time when its agent is disabled, so the agent
            // goes first, while the physics bodies still exist.
            robot.enabled = false;

            // Destroyed at the end of the frame, so it is hidden now: the next robot may
            // appear in the same frame and the same place.
            robot.gameObject.SetActive(false);
            Destroy(robot.gameObject);
            robot = null;
            fallDetector = null;
            pusher = null;
        }

        /// <summary>Creates the strategy of this level's opponent for a new run.</summary>
        protected abstract IPushStrategy CreateOpponent(OpponentSettings settings);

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
