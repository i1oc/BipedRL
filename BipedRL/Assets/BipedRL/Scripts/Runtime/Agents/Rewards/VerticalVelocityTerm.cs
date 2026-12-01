using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Squared vertical speed of the pelvis, in m²/s², which discourages bouncing.
    /// </summary>
    [CreateAssetMenu(fileName = "VerticalVelocityTerm", menuName = "BipedRL/Reward Terms/Vertical Velocity")]
    public sealed class VerticalVelocityTerm : RewardTerm
    {
        public override float Evaluate(StepContext step)
        {
            float vertical = step.State.BaseLinearVelocity.y;
            return vertical * vertical;
        }
    }
}
