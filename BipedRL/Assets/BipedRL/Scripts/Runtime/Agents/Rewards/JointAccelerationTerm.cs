using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Sum of squared joint accelerations between two decisions, in rad²/s⁴, which favours
    /// smooth motion.
    /// </summary>
    [CreateAssetMenu(fileName = "JointAccelerationTerm", menuName = "BipedRL/Reward Terms/Joint Acceleration")]
    public sealed class JointAccelerationTerm : RewardTerm
    {
        public override float Evaluate(StepContext step)
        {
            float sum = 0f;
            for (int joint = 0; joint < step.PreviousJointVelocities.Count; joint++)
            {
                float acceleration = (step.State.JointVelocities[joint] - step.PreviousJointVelocities[joint]) / step.TimeStep;
                sum += acceleration * acceleration;
            }

            return sum;
        }
    }
}
