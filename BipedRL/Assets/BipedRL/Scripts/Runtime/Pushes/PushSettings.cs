using UnityEngine;

namespace BipedRL.Pushes
{
    /// <summary>
    /// How often and how hard the random perturbator pushes the robot. The defaults are
    /// Unitree's H1 training values (unitree_rl_gym); the game uses its own asset.
    /// </summary>
    [CreateAssetMenu(fileName = "PushSettings", menuName = "BipedRL/Push Settings")]
    public sealed class PushSettings : ScriptableObject
    {
        [Tooltip("Time between two pushes, in seconds.")]
        [Min(0.1f)]
        [SerializeField] private float interval = 5f;

        [Tooltip("Push as soon as the episode starts, as Unitree's training does. Otherwise the first push comes one interval later.")]
        [SerializeField] private bool pushAtStart = true;

        [Tooltip("Largest pelvis speed a push sets along each horizontal axis, in m/s.")]
        [Min(0f)]
        [SerializeField] private float maxSpeed = 1.5f;

        public float Interval => interval;
        public float MaxSpeed => maxSpeed;
        public bool PushAtStart => pushAtStart;
    }
}
