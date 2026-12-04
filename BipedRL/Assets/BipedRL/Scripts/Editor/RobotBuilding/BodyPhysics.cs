using UnityEngine;

namespace BipedRL.Editor.RobotBuilding
{
    /// <summary>
    /// Physics settings shared by every body of the robot.
    /// </summary>
    public static class BodyPhysics
    {
        /// <summary>
        /// Unity gives every new ArticulationBody some joint friction and linear and angular
        /// damping. The URDF has none and neither has Unitree's training, so they are removed:
        /// joint friction grows with the load a joint carries and would resist the ankle drive.
        /// </summary>
        public static void RemoveUnityDefaults(ArticulationBody body)
        {
            body.jointFriction = 0f;
            body.linearDamping = 0f;
            body.angularDamping = 0f;
        }
    }
}
