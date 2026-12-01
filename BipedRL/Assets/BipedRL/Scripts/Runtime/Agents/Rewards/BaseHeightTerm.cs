using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Squared distance between the pelvis height and a target height, in m².
    /// </summary>
    [CreateAssetMenu(fileName = "BaseHeightTerm", menuName = "BipedRL/Reward Terms/Base Height")]
    public sealed class BaseHeightTerm : RewardTerm
    {
        // Unitree's target, slightly above the default pose, which favours straighter legs.
        [Tooltip("Pelvis height above the ground the robot should keep, in metres.")]
        [Min(0f)]
        [SerializeField] private float targetHeight = 1.05f;

        public override float Evaluate(StepContext step)
        {
            float error = step.State.BaseHeight - targetHeight;
            return error * error;
        }
    }
}
