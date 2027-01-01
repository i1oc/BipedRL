namespace BipedRL.Game
{
    /// <summary>
    /// Level 2: points for every target reached and, when the level is won, for the time left.
    /// </summary>
    public sealed class WalkScoreKeeper : ScoreKeeper
    {
        private readonly WalkLevel level;

        public WalkScoreKeeper(WalkLevel level, ScoreSettings settings) : base(level, settings)
        {
            this.level = level;
            level.GoalReached += OnGoalReached;
        }

        protected override void OnLevelWon()
        {
            base.OnLevelWon();
            Add(Settings.PointsPerSecondLeft * level.TimeLeft);
        }

        private void OnGoalReached()
        {
            Add(Settings.PointsPerGoal);
        }
    }
}
