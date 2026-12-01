using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// How well the pelvis follows the target turning speed: 1 when it matches it and closer
    /// to 0 the larger the error.
    /// </summary>
    [CreateAssetMenu(fileName = "YawRateTrackingTerm", menuName = "BipedRL/Reward Terms/Yaw Rate Tracking")]
    public sealed class YawRateTrackingTerm : RewardTerm
    {
        [Tooltip("Squared turning speed error, in rad²/s², at which the term drops to 1/e.")]
        [Min(0.001f)]
        [SerializeField] private float sigma = 0.25f;

        public override float Evaluate(StepContext step)
        {
            float error = step.Target.YawRate - step.State.BaseAngularVelocity.y;
            return Mathf.Exp(-error * error / sigma);
        }
    }
}
