using UnityEngine;

namespace BipedRL.Game
{
    /// <summary>
    /// Counts the points of the current run. It follows the events of its level, so the level
    /// does not know how it is scored. Every level gives a bonus for winning; each kind of
    /// level adds its own points in a subclass.
    /// </summary>
    public abstract class ScoreKeeper
    {
        private float points;

        protected ScoreKeeper(LevelController level, ScoreSettings settings)
        {
            Settings = settings;
            level.RunStarted += Restart;
            level.LevelWon += OnLevelWon;
        }

        public int Score => Mathf.RoundToInt(points + TimePoints);

        protected ScoreSettings Settings { get; }

        /// <summary>Points that depend on the clock instead of on an event.</summary>
        protected virtual float TimePoints => 0f;

        protected void Add(float earnedPoints)
        {
            points += earnedPoints;
        }

        protected virtual void Restart()
        {
            points = 0f;
        }

        protected virtual void OnLevelWon()
        {
            Add(Settings.WinBonus);
        }
    }
}
