using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Pushes
{
    /// <summary>
    /// Pushes at a fixed rhythm in a random direction, harder each time.
    /// </summary>
    public sealed class RandomPushStrategy : IPushStrategy
    {
        private readonly OpponentSettings settings;
        private int pushCount;

        public RandomPushStrategy(OpponentSettings settings)
        {
            this.settings = settings;
        }

        public bool TryChoosePush(RobotState state, float runTime, out Vector3 velocity)
        {
            velocity = Vector3.zero;
            if (runTime < settings.Interval * (pushCount + 1))
            {
                return false;
            }

            float angle = Random.Range(0f, 360f);
            velocity = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * settings.PushSpeed(pushCount);
            pushCount++;
            return true;
        }
    }
}
