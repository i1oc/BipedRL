using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Asks the robot to walk to a point, as in level 2: it turns to face the point and walks
    /// forwards, slower the more it still has to turn. Without a goal it steps in place. It
    /// only asks for velocities the policy has seen in training.
    /// </summary>
    public sealed class GoalVelocityTarget : MonoBehaviour, IVelocityTargetSource
    {
        [Tooltip("The ranges used in training.")]
        [SerializeField] private VelocityTargetRanges ranges;

        [Tooltip("Speed when the robot faces the goal, in m/s.")]
        [Min(0f)]
        [SerializeField] private float walkingSpeed = 0.7f;

        private RobotBody robot;
        private Vector3? goal;

        /// <summary>Walks to a point, in world coordinates. Its height is ignored.</summary>
        public void GoTo(Vector3 point)
        {
            goal = point;
        }

        public void Restart()
        {
        }

        public VelocityTarget GetTarget(RobotState state, float episodeTime)
        {
            return goal.HasValue ? TargetTowards(goal.Value - robot.BasePosition, state.Heading) : VelocityTarget.Zero;
        }

        private void Awake()
        {
            robot = GetComponentInChildren<RobotBody>();
        }

        private VelocityTarget TargetTowards(Vector3 offset, float heading)
        {
            float goalHeading = Mathf.Atan2(offset.x, offset.z);
            float forward = walkingSpeed * Mathf.Max(0f, Mathf.Cos(goalHeading - heading));
            if (forward < ranges.MinSpeed)
            {
                forward = 0f;
            }

            return new VelocityTarget(forward, 0f, ranges.YawRateTowards(heading, goalHeading));
        }
    }
}
