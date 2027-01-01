using UnityEngine;

namespace BipedRL.Training
{
    /// <summary>
    /// Ranges for what changes at the start of every training episode. The defaults are
    /// Unitree's H1 values (unitree_rl_gym), so the policy learns to recover from any start
    /// and does not rely on one exact friction or mass.
    /// </summary>
    [CreateAssetMenu(fileName = "DomainRandomization", menuName = "BipedRL/Domain Randomization")]
    public sealed class DomainRandomization : ScriptableObject
    {
        [Tooltip("Lowest friction of the robot's bodies; a contact averages it with the ground's.")]
        [Min(0f)]
        [SerializeField] private float minFriction = 0.1f;

        [Tooltip("Highest friction of the robot's bodies; a contact averages it with the ground's.")]
        [Min(0f)]
        [SerializeField] private float maxFriction = 1.25f;

        [Tooltip("Lowest mass added to the pelvis, in kg; negative removes mass.")]
        [SerializeField] private float minAddedMass = -1f;

        [Tooltip("Highest mass added to the pelvis, in kg.")]
        [SerializeField] private float maxAddedMass = 3f;

        [Tooltip("Largest start speed of the pelvis along each world axis, in m/s.")]
        [Min(0f)]
        [SerializeField] private float maxStartSpeed = 0.5f;

        [Tooltip("Largest start turning speed of the pelvis around each world axis, in rad/s.")]
        [Min(0f)]
        [SerializeField] private float maxStartTurnRate = 0.5f;

        [Tooltip("Lowest factor applied to each joint's default angle at the start.")]
        [Min(0f)]
        [SerializeField] private float minJointScale = 0.5f;

        [Tooltip("Highest factor applied to each joint's default angle at the start.")]
        [Min(0f)]
        [SerializeField] private float maxJointScale = 1.5f;

        public float RandomFriction() => Random.Range(minFriction, maxFriction);

        public float RandomAddedMass() => Random.Range(minAddedMass, maxAddedMass);

        public Vector3 RandomStartVelocity() => RandomVector(maxStartSpeed);

        public Vector3 RandomStartAngularVelocity() => RandomVector(maxStartTurnRate);

        public float RandomJointScale() => Random.Range(minJointScale, maxJointScale);

        private static Vector3 RandomVector(float limit)
        {
            return new Vector3(Random.Range(-limit, limit), Random.Range(-limit, limit), Random.Range(-limit, limit));
        }

        private void OnValidate()
        {
            maxFriction = Mathf.Max(maxFriction, minFriction);
            maxAddedMass = Mathf.Max(maxAddedMass, minAddedMass);
            maxJointScale = Mathf.Max(maxJointScale, minJointScale);
        }
    }
}
