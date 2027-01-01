using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// How hard and how often the player can push the robot.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerPushSettings", menuName = "BipedRL/Player Push Settings")]
    public sealed class PlayerPushSettings : ScriptableObject
    {
        [Tooltip("Pelvis speed set by a push, in m/s.")]
        [Min(0f)]
        [SerializeField] private float speed = 0.5f;

        [Tooltip("Shortest time between two pushes, in seconds.")]
        [Min(0f)]
        [SerializeField] private float cooldown = 1f;

        public float Speed => speed;
        public float Cooldown => cooldown;
    }
}
