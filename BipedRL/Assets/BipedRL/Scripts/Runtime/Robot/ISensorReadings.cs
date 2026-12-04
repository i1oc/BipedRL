using System.Collections.Generic;
using UnityEngine;

namespace BipedRL.Robot
{
    /// <summary>
    /// What a real H1 measures with its IMU and joint encoders, and so all a policy may
    /// observe of the robot. Base vectors are in the pelvis frame and joint values follow the
    /// order of <see cref="RobotBody.JointNames"/>.
    /// </summary>
    public interface ISensorReadings
    {
        /// <summary>Angular velocity of the pelvis, in rad/s.</summary>
        Vector3 BaseAngularVelocity { get; }

        /// <summary>Unit gravity direction; (0, -1, 0) when the pelvis is upright.</summary>
        Vector3 ProjectedGravity { get; }

        /// <summary>Joint angles, in radians.</summary>
        IReadOnlyList<float> JointPositions { get; }

        /// <summary>Joint angular velocities, in rad/s.</summary>
        IReadOnlyList<float> JointVelocities { get; }
    }
}
