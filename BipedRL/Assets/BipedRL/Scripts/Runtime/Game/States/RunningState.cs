namespace BipedRL.Game
{
    /// <summary>
    /// The level is being played. It listens to the level only while it is the current state,
    /// so a result can never arrive in the menu or while the game is paused.
    /// </summary>
    public sealed class RunningState : IGameState
    {
        private readonly GameStateMachine stateMachine;
        private readonly LevelSelection selection;
        private readonly IGameState won;
        private readonly IGameState failed;

        public RunningState(GameStateMachine stateMachine, LevelSelection selection, IGameState won, IGameState failed)
        {
            this.stateMachine = stateMachine;
            this.selection = selection;
            this.won = won;
            this.failed = failed;
        }

        public void Enter()
        {
            selection.Level.LevelWon += OnLevelWon;
            selection.Level.LevelFailed += OnLevelFailed;
        }

        public void Tick()
        {
            selection.Level.Tick();
        }

        public void Exit()
        {
            selection.Level.LevelWon -= OnLevelWon;
            selection.Level.LevelFailed -= OnLevelFailed;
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
