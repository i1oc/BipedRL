using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Number of hip and knee bodies touching the ground. Unitree penalises these contacts
    /// instead of ending the episode.
    /// </summary>
    [CreateAssetMenu(fileName = "LegContactTerm", menuName = "BipedRL/Reward Terms/Leg Contact")]
    public sealed class LegContactTerm : RewardTerm
    {
        public override float Evaluate(StepContext step)
        {
            return step.State.LegContactCount;
        }
    }
}
