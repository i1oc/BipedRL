using System;
using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Pushes
{
    /// <summary>
    /// The opponent of a level: pushes the robot when its <see cref="IPushStrategy"/> says so.
    /// </summary>
    public sealed class Pusher : MonoBehaviour
    {
        private IPushStrategy strategy;
        private RobotBody robot;
        private float runTime;

        /// <summary>Pushes given since the run started.</summary>
        public int PushCount { get; private set; }

        /// <summary>Observer pattern: raised after each push.</summary>
        public event Action<PushCommand> PushApplied;

        /// <summary>Called by whoever adds the pusher, before the first physics step.</summary>
        public void Configure(IPushStrategy pushStrategy, RobotBody pushedRobot)
        {
            strategy = pushStrategy;
            robot = pushedRobot;
        }

        private void FixedUpdate()
        {
            runTime += Time.fixedDeltaTime;
            if (!strategy.TryChoosePush(robot.ReadState(), runTime, out Vector3 velocity))
            {
                return;
            }

            var push = new PushCommand(robot, velocity);
            push.Execute();
            PushCount++;
            PushApplied?.Invoke(push);
        }
    }
}
