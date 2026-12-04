using UnityEngine;

namespace BipedRL.Robot
{
    /// <summary>
    /// Reports whether a robot body pushes on the environment. On the feet it plays the role
    /// of the real robot's foot sensors; on the other bodies it detects falls. As in Unitree's
    /// training, a body counts as touching when its contact force is above 1 N, so a contact
    /// that carries no load, such as a foot brushing the ground, does not count.
    /// </summary>
    // Runs before the agent, so every reading in a physics step sees the force of the last one.
    [RequireComponent(typeof(ArticulationBody))]
    [DefaultExecutionOrder(-100)]
    public sealed class ContactSensor : MonoBehaviour
    {
        private const float ForceThreshold = 1f;

        // Summed by the collision callbacks during a physics step, then kept for the next one.
        private Vector3 impulseInStep;
        private Vector3 lastStepImpulse;

        public bool IsTouching => lastStepImpulse.magnitude > ForceThreshold * Time.fixedDeltaTime;

        private void FixedUpdate()
        {
            lastStepImpulse = impulseInStep;
            impulseInStep = Vector3.zero;
        }

        private void OnCollisionEnter(Collision collision)
        {
            AddContact(collision);
        }

        private void OnCollisionStay(Collision collision)
        {
            AddContact(collision);
        }

        // Other robot parts, such as the other foot, are not ground. Robots never touch
        // each other because training scenes keep them far apart.
        private void AddContact(Collision collision)
        {
            if (collision.articulationBody == null)
            {
                impulseInStep += collision.impulse;
            }
        }
    }
}
