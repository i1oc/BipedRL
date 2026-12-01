using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// How well the pelvis follows the forward and sideways target speeds: 1 when it matches
    /// them and closer to 0 the larger the error.
    /// </summary>
    [CreateAssetMenu(fileName = "LinearVelocityTrackingTerm", menuName = "BipedRL/Reward Terms/Linear Velocity Tracking")]
    public sealed class LinearVelocityTrackingTerm : RewardTerm
    {
        [Tooltip("Squared speed error, in m²/s², at which the term drops to 1/e.")]
        [Min(0.001f)]
        [SerializeField] private float sigma = 0.25f;

        public override float Evaluate(StepContext step)
        {
            // In the pelvis frame z is forward and x is right.
            Vector3 velocity = step.State.BaseLinearVelocity;
            float forwardError = step.Target.Forward - velocity.z;
            float sidewaysError = step.Target.Sideways - velocity.x;
            return Mathf.Exp(-(forwardError * forwardError + sidewaysError * sidewaysError) / sigma);
        }
    }
}
