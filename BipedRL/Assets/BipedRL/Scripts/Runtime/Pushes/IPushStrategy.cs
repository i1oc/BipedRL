using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Pushes
{
    /// <summary>
    /// Strategy pattern: decides when and how the robot is pushed, so a level can change its
    /// opponent without changing the <see cref="Pusher"/>.
    /// </summary>
    public interface IPushStrategy
    {
        /// <summary>
        /// Called every physics step. Returns whether to push now, and the horizontal velocity
        /// in m/s the push gives the pelvis.
        /// </summary>
        bool TryChoosePush(RobotState state, float runTime, out Vector3 velocity);
    }
}
