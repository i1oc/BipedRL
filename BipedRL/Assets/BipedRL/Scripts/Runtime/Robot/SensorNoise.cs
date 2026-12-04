using UnityEngine;

namespace BipedRL.Robot
{
    /// <summary>
    /// How much each sensor reading may be off. A policy trained on exact readings may rely
    /// on details a real sensor cannot measure. The defaults are Unitree's H1 values
    /// (unitree_rl_gym) in the readings' own units.
    /// </summary>
    [CreateAssetMenu(fileName = "SensorNoise", menuName = "BipedRL/Sensor Noise")]
    public sealed class SensorNoise : ScriptableObject
    {
        [Tooltip("Largest error of each angular velocity component, in rad/s.")]
        [Min(0f)]
        [SerializeField] private float angularVelocity = 0.2f;

        [Tooltip("Largest error of each projected gravity component.")]
        [Min(0f)]
        [SerializeField] private float gravity = 0.05f;

        [Tooltip("Largest error of each joint angle, in radians.")]
        [Min(0f)]
        [SerializeField] private float jointPosition = 0.01f;

        [Tooltip("Largest error of each joint velocity, in rad/s.")]
        [Min(0f)]
        [SerializeField] private float jointVelocity = 1.5f;

        public float AngularVelocity => angularVelocity;
        public float Gravity => gravity;
        public float JointPosition => jointPosition;
        public float JointVelocity => jointVelocity;
    }
}
