using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Pushes
{
    /// <summary>
    /// The AI opponent: it wants the robot to fall. It waits for a moment when a single foot
    /// holds the robot and pushes the way the robot is already falling, harder each time.
    /// </summary>
    public sealed class AdversarialPushStrategy : IPushStrategy
    {
        private const float Gravity = 9.81f;

        private readonly OpponentSettings settings;
        private int pushCount;
        private float nextPushTime;

        public AdversarialPushStrategy(OpponentSettings settings)
        {
            this.settings = settings;
            nextPushTime = settings.Interval;
        }

        public bool TryChoosePush(RobotState state, float runTime, out Vector3 velocity)
        {
            velocity = Vector3.zero;

            // A robot that never lifts a foot is pushed anyway once the longest wait is over.
            bool waitedEnough = runTime >= nextPushTime + settings.MaxWait;
            if (runTime < nextPushTime || (!IsOneFootInAir(state) && !waitedEnough))
            {
                return false;
            }

            velocity = FallDirection(state) * settings.PushSpeed(pushCount);
            pushCount++;
            nextPushTime = runTime + settings.Interval;
            return true;
        }

        // The robot is treated as an inverted pendulum: where it will fall depends on how far
        // it leans and on how fast it moves. Their sum is its "capture point", the place where
        // it would have to step to stop, seen from its feet.
        private static Vector3 FallDirection(RobotState state)
        {
            float pendulumTime = Mathf.Sqrt(Mathf.Max(0f, state.BaseHeight) / Gravity);
            float right = state.BaseHeight * state.ProjectedGravity.x + pendulumTime * state.BaseLinearVelocity.x;
            float forward = state.BaseHeight * state.ProjectedGravity.z + pendulumTime * state.BaseLinearVelocity.z;

            // From the pelvis frame to world coordinates.
            float sin = Mathf.Sin(state.Heading);
            float cos = Mathf.Cos(state.Heading);
            var direction = new Vector3(right * cos + forward * sin, 0f, forward * cos - right * sin);

            // A robot in perfect balance has no weak side, so it is pushed forwards.
            return direction.sqrMagnitude > 1e-6f ? direction.normalized : new Vector3(sin, 0f, cos);
        }

        private static bool IsOneFootInAir(RobotState state)
        {
            int feetOnGround = 0;
            for (int foot = 0; foot < state.FootContacts.Count; foot++)
            {
                if (state.FootContacts[foot])
                {
                    feetOnGround++;
                }
            }

            return feetOnGround == 1;
        }
    }
}
