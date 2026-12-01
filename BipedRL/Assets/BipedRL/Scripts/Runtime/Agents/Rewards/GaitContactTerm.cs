using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Number of feet that follow the gait clock: on the ground during the stance part of
    /// their leg's cycle and in the air during the rest. This is what makes the robot step.
    /// </summary>
    [CreateAssetMenu(fileName = "GaitContactTerm", menuName = "BipedRL/Reward Terms/Gait Contact")]
    public sealed class GaitContactTerm : RewardTerm
    {
        [Tooltip("Part of each leg's cycle, from its start, in which its foot should be on the ground.")]
        [Range(0f, 1f)]
        [SerializeField] private float stanceFraction = 0.55f;

        public override float Evaluate(StepContext step)
        {
            float matching = 0f;
            for (int foot = 0; foot < step.State.FootContacts.Count; foot++)
            {
                bool shouldTouch = step.Gait.LegPhase(foot) < stanceFraction;
                if (step.State.FootContacts[foot] == shouldTouch)
                {
                    matching++;
                }
            }

            return matching;
        }
    }
}
