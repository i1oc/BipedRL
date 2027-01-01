using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BipedRL.Robot
{
    /// <summary>
    /// Facade pattern: the only entry point to the robot for agents, rewards and levels.
    /// It hides the ArticulationBody details: degrees versus radians, the DOF index of each
    /// joint in the articulation's reduced coordinates, and how a reset must be done.
    /// Joint values always use radians and the order of <see cref="JointNames"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RobotBody : MonoBehaviour
    {
        [SerializeField] private RobotJointSettings jointSettings;
        [SerializeField] private ArticulationBody rootBody;

        [Tooltip("Actuated joints, in the same order as the joint settings.")]
        [SerializeField] private ArticulationBody[] joints = Array.Empty<ArticulationBody>();

        [Tooltip("Contact sensors of the feet, in the order the robot reports them.")]
        [SerializeField] private ContactSensor[] feet = Array.Empty<ContactSensor>();

        [Tooltip("Contact sensors of every body that is not a foot.")]
        [SerializeField] private ContactSensor[] otherBodies = Array.Empty<ContactSensor>();

        // The pelvis is the root body; every other body that is not a foot is a hip or knee link.
        private ContactSensor pelvisSensor;
        private ContactSensor[] legSensors;
        private ArticulationBody[] footBodies;

        // Reduced-coordinate buffers covering the whole articulation, reused on every call
        // so nothing is allocated during training.
        private readonly List<float> positionBuffer = new List<float>();
        private readonly List<float> velocityBuffer = new List<float>();
        private readonly List<float> torqueBuffer = new List<float>();
        private readonly List<float> targetBuffer = new List<float>();
        private readonly List<int> dofStartIndices = new List<int>();

        private int[] jointDofIndices;
        private string[] jointNames;
        private float[] defaultAngles;
        private float[] lowerLimits;
        private float[] upperLimits;
        private RobotState state;
        private float groundHeight;
        private float pelvisMass;
        private PhysicsMaterial frictionMaterial;

        public int JointCount => joints.Length;
        public int FootCount => feet.Length;
        public IReadOnlyList<string> JointNames => jointNames;

        /// <summary>Height of the pelvis above the ground in the default pose, in metres.</summary>
        public float DefaultBaseHeight => jointSettings.DefaultPelvisHeight;

        /// <summary>Where the pelvis is, in world coordinates.</summary>
        public Vector3 BasePosition => rootBody.transform.position;

        /// <summary>Angles of the default standing pose, in radians.</summary>
        public IReadOnlyList<float> DefaultJointAngles => defaultAngles;

        /// <summary>Joint limits, in radians.</summary>
        public IReadOnlyList<float> JointLowerLimits => lowerLimits;

        /// <summary>Joint limits, in radians.</summary>
        public IReadOnlyList<float> JointUpperLimits => upperLimits;

        // The articulation only gets its DOF layout once it is in the physics scene, so the
        // indices are looked up on first use instead of in Awake.
        private int[] JointDofIndices => jointDofIndices ??= FindJointDofIndices();

        /// <summary>
        /// Sets the references to the robot's parts. Used by the robot importer when it
        /// builds the prefab.
        /// </summary>
        public void Configure(RobotJointSettings settings, ArticulationBody root,
                              IEnumerable<ArticulationBody> jointBodies, IEnumerable<ContactSensor> footSensors,
                              IEnumerable<ContactSensor> otherBodySensors)
        {
            jointSettings = settings;
            rootBody = root;
            joints = jointBodies.ToArray();
            feet = footSensors.ToArray();
            otherBodies = otherBodySensors.ToArray();
        }

        private void Awake()
        {
            IReadOnlyList<JointSettings> settings = jointSettings.Joints;
            if (settings.Count != joints.Length)
            {
                throw new InvalidOperationException(
                    $"{name} has {joints.Length} joints but {jointSettings.name} has {settings.Count}. Rebuild the robot prefab.");
            }

            jointNames = settings.Select(joint => joint.JointName).ToArray();
            defaultAngles = settings.Select(joint => joint.DefaultAngle).ToArray();
            lowerLimits = joints.Select(joint => joint.xDrive.lowerLimit * Mathf.Deg2Rad).ToArray();
            upperLimits = joints.Select(joint => joint.xDrive.upperLimit * Mathf.Deg2Rad).ToArray();
            state = new RobotState(joints.Length, feet.Length);

            pelvisSensor = rootBody.GetComponent<ContactSensor>();
            legSensors = otherBodies.Where(sensor => sensor != pelvisSensor).ToArray();
            footBodies = feet.Select(foot => foot.GetComponent<ArticulationBody>()).ToArray();

            // The prefab root stays on the ground; only the articulation moves.
            groundHeight = transform.position.y;
            pelvisMass = rootBody.mass;
        }

        /// <summary>Sets the drive target of every joint, in radians.</summary>
        public void SetJointTargets(IReadOnlyList<float> targets)
        {
            if (targets.Count != joints.Length)
            {
                throw new ArgumentException($"Expected {joints.Length} joint targets, got {targets.Count}.", nameof(targets));
            }

            rootBody.GetDriveTargets(targetBuffer);
            WriteJointValues(targets, targetBuffer);
            rootBody.SetDriveTargets(targetBuffer);
        }

        /// <summary>
        /// Puts the robot at rest in its default pose, standing on <paramref name="groundPosition"/>.
        /// </summary>
        public void ResetPose(Vector3 groundPosition, Quaternion rotation)
        {
            groundHeight = groundPosition.y;

            // Writing the transform has no effect on an articulation: the root must be teleported.
            rootBody.TeleportRoot(groundPosition + Vector3.up * jointSettings.DefaultPelvisHeight, rotation);
            rootBody.linearVelocity = Vector3.zero;
            rootBody.angularVelocity = Vector3.zero;

            rootBody.GetJointPositions(positionBuffer);
            WriteJointValues(defaultAngles, positionBuffer);
            rootBody.SetJointPositions(positionBuffer);

            rootBody.GetJointVelocities(velocityBuffer);
            for (int i = 0; i < velocityBuffer.Count; i++)
            {
                velocityBuffer[i] = 0f;
            }

            rootBody.SetJointVelocities(velocityBuffer);

            SetJointTargets(defaultAngles);
        }

        /// <summary>
        /// Moves every joint to the given angle at once, in radians, without changing its
        /// drive target. Used right after <see cref="ResetPose"/> to start from another pose.
        /// </summary>
        public void SetJointAngles(IReadOnlyList<float> angles)
        {
            if (angles.Count != joints.Length)
            {
                throw new ArgumentException($"Expected {joints.Length} joint angles, got {angles.Count}.", nameof(angles));
            }

            rootBody.GetJointPositions(positionBuffer);
            WriteJointValues(angles, positionBuffer);
            rootBody.SetJointPositions(positionBuffer);
        }

        /// <summary>Sets the pelvis velocity at once, in world coordinates (m/s and rad/s).</summary>
        public void SetBaseVelocity(Vector3 linear, Vector3 angular)
        {
            rootBody.linearVelocity = linear;
            rootBody.angularVelocity = angular;
        }

        /// <summary>
        /// Sets the friction of the robot's bodies. A contact uses the average of this and the
        /// ground's friction, as in Unitree's training (Isaac Gym averages both shapes).
        /// </summary>
        public void SetFriction(float friction)
        {
            // Created on first use, so a robot that is never randomized keeps its colliders as built.
            if (frictionMaterial == null)
            {
                frictionMaterial = new PhysicsMaterial($"{name} friction")
                {
                    frictionCombine = PhysicsMaterialCombine.Average
                };

                foreach (Collider body in GetComponentsInChildren<Collider>(true))
                {
                    body.sharedMaterial = frictionMaterial;
                }
            }

            frictionMaterial.staticFriction = friction;
            frictionMaterial.dynamicFriction = friction;
        }

        /// <summary>
        /// Adds mass to the pelvis, in kg (negative removes it), on top of its built mass. Each
        /// call replaces the previous one.
        /// </summary>
        public void SetAddedPelvisMass(float mass)
        {
            rootBody.mass = pelvisMass + mass;
        }

        /// <summary>
        /// Sets the horizontal velocity of the pelvis at once, in m/s and world coordinates.
        /// The vertical component of <paramref name="velocity"/> is ignored, and the vertical
        /// and turning velocities are kept.
        /// </summary>
        public void SetHorizontalBaseVelocity(Vector3 velocity)
        {
            rootBody.linearVelocity = new Vector3(velocity.x, rootBody.linearVelocity.y, velocity.z);
        }

        /// <summary>
        /// Reads the robot's sensors. The returned instance is refilled on the next call.
        /// </summary>
        public RobotState ReadState()
        {
            Transform pelvis = rootBody.transform;
            Vector3 forward = pelvis.forward;
            state.SetBase(
                pelvis.InverseTransformDirection(rootBody.linearVelocity),
                pelvis.InverseTransformDirection(rootBody.angularVelocity),
                pelvis.InverseTransformDirection(Vector3.down),
                pelvis.position.y - groundHeight,
                Mathf.Atan2(forward.x, forward.z));

            rootBody.GetJointPositions(positionBuffer);
            rootBody.GetJointVelocities(velocityBuffer);
            rootBody.GetDriveForces(torqueBuffer);
            rootBody.GetDriveTargets(targetBuffer);

            int[] dofIndices = JointDofIndices;
            for (int joint = 0; joint < joints.Length; joint++)
            {
                int dof = dofIndices[joint];
                state.SetJoint(joint, positionBuffer[dof], velocityBuffer[dof], torqueBuffer[dof], targetBuffer[dof]);
            }

            for (int foot = 0; foot < feet.Length; foot++)
            {
                ArticulationBody footBody = footBodies[foot];
                state.SetFoot(foot, feet[foot].IsTouching, footBody.transform.position.y - groundHeight,
                              footBody.linearVelocity);
            }

            state.SetBodyContacts(pelvisSensor.IsTouching, CountLegContacts());

            return state;
        }

        // A plain loop instead of LINQ's Count, which would allocate on every read.
        private int CountLegContacts()
        {
            int touching = 0;
            foreach (ContactSensor body in legSensors)
            {
                if (body.IsTouching)
                {
                    touching++;
                }
            }

            return touching;
        }

        private void WriteJointValues(IReadOnlyList<float> values, List<float> reducedValues)
        {
            int[] dofIndices = JointDofIndices;
            for (int joint = 0; joint < joints.Length; joint++)
            {
                reducedValues[dofIndices[joint]] = values[joint];
            }
        }

        // Each body's first DOF in the reduced-coordinate lists. Hinges have a single DOF.
        private int[] FindJointDofIndices()
        {
            rootBody.GetDofStartIndices(dofStartIndices);
            return joints.Select(joint => dofStartIndices[joint.index]).ToArray();
        }
    }
}
