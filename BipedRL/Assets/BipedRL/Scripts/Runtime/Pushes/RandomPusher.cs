using System;
using BipedRL.Agents;
using BipedRL.Robot;
using UnityEngine;
using Random = UnityEngine.Random;

namespace BipedRL.Pushes
{
    /// <summary>
    /// Pushes the robot at a fixed interval counted from the start of each episode, as in
    /// Unitree's training: each push sets the pelvis horizontal velocity to a random value of
    /// up to the maximum speed along each axis. Unitree also pushes when an episode starts. Every push is raised as an event for the HUD
    /// and the level.
    /// </summary>
    [RequireComponent(typeof(LocomotionAgent))]
    public sealed class RandomPusher : MonoBehaviour
    {
        [SerializeField] private PushSettings settings;

        private LocomotionAgent agent;
        private RobotBody robot;
        private float timeSincePush;

        /// <summary>Observer pattern: raised after every push.</summary>
        public event Action<PushCommand> PushApplied;

        /// <summary>Used by editor tools that create agent prefabs.</summary>
        public void Configure(PushSettings pushSettings)
        {
            settings = pushSettings;
        }

        // Subscribed in Awake, before the first episode can start.
        private void Awake()
        {
            robot = GetComponentInChildren<RobotBody>();
            if (robot == null)
            {
                throw new InvalidOperationException($"{name} needs a RobotBody among its children.");
            }

            if (settings == null)
            {
                throw new InvalidOperationException($"{name}: assign the Push Settings.");
            }

            agent = GetComponent<LocomotionAgent>();
            agent.EpisodeStarted += Restart;
        }

        private void OnDestroy()
        {
            agent.EpisodeStarted -= Restart;
        }

        private void FixedUpdate()
        {
            timeSincePush += Time.fixedDeltaTime;
            if (timeSincePush < settings.Interval)
            {
                return;
            }

            timeSincePush -= settings.Interval;
            Push();
        }

        private void Push()
        {
            float maxSpeed = settings.MaxSpeed;
            var velocity = new Vector3(Random.Range(-maxSpeed, maxSpeed), 0f, Random.Range(-maxSpeed, maxSpeed));
            var push = new PushCommand(robot, velocity);
            push.Execute();
            PushApplied?.Invoke(push);
        }

        // A push at the start waits for the next physics step, so it comes after the start
        // velocity that other listeners of the episode start may set.
        private void Restart()
        {
            timeSincePush = settings.PushAtStart ? settings.Interval : 0f;
        }
    }
}
