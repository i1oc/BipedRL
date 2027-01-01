using BipedRL.Commands;
using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Pushes
{
    /// <summary>
    /// A push on a robot's pelvis. As in Unitree's training, a push sets the pelvis horizontal
    /// velocity instead of adding a force, so its effect does not depend on the robot's mass.
    /// The same command is used by the random perturbator and by the player, and listeners of a
    /// push can read its velocity.
    /// </summary>
    public sealed class PushCommand : ICommand
    {
        private readonly RobotBody robot;

        /// <summary>Horizontal velocity the pelvis gets, in m/s and world coordinates.</summary>
        public Vector3 Velocity { get; }

        /// <summary>Where the pelvis was when the push was created, in world coordinates.</summary>
        public Vector3 Origin { get; }

        public PushCommand(RobotBody robot, Vector3 velocity)
        {
            this.robot = robot;
            Origin = robot.BasePosition;
            Velocity = velocity;
        }

        public void Execute()
        {
            robot.SetHorizontalBaseVelocity(Velocity);
        }
    }
}
