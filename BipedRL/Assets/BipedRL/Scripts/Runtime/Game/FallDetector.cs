using System;
using System.Collections.Generic;
using BipedRL.Agents;
using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Observer pattern: tells the game that the robot has fallen, so the level, the score and
    /// the HUD do not depend on the agent. It uses the same conditions that end a training
    /// episode, so a fall means the same in the game as in training.
    /// </summary>
    public sealed class FallDetector : MonoBehaviour
    {
        private RobotBody robot;
        private IReadOnlyList<ITerminationCondition> conditions;

        /// <summary>Whether the robot has fallen since it was created.</summary>
        public bool HasFallen { get; private set; }

        /// <summary>Raised once, the first time the robot falls.</summary>
        public event Action RobotFell;

        /// <summary>Called by whoever adds the detector, before the first physics step.</summary>
        public void Configure(RobotBody watchedRobot, IReadOnlyList<ITerminationCondition> fallConditions)
        {
            robot = watchedRobot;
            conditions = fallConditions;
        }

        private void FixedUpdate()
        {
            if (HasFallen || !IsFallen(robot.ReadState()))
            {
                return;
            }

            HasFallen = true;
            RobotFell?.Invoke();
        }

        private bool IsFallen(RobotState state)
        {
            for (int i = 0; i < conditions.Count; i++)
            {
                if (conditions[i].IsMet(state))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
