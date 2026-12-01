using System.Collections.Generic;
using UnityEngine;

namespace BipedRL.Agents
{
    /// <summary>
    /// Sum of squared hip yaw and roll angles, in rad², which keeps the legs pointing forward
    /// and under the body. Hip pitch is free, since it swings the leg to step.
    /// </summary>
    [CreateAssetMenu(fileName = "HipPositionTerm", menuName = "BipedRL/Reward Terms/Hip Position")]
    public sealed class HipPositionTerm : RewardTerm
    {
        [Tooltip("Joints whose name contains any of these parts are penalised.")]
        [SerializeField] private string[] jointNameParts = { "hip_yaw", "hip_roll" };

        // Found on first use and then reused, since every robot has the same joint order.
        private int[] jointIndices;

        public override float Evaluate(StepContext step)
        {
            jointIndices ??= FindJoints(step.JointNames);

            float sum = 0f;
            foreach (int joint in jointIndices)
            {
                float angle = step.State.JointPositions[joint];
                sum += angle * angle;
            }

            return sum;
        }

        private int[] FindJoints(IReadOnlyList<string> jointNames)
        {
            var indices = new List<int>();
            for (int joint = 0; joint < jointNames.Count; joint++)
            {
                foreach (string part in jointNameParts)
                {
                    if (jointNames[joint].Contains(part))
                    {
                        indices.Add(joint);
                        break;
                    }
                }
            }

            return indices.ToArray();
        }

        // The cached indices must follow edits made in the inspector.
        private void OnValidate()
        {
            jointIndices = null;
        }
    }
}
