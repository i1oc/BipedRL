using BipedRL.Pushes;

namespace BipedRL.Game
{
    /// <summary>
    /// Level 1: points for every second standing and for every push the robot resists, more the
    /// harder the push. A push is resisted once the robot is still up when the next one comes,
    /// or when the level is won.
    /// </summary>
    public sealed class StandScoreKeeper : ScoreKeeper
    {
        private readonly LevelController level;
        private float lastPushPoints;

        public StandScoreKeeper(LevelController level, ScoreSettings settings) : base(level, settings)
        {
            this.level = level;
            level.OpponentPushed += OnOpponentPushed;
        }

        protected override float TimePoints => Settings.PointsPerSecond * level.RunTime;

        protected override void Restart()
        {
            base.Restart();
            lastPushPoints = 0f;
        }

        protected override void OnLevelWon()
        {
            base.OnLevelWon();
            Add(lastPushPoints);
        }

        private void OnOpponentPushed(PushCommand push)
        {
            Add(lastPushPoints);
            lastPushPoints = Settings.PointsPerPushSpeed * push.Velocity.magnitude;
        }
    }
}
