namespace BipedRL.Game
{
    /// <summary>
    /// What the player chose to play. The states share it, so the same states serve every level.
    /// </summary>
    public sealed class LevelSelection
    {
        /// <summary>The chosen level, or null until the player chooses one.</summary>
        public ILevel Level { get; set; }

        public TrainingStage Stage { get; set; } = TrainingStage.Trained;
    }
}
