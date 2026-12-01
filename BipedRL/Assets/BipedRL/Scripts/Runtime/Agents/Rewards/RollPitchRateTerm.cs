using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Squared roll and pitch rates of the pelvis, in rad²/s², which discourages rocking.
    /// </summary>
    [CreateAssetMenu(fileName = "RollPitchRateTerm", menuName = "BipedRL/Reward Terms/Roll Pitch Rate")]
    public sealed class RollPitchRateTerm : RewardTerm
    {
        public override float Evaluate(StepContext step)
        {
            // In the pelvis frame the roll axis is z (forward) and the pitch axis is x (right).
            Vector3 rate = step.State.BaseAngularVelocity;
            return rate.x * rate.x + rate.z * rate.z;
        }
    }
}
