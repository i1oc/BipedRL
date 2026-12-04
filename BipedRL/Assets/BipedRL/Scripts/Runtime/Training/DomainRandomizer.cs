using System;
using BipedRL.Agents;
using BipedRL.Robot;
using UnityEngine;

namespace BipedRL.Training
{
    /// <summary>
    /// Changes the robot at the start of every training episode, as in Unitree's training:
    /// ground friction, pelvis mass, start velocity and start pose. It listens to the agent's
    /// <see cref="LocomotionAgent.EpisodeStarted"/> event, so the agent does not know it exists
    /// and the game simply leaves this component out.
    /// </summary>
    [RequireComponent(typeof(LocomotionAgent))]
    public sealed class DomainRandomizer : MonoBehaviour
    {
        [SerializeField] private DomainRandomization ranges;

        private LocomotionAgent agent;
        private RobotBody robot;
        private float[] startAngles;

        /// <summary>Used by editor tools that create agent prefabs.</summary>
        public void Configure(DomainRandomization randomization)
        {
            ranges = randomization;
        }

        // Subscribed in Awake, before the first episode can start.
        private void Awake()
        {
            robot = GetComponentInChildren<RobotBody>();
            if (robot == null)
            {
                throw new InvalidOperationException($"{name} needs a RobotBody among its children.");
            }

            if (ranges == null)
            {
                throw new InvalidOperationException($"{name}: assign the Domain Randomization ranges.");
            }

            agent = GetComponent<LocomotionAgent>();
            agent.EpisodeStarted += Randomize;
        }

        private void OnDestroy()
        {
            agent.EpisodeStarted -= Randomize;
        }

        private void Randomize()
        {
            robot.SetFriction(ranges.RandomFriction());
            robot.SetAddedPelvisMass(ranges.RandomAddedMass());

            // Each joint's default angle is scaled, so joints whose default is zero start at zero.
            // The drive targets stay at the default pose, as the first action is zero.
            startAngles ??= new float[robot.JointCount];
            for (int joint = 0; joint < startAngles.Length; joint++)
            {
                startAngles[joint] = robot.DefaultJointAngles[joint] * ranges.RandomJointScale();
            }

            robot.SetJointAngles(startAngles);
            robot.SetBaseVelocity(ranges.RandomStartVelocity(), ranges.RandomStartAngularVelocity());
        }
    }
}
