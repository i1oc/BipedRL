using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Sum over the feet in the air of the squared distance between the ankle height and a
    /// target height, in m², so the swinging foot is lifted the same amount every step.
    /// </summary>
    [CreateAssetMenu(fileName = "SwingHeightTerm", menuName = "BipedRL/Reward Terms/Swing Height")]
    public sealed class SwingHeightTerm : RewardTerm
    {
        // Unitree's value for the ankle joint, which is about 7 cm above the sole.
        [Tooltip("Ankle height above the ground a swinging foot should reach, in metres.")]
        [Min(0f)]
        [SerializeField] private float targetHeight = 0.08f;

        public override float Evaluate(StepContext step)
        {
            float sum = 0f;
            for (int foot = 0; foot < step.State.FootContacts.Count; foot++)
            {
                if (!step.State.FootContacts[foot])
                {
                    float error = step.State.FootHeights[foot] - targetHeight;
                    sum += error * error;
                }
            }

            return sum;
        }
    }
}
