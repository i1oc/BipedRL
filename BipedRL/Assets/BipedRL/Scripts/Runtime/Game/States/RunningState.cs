namespace BipedRL.Game
{
    /// <summary>
    /// The level is being played. It listens to the level only while it is the current state,
    /// so a result can never arrive in the menu or while the game is paused.
    /// </summary>
    public sealed class RunningState : IGameState
    {
        private readonly GameStateMachine stateMachine;
        private readonly ILevel level;
        private readonly IGameState won;
        private readonly IGameState failed;

        public RunningState(GameStateMachine stateMachine, ILevel level, IGameState won, IGameState failed)
        {
            this.stateMachine = stateMachine;
            this.level = level;
            this.won = won;
            this.failed = failed;
        }

        public void Enter()
        {
            level.LevelWon += OnLevelWon;
            level.LevelFailed += OnLevelFailed;
        }

        public void Tick()
        {
            level.Tick();
        }

        public void Exit()
        {
            level.LevelWon -= OnLevelWon;
            level.LevelFailed -= OnLevelFailed;
        }

        private void OnLevelWon()
        {
            stateMachine.ChangeTo(won);
        }

        private void OnLevelFailed()
        {
            stateMachine.ChangeTo(failed);
        }
    }
}
