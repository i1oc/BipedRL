using System;
using Unity.InferenceEngine;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// The policy of each training stage: three checkpoints of the same training run. Every
    /// level uses the same set, so a new model is assigned in a single place.
    /// </summary>
    [CreateAssetMenu(fileName = "PolicySet", menuName = "BipedRL/Policy Set")]
    public sealed class PolicySet : ScriptableObject
    {
        [SerializeField] private ModelAsset untrained;
        [SerializeField] private ModelAsset partiallyTrained;
        [SerializeField] private ModelAsset trained;

        /// <summary>The policy of a stage, or null if it has not been assigned.</summary>
        public ModelAsset Policy(TrainingStage stage)
        {
            switch (stage)
            {
                case TrainingStage.Untrained:
                    return untrained;
                case TrainingStage.PartiallyTrained:
                    return partiallyTrained;
                case TrainingStage.Trained:
                    return trained;
                default:
                    throw new ArgumentOutOfRangeException(nameof(stage), stage, null);
            }
        }
    }
}
