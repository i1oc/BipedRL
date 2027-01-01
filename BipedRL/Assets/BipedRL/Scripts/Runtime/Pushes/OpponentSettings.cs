using UnityEngine;

namespace BipedRL.Pushes
{
    /// <summary>
    /// How often and how hard the opponent of a level pushes.
    /// </summary>
    [CreateAssetMenu(fileName = "OpponentSettings", menuName = "BipedRL/Opponent Settings")]
    public sealed class OpponentSettings : ScriptableObject
    {
        [Tooltip("Time between two pushes, and before the first one, in seconds.")]
        [Min(0.1f)]
        [SerializeField] private float interval = 3f;

        [Tooltip("Longest extra time the AI opponent waits for the robot to lift a foot, in seconds.")]
        [Min(0f)]
        [SerializeField] private float maxWait = 0.8f;

        [Tooltip("Pelvis speed set by the first push, in m/s.")]
        [Min(0f)]
        [SerializeField] private float firstPushSpeed = 0.3f;

        [Tooltip("Speed added to each new push, in m/s.")]
        [Min(0f)]
        [SerializeField] private float speedStep = 0.1f;

        public float Interval => interval;
        public float MaxWait => maxWait;

        /// <summary>Speed of a push, in m/s, by how many came before it in the run.</summary>
        public float PushSpeed(int previousPushes)
        {
            return firstPushSpeed + speedStep * previousPushes;
        }
    }
}
