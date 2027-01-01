using BipedRL.Pushes;
using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Level 1: the robot steps in place and must stay up while the opponent pushes it.
    /// </summary>
    public sealed class StandLevel : LevelController
    {
        [Tooltip("Time the robot must stay up, in seconds.")]
        [Min(1f)]
        [SerializeField] private float duration = 20f;

        [Tooltip("Pushes the robot must survive.")]
        [Min(0)]
        [SerializeField] private int pushesToSurvive = 5;

        public override string Progress => $"Pushes {PushCount} / {pushesToSurvive}";
        public override float TimeLeft => Mathf.Max(0f, duration - RunTime);

        protected override IPushStrategy CreateOpponent(OpponentSettings settings)
        {
            return new AdversarialPushStrategy(settings);
        }

        protected override ScoreKeeper CreateScoreKeeper(ScoreSettings settings)
        {
            return new StandScoreKeeper(this, settings);
        }

        protected override bool CheckWin()
        {
            return RunTime >= duration && PushCount >= pushesToSurvive;
        }
    }
}
