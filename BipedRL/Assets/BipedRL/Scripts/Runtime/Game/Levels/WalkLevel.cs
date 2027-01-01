using System;
using BipedRL.Agents;
using BipedRL.Pushes;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Level 2: the robot walks to a sequence of targets before the time runs out. Its opponent
    /// pushes at random and gently, because walking is already hard.
    /// </summary>
    public sealed class WalkLevel : LevelController
    {
        [Tooltip("Points to reach, in order, relative to the level.")]
        [SerializeField] private Vector3[] goals = Array.Empty<Vector3>();

        [Tooltip("The robot reaches a target when it is closer than this, in metres.")]
        [Min(0.1f)]
        [SerializeField] private float goalRadius = 0.5f;

        [Tooltip("Time to reach every target, in seconds.")]
        [Min(1f)]
        [SerializeField] private float timeLimit = 60f;

        [SerializeField] private GameObject goalMarkerPrefab;

        private GoalVelocityTarget robotTarget;
        private GameObject marker;
        private int goalsReached;

        /// <summary>Observer pattern: raised each time the robot reaches a target.</summary>
        public event Action GoalReached;

        public override string Progress => $"Targets {goalsReached} / {goals.Length}";
        public override float TimeLeft => Mathf.Max(0f, timeLimit - RunTime);

        private bool AllReached => goalsReached == goals.Length;
        private Vector3 CurrentGoal => transform.TransformPoint(goals[goalsReached]);

        protected override void OnRobotCreated(LocomotionAgent robot)
        {
            goalsReached = 0;
            robotTarget = robot.GetComponent<GoalVelocityTarget>();
            marker = Instantiate(goalMarkerPrefab, transform);
            ShowCurrentGoal();
        }

        protected override void OnRobotDestroyed()
        {
            Destroy(marker);
        }

        protected override void UpdateRun()
        {
            Vector3 offset = Vector3.ProjectOnPlane(CurrentGoal - RobotPosition, Vector3.up);
            if (offset.magnitude > goalRadius)
            {
                return;
            }

            goalsReached++;
            GoalReached?.Invoke();
            if (!AllReached)
            {
                ShowCurrentGoal();
            }
        }

        protected override IPushStrategy CreateOpponent(OpponentSettings settings)
        {
            return new RandomPushStrategy(settings);
        }

        protected override ScoreKeeper CreateScoreKeeper(ScoreSettings settings)
        {
            return new WalkScoreKeeper(this, settings);
        }

        protected override bool CheckWin()
        {
            return AllReached;
        }

        protected override bool CheckLoss()
        {
            return TimeLeft <= 0f;
        }

        private void ShowCurrentGoal()
        {
            marker.transform.position = CurrentGoal;
            robotTarget.GoTo(CurrentGoal);
        }
    }
}
