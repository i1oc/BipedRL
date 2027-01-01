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
    /// and destroys them when it ends. Each level only says who its opponent is, how it is
    /// scored and when the run is won or lost.
    /// </summary>
    public abstract class LevelController : MonoBehaviour, ILevel
    {
        [Tooltip("Name the player sees. The best score is saved under it.")]
        [SerializeField] private string levelName;

        [Tooltip("What the player must achieve, in one sentence.")]
        [SerializeField] private string goal;

        [SerializeField] private LocomotionAgent robotPrefab;

        [Tooltip("Policy that controls the robot in each training stage.")]
        [SerializeField] private PolicySet policies;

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
        public event Action RunStarted;
        public event Action<PushCommand> OpponentPushed;
        public event Action<PushCommand> PlayerPushed;

        public string LevelName => levelName;
        public string Goal => goal;
        public Vector3 RobotPosition => body != null ? body.BasePosition : transform.position;
        public abstract string Progress { get; }
        public abstract float TimeLeft { get; }

        public int Score => scoreKeeper.Score;

        public float RunTime { get; private set; }

        /// <summary>Pushes the opponent has given in this run.</summary>
        protected int PushCount => pusher != null ? pusher.PushCount : 0;

        private void Awake()
        {
            scoreKeeper = CreateScoreKeeper(scoreSettings);
        }

        public void StartRun(TrainingStage stage)
        {
            RunTime = 0f;
            robot = Instantiate(robotPrefab, transform.position, transform.rotation, transform);

            // The prefab keeps its agent disabled: ML-Agents may place the robot as soon as the
            // agent is enabled, and only now are all the robot's parts awake.
            robot.enabled = true;
            LoadPolicy(stage);

            body = robot.GetComponentInChildren<RobotBody>();
            fallDetector = robot.gameObject.AddComponent<FallDetector>();
            fallDetector.Configure(body, fallConditions);
            fallDetector.RobotFell += OnRobotFell;

            pusher = robot.gameObject.AddComponent<Pusher>();
            pusher.Configure(CreateOpponent(opponentSettings), body);
            pusher.PushApplied += OnOpponentPushed;

            OnRobotCreated(robot);
            RunStarted?.Invoke();
        }

        public void Tick()
        {
            RunTime += Time.deltaTime;
            UpdateRun();
            if (CheckWin())
            {
                StopOpponent();
                LevelWon?.Invoke();
            }
            else if (CheckLoss())
            {
                Fail();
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

            OnRobotDestroyed();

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

        /// <summary>Lets a level prepare what it adds to a run, once the robot is ready.</summary>
        protected virtual void OnRobotCreated(LocomotionAgent robot)
        {
        }

        /// <summary>Lets a level destroy what it added to the run.</summary>
        protected virtual void OnRobotDestroyed()
        {
        }

        /// <summary>Called every frame of the run, before checking whether it is over.</summary>
        protected virtual void UpdateRun()
        {
        }

        /// <summary>Whether the run is lost for a reason other than a fall.</summary>
        protected virtual bool CheckLoss()
        {
            return false;
        }

        /// <summary>Whether the run is won. Checked every frame while it is being played.</summary>
        protected abstract bool CheckWin();

        private void LoadPolicy(TrainingStage stage)
        {
            ModelAsset policy = policies.Policy(stage);
            if (policy == null)
            {
                Debug.LogWarning($"{policies.name} has no policy for the stage {stage}, so the robot only holds its pose and falls.", this);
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
            Fail();
        }

        private void Fail()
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
