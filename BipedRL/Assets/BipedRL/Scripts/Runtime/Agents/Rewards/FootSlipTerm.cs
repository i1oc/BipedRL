using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Sum of squared speeds of the feet that touch the ground, in m²/s²: a planted foot
    /// should not slide.
    /// </summary>
    [CreateAssetMenu(fileName = "FootSlipTerm", menuName = "BipedRL/Reward Terms/Foot Slip")]
    public sealed class FootSlipTerm : RewardTerm
    {
        public override float Evaluate(StepContext step)
        {
            float sum = 0f;
            for (int foot = 0; foot < step.State.FootContacts.Count; foot++)
            {
                if (step.State.FootContacts[foot])
                {
                    sum += step.State.FootVelocities[foot].sqrMagnitude;
                }
            }

            return sum;
        }
    }
}
